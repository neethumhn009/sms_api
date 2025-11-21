import asyncio
import logging
import os
import pyodbc
import time
from datetime import datetime, timedelta
from asyncio import Queue
from typing import Optional
from enum import Enum
from queue import Queue as ThreadQueue
from threading import Lock

# Configuration Constants
LOG_FILE = "logs/socket_service.log"
OUTPUT_FILE = "logs/tcp_data_log.txt"
ERROR_LOG_FILE = "logs/socket_errors.log"
DUPLICATE_SWIPE_THRESHOLD_SECONDS = 15

# Enhanced logging setup
os.makedirs("logs", exist_ok=True)
logging.basicConfig(
    level=logging.INFO,
    format="%(asctime)s [%(levelname)s] [%(funcName)s:%(lineno)d] %(message)s",
    handlers=[logging.FileHandler(LOG_FILE), logging.StreamHandler()],
)
logger = logging.getLogger("SocketService")

# Separate error logger
error_logger = logging.getLogger("ErrorLogger")
error_handler = logging.FileHandler(ERROR_LOG_FILE)
error_handler.setLevel(logging.ERROR)
error_handler.setFormatter(
    logging.Formatter(
        "%(asctime)s [%(levelname)s] [%(funcName)s:%(lineno)d] %(message)s"
    )
)
error_logger.addHandler(error_handler)

# Database connection settings (environment variable support for Docker)

#local
# DB_CONFIG = {
#     "DRIVER": os.getenv("DB_DRIVER", "{ODBC Driver 17 for SQL Server}"),
#     "SERVER": os.getenv("DB_SERVER", "NGXP69\\SQLEXPRESS"),
#     "DATABASE": os.getenv("DB_DATABASE", "SMSBackup16-08-2025"),
#     "UID": os.getenv("DB_USER", "SA"),
#     "PWD": os.getenv("DB_PASSWORD", "admin@123"),
#     "Encrypt": os.getenv("DB_ENCRYPT", "yes"),
#     "TrustServerCertificate": os.getenv("DB_TRUST_CERT", "yes"),
# }

# Dev 
DB_CONFIG = {
    "DRIVER": os.getenv("DB_DRIVER", "{ODBC Driver 17 for SQL Server}"),
    "SERVER": os.getenv("DB_SERVER", "166.0.244.78"),
    "DATABASE": os.getenv("DB_DATABASE", "newDEV"),
    "UID": os.getenv("DB_USER", "sa"),
    "PWD": os.getenv("DB_PASSWORD", "Cydez@123"),
    "Encrypt": os.getenv("DB_ENCRYPT", "yes"),
    "TrustServerCertificate": os.getenv("DB_TRUST_CERT", "yes"),
}


# Performance and reliability settings
MAX_DB_RETRIES = 3
DB_RETRY_DELAY = 2
CONNECTION_TIMEOUT = 30
CONNECTION_POOL_SIZE = 5
CONNECTION_POOL_MAX_OVERFLOW = 10
RFID_CACHE_MAX_SIZE = 1000
RFID_CACHE_CLEANUP_SIZE = 100


# Enums
class PersonType(Enum):
    STUDENT = 0
    STAFF = 1


class SwipeType(Enum):
    IN = 0
    OUT = 1


# Data models
class StudentTeacherRfidTable:
    def __init__(self, id_val, rfid, person_id, person_type, start_date, end_date):
        self.id = id_val
        self.rfid = rfid
        self.person_id = person_id
        self.person_type = person_type
        self.start_date = start_date
        self.end_date = end_date


class StaffSwipeAttendance:
    def __init__(self, id_val, user_id, date, swipe_time, swipe_type, status):
        self.id = id_val
        self.user_id = user_id
        self.date = date
        self.swipe_time = swipe_time
        self.swipe_type = swipe_type
        self.status = status


class StudentSwipeStudentAttendance:
    def __init__(self, id_val, student_id, date, swipe_time, swipe_type, status):
        self.id = id_val
        self.student_id = student_id
        self.date = date
        self.swipe_time = swipe_time
        self.swipe_type = swipe_type
        self.status = status


class RfidSwipeData:
    def __init__(self, rfid_device_id, local_time, status=None):
        self.rfid_device_id = rfid_device_id
        self.local_time = local_time
        self.status = status  # To track if this is status 53 (RFID swipe)

    def __repr__(self):
        return f"RfidSwipeData(rfid_device_id={self.rfid_device_id}, local_time={self.local_time}, status={self.status})"


class SocketService:
    def __init__(self, host: str, port: int):
        self.host = host
        self.port = port
        self.data_queue = Queue()
        self.server = None
        self.queue_task = None
        self.loop = None
        self.db_connection_failures = 0
        self.last_db_error_time = None

        # Connection pool for high-performance processing
        self.connection_pool = ThreadQueue(maxsize=CONNECTION_POOL_SIZE)
        self.pool_lock = Lock()
        self._initialize_connection_pool()

        # Cache for RFID lookups (reduces DB queries)
        self.rfid_cache = {}
        self.cache_lock = Lock()

    def _initialize_connection_pool(self):
        """Initialize database connection pool for fast swipe processing."""
        logger.info(
            f"Initializing connection pool with {CONNECTION_POOL_SIZE} connections..."
        )
        for i in range(CONNECTION_POOL_SIZE):
            try:
                conn = self._create_db_connection()
                self.connection_pool.put(conn)
                logger.debug(f"Connection {i+1}/{CONNECTION_POOL_SIZE} added to pool")
            except Exception as e:
                error_logger.error(f"Failed to create pooled connection {i+1}: {e}")
        logger.info("Connection pool initialized")

    def _create_db_connection(self):
        """Create a single database connection."""
        return pyodbc.connect(
            f"DRIVER={DB_CONFIG['DRIVER']};"
            f"SERVER={DB_CONFIG['SERVER']};"
            f"DATABASE={DB_CONFIG['DATABASE']};"
            f"UID={DB_CONFIG['UID']};"
            f"PWD={DB_CONFIG['PWD']};"
            f"Encrypt={DB_CONFIG['Encrypt']};"
            f"TrustServerCertificate={DB_CONFIG['TrustServerCertificate']};",
            timeout=CONNECTION_TIMEOUT,
            autocommit=True,  # Auto-commit for faster inserts
        )

    def get_pooled_connection(self):
        """Get a connection from the pool (non-blocking for speed)."""
        try:
            conn = self.connection_pool.get_nowait()
            # Test if connection is still alive
            try:
                conn.cursor().execute("SELECT 1")
                return conn
            except Exception:
                # Connection dead, create new one
                return self._create_db_connection()
        except Exception:
            # Pool empty, create new connection
            return self._create_db_connection()

    def return_pooled_connection(self, conn):
        """Return a connection to the pool."""
        try:
            if self.connection_pool.qsize() < CONNECTION_POOL_SIZE:
                self.connection_pool.put_nowait(conn)
            else:
                conn.close()
        except Exception:
            try:
                conn.close()
            except Exception:
                pass

    async def get_db_connection(self, retry_count=0):
        """
        Get database connection with retry logic for network issues.
        """
        try:
            logger.debug(
                f"Attempting database connection (attempt {retry_count + 1}/{MAX_DB_RETRIES})"
            )

            conn = pyodbc.connect(
                f"DRIVER={DB_CONFIG['DRIVER']};"
                f"SERVER={DB_CONFIG['SERVER']};"
                f"DATABASE={DB_CONFIG['DATABASE']};"
                f"UID={DB_CONFIG['UID']};"
                f"PWD={DB_CONFIG['PWD']};"
                f"Encrypt={DB_CONFIG['Encrypt']};"
                f"TrustServerCertificate={DB_CONFIG['TrustServerCertificate']};",
                timeout=CONNECTION_TIMEOUT,
            )

            if self.db_connection_failures > 0:
                logger.info(
                    f"Database connection restored after {self.db_connection_failures} failures"
                )
                self.db_connection_failures = 0

            return conn

        except (pyodbc.Error, pyodbc.OperationalError, pyodbc.InterfaceError) as e:
            self.db_connection_failures += 1
            self.last_db_error_time = datetime.now()

            error_logger.error(
                f"Database connection error (attempt {retry_count + 1}/{MAX_DB_RETRIES}): {e}"
            )

            if retry_count < MAX_DB_RETRIES - 1:
                wait_time = DB_RETRY_DELAY * (retry_count + 1)  # Exponential backoff
                logger.warning(
                    f"Retrying database connection in {wait_time} seconds..."
                )
                await asyncio.sleep(wait_time)
                return await self.get_db_connection(retry_count + 1)
            else:
                error_logger.critical(
                    f"Failed to connect to database after {MAX_DB_RETRIES} attempts"
                )
                raise

    async def start(self):
        try:
            self.server = await asyncio.start_server(
                self.handle_client, self.host, self.port
            )
            logger.info(f"Server listening on {self.host}:{self.port}")
            self.loop = asyncio.get_running_loop()
            self.queue_task = self.loop.create_task(self.process_queue())
            async with self.server:
                await self.server.serve_forever()
        except OSError as e:
            if e.errno == 10048 or "address already in use" in str(e).lower():
                error_msg = (
                    f"\n{'='*70}\n"
                    f"ERROR: Port {self.port} is already in use!\n"
                    f"{'='*70}\n"
                    f"Another application or instance of this server is using port {self.port}.\n\n"
                    f"Solutions:\n"
                    f"  1. Stop the other application using port {self.port}\n"
                    f"  2. Find and kill the process:\n"
                    f"     - Windows: netstat -ano | findstr :{self.port}\n"
                    f"                taskkill /PID <process_id> /F\n"
                    f"  3. Change the port number in the configuration\n"
                    f"{'='*70}\n"
                )
                print(error_msg)
                error_logger.error(
                    f"Failed to start server: Port {self.port} is already in use. "
                    f"Error: {e}"
                )
                raise RuntimeError(
                    f"Port {self.port} is already in use. Please stop the other "
                    f"application or change the port number."
                ) from e
            else:
                error_logger.error(f"Failed to start server: {e}", exc_info=True)
                raise

    async def stop(self):
        if self.server:
            self.server.close()
            await self.server.wait_closed()
        if self.queue_task:
            self.queue_task.cancel()
            try:
                await self.queue_task
            except asyncio.CancelledError:
                logger.debug("Queue task cancelled during shutdown")
                raise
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

    async def handle_client(
        self, reader: asyncio.StreamReader, writer: asyncio.StreamWriter
    ):
        client_addr = writer.get_extra_info("peername")
        logger.info(f"Client connected: {client_addr}")

        try:
            while True:
                data = await self._read_client_data(reader, client_addr)
                if data is None:
                    break

                timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
                decoded_data = data.decode("utf-8", errors="ignore").strip()
                logger.info(f"[RECEIVED] {decoded_data}")
                logger.debug(f"[RECEIVED_RAW] {data}")

                self._write_output_file(timestamp, decoded_data)
                print(f"Data received from client {data} {client_addr}")
                print(f"Decoded Data {decoded_data}")

                await self._queue_rfid_data(data, client_addr)

        except asyncio.IncompleteReadError:
            logger.warning(f"Client {client_addr} closed connection unexpectedly.")
        except ConnectionResetError:
            logger.warning(f"Connection reset by client {client_addr}")
        except Exception as e:
            error_logger.error(
                f"Unexpected error with client {client_addr}: {e}", exc_info=True
            )
        finally:
            try:
                writer.close()
                await writer.wait_closed()
                logger.info(f"Connection closed for client {client_addr}")
            except Exception as e:
                error_logger.error(f"Error closing connection for {client_addr}: {e}")

    async def _read_client_data(self, reader, client_addr):
        """Read data from client with timeout."""
        logger.debug(f"Reading data from client {client_addr}")
        try:
            data = await asyncio.wait_for(reader.read(1024), timeout=60.0)
        except asyncio.TimeoutError:
            logger.warning(f"Read timeout for client {client_addr}")
            return None

        if not data:
            logger.info(f"Client {client_addr} disconnected")
            return None

        return data

    def _write_output_file(self, timestamp, decoded_data):
        try:
            with open(OUTPUT_FILE, "a") as f:
                f.write(f"[{timestamp}] {decoded_data}\n")
        except IOError as e:
            error_logger.error(f"Failed to write to output file: {e}")

    async def _queue_rfid_data(self, data, client_addr):
        """Parse and queue RFID data for processing."""
        rfid_data = self.parse_packet(data)
        logger.debug(f"Parsed RFID data: {rfid_data}")

        if rfid_data:
            try:
                await asyncio.wait_for(self.data_queue.put(rfid_data), timeout=5.0)
                logger.debug(f"Data queued: RFID={rfid_data.rfid_device_id}")
            except asyncio.TimeoutError:
                error_logger.error(f"Queue timeout for client {client_addr}")

    def parse_packet(self, data: bytes) -> Optional[RfidSwipeData]:
        """
        Parse incoming packet data and extract RFID information.

        Indices after removing &&:
        [0] = cmd (e136)
        [1] = IMEI (862688071537186)
        [2] = Status code (000, 053 for RFID, etc.)
        [3] = RFID hex (if status is RFID swipe)
        [4] = Empty field
        [5] = Timestamp (yymmddHHMMSS)
        [6] = Activity (A=active, V=invalid)
        [7] = Latitude
        [8] = Longitude
        [9+] = Additional fields (speed, heading, etc.)
        """
        try:
            hex_data = data.decode("utf-8", errors="ignore").strip()
            logger.debug(f"Parsing packet: {hex_data}")

            # Remove && prefix if present
            if hex_data.startswith("&&"):
                hex_data = hex_data[2:]

            parts = hex_data.split(",")

            # Minimum parts: cmd, IMEI, status, RFID, empty, timestamp = 6
            if len(parts) < 6:
                logger.warning(
                    f"Packet has insufficient parts: {len(parts)}, expected at least 6. Parts: {parts}"
                )
                return None

            status = parts[2]  # Index 2: Status code (000, 053, etc.)
            rfid_hex = parts[3]  # Index 3: RFID hex (or empty)
            timestamp_hex = parts[5]  # Index 5: Timestamp (yymmddHHMMSS)

            # Parse timestamp with error handling
            try:
                local_time = datetime.strptime(
                    timestamp_hex, "%y%m%d%H%M%S"
                ) + timedelta(hours=5, minutes=30)
                formatted_time = local_time.strftime("%Y-%m-%d %I:%M:%S %p")
            except ValueError as e:
                error_logger.error(f"Error parsing timestamp '{timestamp_hex}': {e}")
                return None

            # Parse RFID if present
            rfid_device_id = None
            status_numeric = (
                status.lstrip("0") if status else ""
            )  # Remove leading zeros

            if status_numeric == "53" and rfid_hex and rfid_hex.strip():
                try:
                    rfid_device_id = f"{int(rfid_hex, 16):010}"
                    logger.info(
                        f"RFID swipe detected - Status: {status}, RFID (hex): {rfid_hex}, RFID (decimal): {rfid_device_id}"
                    )
                except ValueError as e:
                    error_logger.warning(
                        f"Invalid RFID format in packet: {rfid_hex}, error: {e}"
                    )
                    rfid_device_id = "Invalid RFID"
            else:
                logger.debug(f"Non-RFID packet - Status: {status}")

            rfid_data = RfidSwipeData(
                rfid_device_id,
                formatted_time,
                status_numeric,
            )

            logger.debug(f"Successfully parsed RFID swipe data: {rfid_data}")
            return rfid_data

        except IndexError as e:
            error_logger.error(
                f"Packet index error (malformed packet): {e}, data: {data}"
            )
            return None
        except Exception as e:
            error_logger.error(f"Unexpected packet parse error: {e}", exc_info=True)
            return None

    async def process_queue(self):
        """Continuously process RFID data from queue."""
        logger.info("Queue processor started")
        while True:
            rfid_data = await self.data_queue.get()
            try:
                await self.save_rfid_data(rfid_data)
            except Exception as e:
                error_logger.error(f"Failed to save RFID data: {e}", exc_info=True)
            finally:
                self.data_queue.task_done()

    def _validate_rfid_data(self, rfid_data: RfidSwipeData) -> bool:
        """Validate if RFID data should be processed."""
        return (
            rfid_data.status == "53"
            and rfid_data.rfid_device_id
            and rfid_data.rfid_device_id != "Invalid RFID"
        )

    def _get_or_fetch_rfid_info(self, cursor, rfid_device_id: str, current_date):
        """
        Get RFID info from cache or fetch from database.
        Implements LRU-like cache with automatic cleanup.
        """
        cache_key = f"{rfid_device_id}_{current_date}"

        # Check cache first (fast path)
        with self.cache_lock:
            rfid_info = self.rfid_cache.get(cache_key)

        if rfid_info:
            logger.debug(f"Cache hit for RFID {rfid_device_id}")
            return rfid_info

        # Cache miss - fetch from database
        try:
            rfid_as_int = int(rfid_device_id)
        except ValueError:
            error_logger.error(f"Invalid RFID format: {rfid_device_id}")
            return None

        # rfid_query = """
        #     SELECT PersonId, PersonType
        #     FROM [Transportation].[StudentTeacherRfidTable]
        #     WHERE RFID = ? AND StartDate <= ? AND (EndDate IS NULL OR EndDate >= ?)
        # """
        # cursor.execute(rfid_query, (rfid_as_int, current_date, current_date))
        # rfid_record = cursor.fetchone()

        rfid_query = """
            SELECT PersonId, PersonType
            FROM [Transportation].[StudentTeacherRfidTable]
            WHERE RFID = ?
        """
        cursor.execute(rfid_query, (rfid_as_int,))
        rfid_record = cursor.fetchone()

        if not rfid_record:
            logger.warning(
                f"RFID {rfid_device_id} not found or inactive for date {current_date}"
            )
            return None

        rfid_info = {"person_id": rfid_record[0], "person_type": rfid_record[1]}

        # Cache the result with automatic cleanup
        with self.cache_lock:
            self.rfid_cache[cache_key] = rfid_info
            # Cleanup old entries when cache grows too large
            if len(self.rfid_cache) > RFID_CACHE_MAX_SIZE:
                for _ in range(RFID_CACHE_CLEANUP_SIZE):
                    self.rfid_cache.pop(next(iter(self.rfid_cache)))
                logger.debug(
                    f"Cache cleanup: removed {RFID_CACHE_CLEANUP_SIZE} oldest entries"
                )

        return rfid_info

    def _parse_swipe_time(self, local_time: str):
        """Parse swipe time from string format."""
        try:
            swipe_datetime = datetime.strptime(local_time, "%Y-%m-%d %I:%M:%S %p")
            return swipe_datetime.date(), swipe_datetime.time()
        except ValueError as e:
            error_logger.error(f"Error parsing swipe time '{local_time}': {e}")
            return None, None

    async def save_rfid_data(self, rfid_data: RfidSwipeData):
        """
        Process RFID swipe data and record attendance.
        Optimized for <10ms processing time with connection pooling.
        """
        start_time = time.perf_counter()

        if not self._validate_rfid_data(rfid_data):
            logger.debug("Skipping invalid RFID data")
            return

        conn = None
        cursor = None

        try:
            # Yield control to event loop before blocking operations
            await asyncio.sleep(0)

            conn = self.get_pooled_connection()
            cursor = conn.cursor()

            current_date = datetime.now().date()

            # Fetch RFID info (with caching)
            rfid_info = self._get_or_fetch_rfid_info(
                cursor, rfid_data.rfid_device_id, current_date
            )

            if not rfid_info:
                return

            person_id = rfid_info["person_id"]
            person_type = rfid_info["person_type"]

            # Parse swipe time
            swipe_date, swipe_time = self._parse_swipe_time(rfid_data.local_time)
            if not swipe_date or not swipe_time:
                return

            # Process attendance based on person type
            if person_type == PersonType.STUDENT.value:
                self._process_student_attendance_fast(
                    cursor, person_id, swipe_date, swipe_time
                )
            elif person_type == PersonType.STAFF.value:
                self._process_staff_attendance_fast(
                    cursor, person_id, swipe_date, swipe_time
                )
            else:
                logger.warning(f"Unknown person type: {person_type}")
                return

            # Log performance metrics
            elapsed_time = (time.perf_counter() - start_time) * 1000
            person_type_str = "Student" if person_type == 0 else "Staff"
            logger.info(
                f"✓ Attendance recorded in {elapsed_time:.2f}ms - "
                f"{person_type_str}ID={person_id}, Date={swipe_date}, Time={swipe_time}"
            )

        except pyodbc.Error as e:
            error_logger.error(
                f"Database error processing attendance: {e}", exc_info=True
            )
        except Exception as e:
            error_logger.error(
                f"Unexpected error processing attendance: {e}", exc_info=True
            )
        finally:
            # Clean up resources
            try:
                if cursor:
                    cursor.close()
            except Exception as e:
                error_logger.error(f"Error closing cursor: {e}")

            if conn:
                self.return_pooled_connection(conn)

    def _process_student_attendance_fast(
        self, cursor, person_id, swipe_date, swipe_time
    ):
        """
        Process student attendance with optimized query and duplicate prevention.
        - Prevents duplicate entries within 15 seconds
        - Always records SwipeType as 0 (In) for students
        - Sets AttendanceType to 0 (Automated)
        - Sets Status to 1 (Present)
        """
        # Check if there's a recent swipe within 15 seconds
        time_check_query = """
            SELECT TOP 1 SwipeTime
            FROM [dbo].[StudentSwipeAttendance]
            WHERE StudentId = ? AND Date = ?
            ORDER BY SwipeTime DESC;
        """
        cursor.execute(time_check_query, (person_id, swipe_date))
        time_check_record = cursor.fetchone()

        if time_check_record:
            last_swipe_time = time_check_record[0]
            # Calculate time difference in seconds
            current_datetime = datetime.combine(datetime.today().date(), swipe_time)
            last_datetime = datetime.combine(datetime.today().date(), last_swipe_time)
            time_diff = abs((current_datetime - last_datetime).total_seconds())

            if time_diff < DUPLICATE_SWIPE_THRESHOLD_SECONDS:
                logger.info(
                    f"Duplicate swipe ignored for StudentID={person_id} at {swipe_time} "
                    f"(within {DUPLICATE_SWIPE_THRESHOLD_SECONDS}s of last swipe at {last_swipe_time})"
                )
                return

        # Insert query with fixed values:
        # SwipeType = 0 (In only)
        # Status = 1 (Present)
        # AttendanceType = 0 (Automated)
        insert_query = """
            INSERT INTO [dbo].[StudentSwipeAttendance] 
            (StudentId, Date, SwipeTime, SwipeType, Status, AtteandanceType)
            VALUES (?, ?, ?, 0, 1, 0);
        """
        cursor.execute(insert_query, (person_id, swipe_date, swipe_time))
        logger.debug(
            f"Student attendance recorded: ID={person_id}, SwipeType=In(0), AttendanceType=Automated(0)"
        )

    def _process_staff_attendance_fast(self, cursor, person_id, swipe_date, swipe_time):
        """
        Process staff attendance with optimized query and duplicate prevention.
        - Prevents duplicate entries within 15 seconds
        - Alternates between SwipeType 0 (In) and 1 (Out) for staff
        - Sets Status to 1 (Present)
        """
        # Check if there's a recent swipe within 15 seconds
        time_check_query = """
            SELECT TOP 1 SwipeTime
            FROM [HRMS].[StaffSwipeAttendance]
            WHERE UserId = ? AND Date = ?
            ORDER BY SwipeTime DESC;
        """
        cursor.execute(time_check_query, (person_id, swipe_date))
        time_check_record = cursor.fetchone()

        if time_check_record:
            last_swipe_time = time_check_record[0]
            # Calculate time difference in seconds
            current_datetime = datetime.combine(datetime.today().date(), swipe_time)
            last_datetime = datetime.combine(datetime.today().date(), last_swipe_time)
            time_diff = abs((current_datetime - last_datetime).total_seconds())

            if time_diff < DUPLICATE_SWIPE_THRESHOLD_SECONDS:
                logger.info(
                    f"Duplicate swipe ignored for StaffID={person_id} at {swipe_time} "
                    f"(within {DUPLICATE_SWIPE_THRESHOLD_SECONDS}s of last swipe at {last_swipe_time})"
                )
                return

        # Optimized single query to check last swipe type and insert
        # Staff alternates between In (0) and Out (1)
        merge_query = """
            DECLARE @LastSwipeType INT;
            
            SELECT TOP 1 @LastSwipeType = SwipeType
            FROM [HRMS].[StaffSwipeAttendance]
            WHERE UserId = ? AND Date = ?
            ORDER BY SwipeTime DESC;
            
            INSERT INTO [HRMS].[StaffSwipeAttendance] (UserId, Date, SwipeTime, SwipeType, Status)
            VALUES (?, ?, ?, 
                    CASE WHEN @LastSwipeType = 0 THEN 1 ELSE 0 END, 
                    1);
        """
        cursor.execute(
            merge_query, (person_id, swipe_date, person_id, swipe_date, swipe_time)
        )
        logger.debug(
            f"Staff attendance recorded: ID={person_id}, SwipeType alternates In/Out"
        )


def main():
    service = SocketService(host="0.0.0.0", port=9091)
    loop = asyncio.get_event_loop()
    service.loop = loop
    try:
        logger.info("Starting RFID Attendance Socket Service...")
        loop.run_until_complete(service.start())
    except KeyboardInterrupt:
        print("\n\nShutting down gracefully...")
        logger.info("Server shutting down...")
        loop.run_until_complete(service.stop())
    except RuntimeError as e:
        # Port already in use or other runtime errors
        error_logger.error(f"Server startup failed: {e}")
        print(f"\nServer failed to start: {e}")
        return 1
    except Exception as e:
        error_logger.error(
            f"Unexpected error during server startup: {e}", exc_info=True
        )
        print(f"\nUnexpected error: {e}")
        return 1

    return 0


if __name__ == "__main__":
    import sys

    sys.exit(main())
