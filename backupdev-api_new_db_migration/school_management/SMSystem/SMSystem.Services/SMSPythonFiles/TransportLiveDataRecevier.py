import asyncio
import logging
import pyodbc
from datetime import datetime, timedelta
from asyncio import Queue
from typing import Optional
import datetime

LOG_FILE = 'socket_service.log'
OUTPUT_FILE = 'tcp_data_log.txt'

# Logging setup
logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s [%(levelname)s] %(message)s",
    handlers=[
        logging.FileHandler(LOG_FILE),
        logging.StreamHandler()
    ]
)
logger = logging.getLogger("SocketService")


class GpsData:
    def __init__(self, device_imei, rfid_device_id, latitude, longitude, timestamp, activity_status, local_time):
        self.device_imei = device_imei
        self.rfid_device_id = rfid_device_id
        self.latitude = latitude
        self.longitude = longitude
        self.timestamp = timestamp
        self.activity_status = activity_status
        self.local_time = local_time

    def __repr__(self):
        return (
            f"GpsData(device_imei={self.device_imei}, rfid_device_id={self.rfid_device_id}, "
            f"latitude={self.latitude}, longitude={self.longitude}, timestamp={self.timestamp}, "
            f"activity_status={self.activity_status}, local_time={self.local_time})"
        )


class SocketService:
    def __init__(self, host: str, port: int):
        self.host = host
        self.port = port
        self.data_queue = Queue()
        self.server = None
        self.queue_task = None
        self.loop = None

    async def start(self):
        self.server = await asyncio.start_server(self.handle_client, self.host, self.port)
        logger.info(f"Server listening on {self.host}:{self.port}")
        self.loop = asyncio.get_running_loop()
        self.queue_task = self.loop.create_task(self.process_queue())
        async with self.server:
            await self.server.serve_forever()

    async def stop(self):
        if self.server:
            self.server.close()
            await self.server.wait_closed()
        if self.queue_task:
            self.queue_task.cancel()
            try:
                await self.queue_task
            except asyncio.CancelledError:
                pass
        logger.info("Socket service stopped.")

    def calculate_checksum(self, packet: str) -> str:
        """
        Calculate the 2-digit uppercase hexadecimal checksum for a given packet string.
        The checksum is the lowest byte of the sum of all ASCII character values.
        """
        ascii_sum = sum(ord(char) for char in packet)
        checksum = ascii_sum & 0xFF
        return f"{checksum:02X}"  # uppercase hex

    def calculate_checksum_override(self, packet: str) -> str:
        """
        Calculate the 2-digit hexadecimal checksum for a given packet string.
        The checksum is the lowest byte of the sum of all ASCII character values.
        """
        ascii_sum = sum(ord(char) for char in packet)
        checksum = ascii_sum & 0xFF
        return f"{checksum:02X}"  # Uppercase hex to match device convention

    async def handle_client(self, reader: asyncio.StreamReader, writer: asyncio.StreamWriter):
        client_addr = writer.get_extra_info('peername')
        logger.info(f"Client connected: {client_addr}")

        try:
            while True:
                data = await reader.read(1024)
                if not data:
                    logger.info(f"Client {client_addr} disconnected.")
                    break

                timestamp = datetime.datetime.now().strftime('%Y-%m-%d %H:%M:%S')
                decoded_data = data.decode("utf-8", errors="ignore").strip()
                logger.info(f"[RECEIVED] {decoded_data}")
                logger.debug(f"[RECEIVED_RAW] {data}")

                with open(OUTPUT_FILE, 'a') as f:
                    f.write(f"[{timestamp}] {decoded_data}\n")

                # Replace && with $$ and uppercase
                upper_data = decoded_data.replace("&&", "$$").upper()

                # Strip old checksum and compute new one
                base_str = upper_data.rsplit(",", 1)[0] + ","
                checksum = self.calculate_checksum(base_str)
                full_response = base_str + checksum

                # logger.info(f"[SENT] {full_response}")
                # writer.write(full_response.encode("utf-8"))
                # await writer.drain()

                gps_data = self.parse_packet(data)
                if gps_data:
                    await self.data_queue.put(gps_data)

        except asyncio.IncompleteReadError:
            logger.warning(f"Client {client_addr} closed connection unexpectedly.")
        except Exception as e:
            logger.error(f"Error with client {client_addr}: {e}")


    def parse_packet(self, data: bytes) -> Optional[GpsData]:
        try:
            hex_data = data.decode("utf-8", errors="ignore")
            parts = hex_data.split(",")

            if len(parts) < 9:
                return None

            device_imei = parts[1]
            status = parts[3]
            timestamp_hex = parts[5]
            activity_status = "1" if parts[6] == "A" else "0"
            latitude = float(parts[7])
            longitude = float(parts[8])

            local_time = datetime.datetime.strptime(
                timestamp_hex, "%y%m%d%H%M%S") + timedelta(hours=5, minutes=30)
            formatted_time = local_time.strftime("%Y-%m-%d %I:%M:%S %p")

            rfid_device_id = None
            if status == "53" and parts[4]:
                try:
                    rfid_device_id = f"{int(parts[4], 16):010}"
                except ValueError:
                    rfid_device_id = "Invalid RFID"

            return GpsData(device_imei, rfid_device_id, latitude, longitude, timestamp_hex, activity_status, formatted_time)

        except Exception as e:
            logger.error(f"Packet parse error: {e}")
            return None

    async def process_queue(self):
        while True:
            gps_data = await self.data_queue.get()
            try:
                await self.save_gps_data(gps_data)
            except Exception as e:
                logger.error(f"Failed to save GPS data: {e}")
            finally:
                self.data_queue.task_done()

    async def save_gps_data(self, gps_data: GpsData):
        try:
            conn = pyodbc.connect(
                'DRIVER={ODBC Driver 17 for SQL Server};'
                'SERVER=166.0.242.173,1433;'
                'DATABASE=qa;'
                'UID=SA;'
                'PWD=Cydez@123!;'
                'Encrypt=yes;'
                'TrustServerCertificate=yes;'
            )
            cursor = conn.cursor()

            insert_query = """
                INSERT INTO GPSDatas (
                    DeviceIMIENumber,
                    RFIDNumber,
                    IsSwiped,
                    Latitude,
                    Longitude,
                    ActivityStatus,
                    Timestamp,
                    LocalTime,
                    CreatedDate
                )
                VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?)
            """

            values = (
                gps_data.device_imei,
                gps_data.rfid_device_id,
                bool(gps_data.rfid_device_id),
                gps_data.latitude,
                gps_data.longitude,
                gps_data.activity_status,
                gps_data.timestamp,
                gps_data.local_time,
                datetime.datetime.now()
            )

            cursor.execute(insert_query, values)
            conn.commit()
            logger.info(f"Saved GPS data to database: {gps_data}")

        except Exception as e:
            logger.error(f"Database insert error: {e}")
        finally:
            try:
                cursor.close()
                conn.close()
            except:
                pass


def main():
    service = SocketService(host="0.0.0.0", port=9091)
    loop = asyncio.get_event_loop()
    service.loop = loop
    try:
        loop.run_until_complete(service.start())
    except KeyboardInterrupt:
        logger.info("Server shutting down...")
        loop.run_until_complete(service.stop())


if __name__ == "__main__":
    main()
