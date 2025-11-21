"""
RFID Socket Test Client
Simulates RFID device sending GPS and RFID swipe data to the socket server.
"""

import socket
import time
from datetime import datetime


class RFIDTestClient:
    def __init__(self, host="localhost", port=9091):
        self.host = host
        self.port = port
        self.socket = None

    def connect(self):
        """Connect to the socket server."""
        try:
            self.socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
            self.socket.connect((self.host, self.port))
            print(f"✓ Connected to {self.host}:{self.port}")
            return True
        except Exception as e:
            print(f"✗ Connection failed: {e}")
            return False

    def disconnect(self):
        """Disconnect from the server."""
        if self.socket:
            try:
                self.socket.close()
                print("✓ Disconnected from server")
            except:
                pass

    def calculate_checksum(self, packet):
        """Calculate checksum for packet (same as server logic)."""
        ascii_sum = sum(ord(char) for char in packet)
        checksum = ascii_sum & 0xFF
        return f"{checksum:02X}"

    def send_packet(self, packet):
        """Send a packet to the server and receive response."""
        try:
            # Send packet
            self.socket.sendall(packet.encode("utf-8"))
            print(f"→ SENT: {packet}")

            # Receive response (optional, if server sends response)
            # Uncomment if server sends responses
            # response = self.socket.recv(1024).decode('utf-8', errors='ignore')
            # print(f"← RECEIVED: {response}")

            return True
        except Exception as e:
            print(f"✗ Send failed: {e}")
            return False

    def create_rfid_swipe_packet(
        self, device_imei, rfid_hex, latitude=10.099475, longitude=76.317346
    ):
        """
        Create an RFID swipe packet matching real device format.

        Real format: &&e136,862688071537186,053,{RFID_HEX},,250630093504,A,10.099475,76.317346,16,1.0,0,101,27,126,...

        Args:
            device_imei: Device IMEI number (e.g., "862688071537186")
            rfid_hex: RFID in hex format (e.g., "1A2B3C4D")
            latitude: GPS latitude
            longitude: GPS longitude
        """
        # Get current timestamp in format: yymmddHHMMSS
        now = datetime.now()
        timestamp = now.strftime("%y%m%d%H%M%S")

        # Status 053 = RFID swipe (with leading zero)
        status = "053"

        # Activity status: A = active, V = invalid
        activity = "A"

        # Additional fields to match real device
        cmd = "e136"
        speed = "16"
        heading = "1.0"
        satellites = "0"
        hdop = "101"
        altitude = "27"
        mcc_mnc = "126"
        cell_info = "404|19|DBA1|0735C815"
        rssi = "22"
        extra1 = "001E"
        extra2 = "00"
        extra3 = "00"
        extra4 = "04F2|019C|0000|0000"
        extra5 = "1"

        # Build packet without checksum (matching real device format)
        # Format: &&cmd,IMEI,status,RFID,,timestamp,activity,lat,lon,speed,heading,satellites,hdop,altitude,mcc_mnc,cell_info,rssi,extras...
        packet = (
            f"&&{cmd},{device_imei},{status},{rfid_hex},,{timestamp},{activity},"
            f"{latitude},{longitude},{speed},{heading},{satellites},{hdop},{altitude},"
            f"{mcc_mnc},{cell_info},{rssi},{extra1},{extra2},{extra3},{extra4},{extra5},"
        )

        # Calculate and add checksum
        checksum = self.calculate_checksum(packet)
        full_packet = packet + checksum

        return full_packet

    def create_gps_packet(self, device_imei, latitude=10.099475, longitude=76.317346):
        """
        Create a regular GPS packet (status 000 - normal position).

        Args:
            device_imei: Device IMEI number
            latitude: GPS latitude
            longitude: GPS longitude
        """
        now = datetime.now()
        timestamp = now.strftime("%y%m%d%H%M%S")

        # Status 000 = normal position (with leading zeros)
        status = "000"

        # Activity status
        activity = "A"

        # No RFID data for GPS packet
        rfid_data = ""

        # Additional fields matching real device
        cmd = "e136"
        speed = "16"
        heading = "1.0"
        satellites = "0"
        hdop = "101"
        altitude = "27"
        mcc_mnc = "126"
        cell_info = "404|19|DBA1|0735C815"
        rssi = "22"
        extra1 = "001E"
        extra2 = "00"
        extra3 = "00"
        extra4 = "04F2|019C|0000|0000"
        extra5 = "1"

        # Build packet matching real device format
        packet = (
            f"&&{cmd},{device_imei},{status},{rfid_data},,{timestamp},{activity},"
            f"{latitude},{longitude},{speed},{heading},{satellites},{hdop},{altitude},"
            f"{mcc_mnc},{cell_info},{rssi},{extra1},{extra2},{extra3},{extra4},{extra5},"
        )
        checksum = self.calculate_checksum(packet)
        full_packet = packet + checksum

        return full_packet

    def simulate_rfid_swipe(self, device_imei, rfid_decimal):
        """
        Simulate an RFID swipe.

        Args:
            device_imei: Device IMEI (e.g., "868683050126244")
            rfid_decimal: RFID in decimal format (e.g., 1234567891)
        """
        # Convert RFID to hex format (without 0x prefix)
        rfid_hex = format(rfid_decimal, "X")

        print(f"\n📡 Simulating RFID Swipe:")
        print(f"   Device: {device_imei}")
        print(f"   RFID (decimal): {rfid_decimal}")
        print(f"   RFID (hex): {rfid_hex}")

        packet = self.create_rfid_swipe_packet(device_imei, rfid_hex)
        return self.send_packet(packet)

    def simulate_gps_update(self, device_imei, latitude=12.9716, longitude=77.5946):
        """
        Simulate a GPS position update.

        Args:
            device_imei: Device IMEI
            latitude: GPS latitude
            longitude: GPS longitude
        """
        print(f"\n📍 Simulating GPS Update:")
        print(f"   Device: {device_imei}")
        print(f"   Location: {latitude}, {longitude}")

        packet = self.create_gps_packet(device_imei, latitude, longitude)
        return self.send_packet(packet)


def main():
    """Main test function."""
    print("=" * 60)
    print("RFID Socket Test Client")
    print("=" * 60)

    # Create client
    client = RFIDTestClient(host="localhost", port=9091)

    # Connect to server
    if not client.connect():
        print("Failed to connect to server. Make sure the server is running.")
        return

    try:
        # Test 1: Send RFID swipe for Student
        print("\n" + "=" * 60)
        print("TEST 1: Student RFID Swipe")
        print("=" * 60)
        client.simulate_rfid_swipe(
            device_imei="868683050126244",
            rfid_decimal=2412230822,  # Replace with actual RFID from your database
        )
        time.sleep(1)

        # Test 2: Send another RFID swipe (same student - should be OUT)
        print("\n" + "=" * 60)
        print("TEST 2: Same Student RFID Swipe (OUT)")
        print("=" * 60)
        time.sleep(2)  # Wait 2 seconds between swipes
        client.simulate_rfid_swipe(
            device_imei="868683050126244", rfid_decimal=2412230822
        )
        time.sleep(1)

        # Test 3: Send RFID swipe for Staff
        print("\n" + "=" * 60)
        print("TEST 3: Staff RFID Swipe")
        print("=" * 60)
        client.simulate_rfid_swipe(
            device_imei="868683050126244",
            rfid_decimal=2412230822,  # Replace with actual staff RFID
        )
        time.sleep(1)

        # Test 4: Send GPS update (no RFID)
        print("\n" + "=" * 60)
        print("TEST 4: GPS Position Update (No RFID)")
        print("=" * 60)
        client.simulate_gps_update(
            device_imei="868683050126244", latitude=12.9716, longitude=77.5946
        )
        time.sleep(1)

        # Test 5: Multiple rapid swipes
        print("\n" + "=" * 60)
        print("TEST 5: Rapid Multiple Swipes (Performance Test)")
        print("=" * 60)
        for i in range(5):
            print(f"\nSwipe {i+1}/5:")
            client.simulate_rfid_swipe(
                device_imei="868683050126244", rfid_decimal=2412230822
            )
            time.sleep(0.5)  # 500ms between swipes

        print("\n" + "=" * 60)
        print("All tests completed!")
        print("=" * 60)
        print("\n💡 Check the following:")
        print("   1. Server logs: socket_service.log")
        print("   2. TCP data log: tcp_data_log.txt")
        print("   3. Database attendance records")
        print("   4. Processing time in logs (should be <10ms)")

    except KeyboardInterrupt:
        print("\n\n⚠ Test interrupted by user")
    except Exception as e:
        print(f"\n✗ Error during testing: {e}")
    finally:
        # Disconnect
        client.disconnect()


def interactive_mode():
    """Interactive mode for manual testing."""
    print("=" * 60)
    print("RFID Socket Test Client - Interactive Mode")
    print("=" * 60)

    client = RFIDTestClient(host="localhost", port=9091)

    if not client.connect():
        print("Failed to connect to server.")
        return

    try:
        while True:
            print("\n" + "-" * 60)
            print("Options:")
            print("  1. Send RFID Swipe")
            print("  2. Send GPS Update")
            print("  3. Send Custom Packet")
            print("  4. Exit")
            print("-" * 60)

            choice = input("Enter choice (1-4): ").strip()

            if choice == "1":
                device_imei = (
                    input("Enter Device IMEI [868683050126244]: ").strip()
                    or "868683050126244"
                )
                rfid = (
                    input("Enter RFID (decimal) [2412230822]: ").strip() or "2412230822"
                )
                client.simulate_rfid_swipe(device_imei, int(rfid))

            elif choice == "2":
                device_imei = (
                    input("Enter Device IMEI [868683050126244]: ").strip()
                    or "868683050126244"
                )
                lat = input("Enter Latitude [12.9716]: ").strip() or "12.9716"
                lon = input("Enter Longitude [77.5946]: ").strip() or "77.5946"
                client.simulate_gps_update(device_imei, float(lat), float(lon))

            elif choice == "3":
                packet = input("Enter packet (without checksum): ").strip()
                if packet:
                    checksum = client.calculate_checksum(packet)
                    full_packet = packet + checksum
                    client.send_packet(full_packet)

            elif choice == "4":
                print("Exiting...")
                break
            else:
                print("Invalid choice!")

    except KeyboardInterrupt:
        print("\n\nExiting...")
    finally:
        client.disconnect()


if __name__ == "__main__":
    import sys

    if len(sys.argv) > 1 and sys.argv[1] == "-i":
        # Interactive mode
        interactive_mode()
    else:
        # Automated test mode
        main()
