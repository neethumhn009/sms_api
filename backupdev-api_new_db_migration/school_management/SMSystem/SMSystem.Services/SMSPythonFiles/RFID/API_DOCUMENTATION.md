# RFID Attendance System - API Documentation

## Table of Contents
1. [Packet Protocol](#packet-protocol)
2. [Data Models](#data-models)
3. [Core Classes](#core-classes)
4. [Public Methods](#public-methods)
5. [Database Operations](#database-operations)
6. [Configuration](#configuration)
7. [Events and Logging](#events-and-logging)
8. [Error Handling](#error-handling)

---

## Packet Protocol

### Overview

The RFID device communicates with the server using TCP packets on port 9091.

### Packet Format

```
&&<cmd>,<IMEI>,<status>,<RFID>,<reserved>,<timestamp>,<activity>,<lat>,<lon>,<speed>,<heading>,...
```

### Field Specifications

| Index | Field Name | Type | Format | Description | Example |
|-------|-----------|------|--------|-------------|---------|
| Prefix | Packet Start | String | `&&` | Packet start marker | `&&` |
| 0 | Command | String | Alphanumeric | Device command type | `e136` |
| 1 | IMEI | String | 15 digits | Device identifier | `862688071537186` |
| 2 | Status Code | String | 3 digits | Event type (053=RFID) | `053` |
| 3 | RFID | String | Hex | RFID card ID in hexadecimal | `1A2B3C4D` |
| 4 | Reserved | String | Empty | Reserved for future use | ` ` |
| 5 | Timestamp | String | YYMMDDHHMMSS | Swipe timestamp | `251013103045` |
| 6 | Activity | Char | A or V | A=Active, V=Invalid | `A` |
| 7 | Latitude | String | Decimal + N/S | GPS latitude | `12.9716,N` |
| 9 | Longitude | String | Decimal + E/W | GPS longitude | `77.5946,E` |
| 11 | Speed | String | Decimal | Speed in km/h | `0.00` |
| 12 | Heading | String | Decimal | Direction in degrees | `0.00` |

### Status Codes

| Code | Name | Description |
|------|------|-------------|
| `000` | Heartbeat | Device status update |
| `053` | RFID Swipe | RFID card detected |
| `001` | Position | GPS position update |
| `054` | Emergency | Emergency button pressed |

### Example Packets

#### RFID Swipe (Student)
```
&&e136,862688071537186,053,1A2B3C4D,,251013103045,A,12.9716,N,77.5946,E,0.00,0.00
```

**Breakdown:**
- **Command**: `e136`
- **IMEI**: `862688071537186`
- **Status**: `053` (RFID Swipe)
- **RFID**: `1A2B3C4D` (hex) = `437906573` (decimal with leading zeros: `0437906573`)
- **Timestamp**: `251013103045` = October 13, 2025, 10:30:45
- **Activity**: `A` (Active)

#### Heartbeat (No RFID)
```
&&e136,862688071537186,000,,,251013103000,A,12.9716,N,77.5946,E,0.00,0.00
```

### Parsing Logic

```python
def parse_packet(data: bytes) -> Optional[RfidSwipeData]:
    # Decode and strip
    hex_data = data.decode("utf-8", errors="ignore").strip()
    
    # Remove && prefix
    if hex_data.startswith("&&"):
        hex_data = hex_data[2:]
    
    # Split by comma
    parts = hex_data.split(",")
    
    # Extract fields
    status = parts[2]           # "053"
    rfid_hex = parts[3]         # "1A2B3C4D"
    timestamp_hex = parts[5]    # "251013103045"
    
    # Convert RFID from hex to decimal
    if status == "053":
        rfid_decimal = int(rfid_hex, 16)  # Convert hex to int
        rfid_device_id = f"{rfid_decimal:010}"  # Format with leading zeros
```

### RFID Conversion

**Hex to Decimal Conversion:**

```python
# Example: 1A2B3C4D (hex) → 437906573 (decimal)
rfid_hex = "1A2B3C4D"
rfid_int = int(rfid_hex, 16)  # 437906573
rfid_str = f"{rfid_int:010}"  # "0437906573" (10 digits)
```

**Why Leading Zeros?**
- Database stores RFID as BIGINT
- Consistent formatting for display/search
- Matches physical card printing format

### Timestamp Conversion

**Format: YYMMDDHHMMSS**

```python
from datetime import datetime, timedelta

timestamp_hex = "251013103045"  # YY MM DD HH MM SS

# Parse
dt = datetime.strptime(timestamp_hex, "%y%m%d%H%M%S")
# Result: 2025-10-13 10:30:45

# Add timezone offset (IST = UTC+5:30)
dt_ist = dt + timedelta(hours=5, minutes=30)

# Format for display
formatted = dt_ist.strftime("%Y-%m-%d %I:%M:%S %p")
# Result: "2025-10-13 10:30:45 AM"
```

---

## Data Models

### RfidSwipeData

Represents a parsed RFID swipe event.

```python
class RfidSwipeData:
    def __init__(self, rfid_device_id, local_time, status=None):
        self.rfid_device_id: str = rfid_device_id  # "0437906573"
        self.local_time: str = local_time          # "2025-10-13 10:30:45 AM"
        self.status: str = status                  # "53"
```

**Properties:**
- `rfid_device_id`: RFID as 10-digit decimal string
- `local_time`: Formatted timestamp with timezone
- `status`: Status code without leading zeros ("53" not "053")

**Example:**
```python
rfid_data = RfidSwipeData(
    rfid_device_id="0437906573",
    local_time="2025-10-13 10:30:45 AM",
    status="53"
)
```

### StudentTeacherRfidTable

Database model for RFID card assignments.

```python
class StudentTeacherRfidTable:
    def __init__(self, id_val, rfid, person_id, person_type, start_date, end_date):
        self.id: int = id_val
        self.rfid: int = rfid                    # BIGINT
        self.person_id: int = person_id
        self.person_type: int = person_type      # 0=Student, 1=Staff
        self.start_date: date = start_date
        self.end_date: date = end_date           # NULL if active
```

### StudentSwipeAttendance

Database model for student attendance records.

```python
class StudentSwipeStudentAttendance:
    def __init__(self, id_val, student_id, date, swipe_time, swipe_type, status):
        self.id: int = id_val
        self.student_id: int = student_id
        self.date: date = date
        self.swipe_time: time = swipe_time
        self.swipe_type: int = swipe_type         # Always 0 (In)
        self.status: int = status                 # Always 1 (Present)
        # Note: AtteandanceType (typo in DB) = 0 (Automated)
```

### StaffSwipeAttendance

Database model for staff attendance records.

```python
class StaffSwipeAttendance:
    def __init__(self, id_val, user_id, date, swipe_time, swipe_type, status):
        self.id: int = id_val
        self.user_id: int = user_id
        self.date: date = date
        self.swipe_time: time = swipe_time
        self.swipe_type: int = swipe_type         # 0=In, 1=Out (alternates)
        self.status: int = status                 # Always 1 (Present)
```

### Enums

#### PersonType

```python
class PersonType(Enum):
    STUDENT = 0  # Student/Pupil
    STAFF = 1    # Teacher/Staff member
```

#### SwipeType

```python
class SwipeType(Enum):
    IN = 0   # Entry/Arrival
    OUT = 1  # Exit/Departure
```

**Usage:**
```python
if person_type == PersonType.STUDENT.value:
    # Process student attendance
    swipe_type = SwipeType.IN.value  # Always IN for students
```

---

## Core Classes

### SocketService

Main service class that orchestrates RFID processing.

#### Constructor

```python
def __init__(self, host: str, port: int)
```

**Parameters:**
- `host` (str): IP address to bind to
  - `"0.0.0.0"` - All network interfaces
  - `"127.0.0.1"` - Localhost only
  - `"192.168.1.100"` - Specific IP
- `port` (int): TCP port number (default: 9091)

**Example:**
```python
# Listen on all interfaces, port 9091
service = SocketService(host="0.0.0.0", port=9091)

# Listen on localhost only, port 8080
service = SocketService(host="127.0.0.1", port=8080)
```

#### Attributes

```python
self.host: str                           # Server host address
self.port: int                           # Server port number
self.data_queue: Queue                   # Async queue for RFID data
self.server: Server                      # Asyncio server instance
self.queue_task: Task                    # Queue processor task
self.loop: AbstractEventLoop             # Event loop reference
self.db_connection_failures: int         # Failed connection counter
self.last_db_error_time: datetime        # Last error timestamp
self.connection_pool: ThreadQueue        # DB connection pool
self.pool_lock: Lock                     # Pool thread lock
self.rfid_cache: dict                    # RFID lookup cache
self.cache_lock: Lock                    # Cache thread lock
```

---

## Public Methods

### async start()

Starts the socket server and begins accepting connections.

```python
async def start(self) -> None
```

**Behavior:**
1. Creates TCP server on specified host:port
2. Initializes queue processor
3. Begins accepting client connections
4. Runs until stopped or error occurs

**Raises:**
- `RuntimeError`: If port is already in use
- `OSError`: If cannot bind to address

**Example:**
```python
service = SocketService("0.0.0.0", 9091)
await service.start()
```

### async stop()

Gracefully stops the server and closes all connections.

```python
async def stop(self) -> None
```

**Behavior:**
1. Closes server socket (stops accepting new connections)
2. Cancels queue processor task
3. Waits for pending operations to complete
4. Closes all client connections

**Example:**
```python
await service.stop()
```

### parse_packet()

Parses raw packet data into RfidSwipeData object.

```python
def parse_packet(self, data: bytes) -> Optional[RfidSwipeData]
```

**Parameters:**
- `data` (bytes): Raw packet bytes from RFID device

**Returns:**
- `RfidSwipeData`: Parsed RFID data
- `None`: If packet is invalid or not RFID swipe

**Example:**
```python
packet = b"&&e136,862688071537186,053,1A2B3C4D,,251013103045,A,12.9716,N,77.5946,E,0.00,0.00"
rfid_data = service.parse_packet(packet)

if rfid_data:
    print(f"RFID: {rfid_data.rfid_device_id}")
    print(f"Time: {rfid_data.local_time}")
    print(f"Status: {rfid_data.status}")
```

### get_pooled_connection()

Gets a database connection from the pool.

```python
def get_pooled_connection(self) -> pyodbc.Connection
```

**Returns:**
- `pyodbc.Connection`: Ready-to-use database connection

**Behavior:**
- Returns existing connection from pool (fast)
- Creates new connection if pool is empty
- Tests connection health before returning
- Creates new connection if existing one is dead

**Example:**
```python
conn = service.get_pooled_connection()
cursor = conn.cursor()
cursor.execute("SELECT @@VERSION")
service.return_pooled_connection(conn)  # Return to pool
```

### return_pooled_connection()

Returns a connection to the pool for reuse.

```python
def return_pooled_connection(self, conn: pyodbc.Connection) -> None
```

**Parameters:**
- `conn`: Connection to return

**Behavior:**
- Adds connection back to pool if space available
- Closes connection if pool is full
- Handles errors gracefully

---

## Database Operations

### _process_student_attendance_fast()

Processes student RFID swipe and records attendance.

```python
def _process_student_attendance_fast(
    self, 
    cursor: pyodbc.Cursor,
    person_id: int,
    swipe_date: date,
    swipe_time: time
) -> None
```

**Parameters:**
- `cursor`: Database cursor
- `person_id`: Student ID
- `swipe_date`: Date of swipe
- `swipe_time`: Time of swipe

**Behavior:**
1. Checks for duplicate swipe within 15 seconds
2. If duplicate, logs and returns (no insert)
3. If not duplicate, inserts attendance record:
   - `SwipeType = 0` (In)
   - `Status = 1` (Present)
   - `AtteandanceType = 0` (Automated)

**SQL Query:**
```sql
-- Duplicate check
SELECT TOP 1 SwipeTime
FROM [dbo].[StudentSwipeAttendance]
WHERE StudentId = ? AND Date = ?
ORDER BY SwipeTime DESC;

-- Insert if not duplicate
INSERT INTO [dbo].[StudentSwipeAttendance] 
(StudentId, Date, SwipeTime, SwipeType, Status, AtteandanceType)
VALUES (?, ?, ?, 0, 1, 0);
```

**Example:**
```python
from datetime import date, time

cursor = conn.cursor()
service._process_student_attendance_fast(
    cursor,
    person_id=1001,
    swipe_date=date(2025, 10, 13),
    swipe_time=time(10, 30, 45)
)
```

### _process_staff_attendance_fast()

Processes staff RFID swipe and records attendance.

```python
def _process_staff_attendance_fast(
    self,
    cursor: pyodbc.Cursor,
    person_id: int,
    swipe_date: date,
    swipe_time: time
) -> None
```

**Parameters:**
- `cursor`: Database cursor
- `person_id`: Staff user ID
- `swipe_date`: Date of swipe
- `swipe_time`: Time of swipe

**Behavior:**
1. Checks for duplicate swipe within 15 seconds
2. If duplicate, logs and returns (no insert)
3. If not duplicate, determines swipe type:
   - If last swipe was IN (0), set to OUT (1)
   - If last swipe was OUT (1) or no last swipe, set to IN (0)
4. Inserts attendance record with alternating swipe type

**SQL Query:**
```sql
-- Duplicate check and insert with alternating logic
DECLARE @LastSwipeType INT;

SELECT TOP 1 @LastSwipeType = SwipeType
FROM [HRMS].[StaffSwipeAttendance]
WHERE UserId = ? AND Date = ?
ORDER BY SwipeTime DESC;

INSERT INTO [HRMS].[StaffSwipeAttendance] 
(UserId, Date, SwipeTime, SwipeType, Status)
VALUES (?, ?, ?, 
        CASE WHEN @LastSwipeType = 0 THEN 1 ELSE 0 END, 
        1);
```

### _get_or_fetch_rfid_info()

Retrieves RFID information from cache or database.

```python
def _get_or_fetch_rfid_info(
    self,
    cursor: pyodbc.Cursor,
    rfid_device_id: str,
    current_date: date
) -> Optional[dict]
```

**Parameters:**
- `cursor`: Database cursor
- `rfid_device_id`: RFID as decimal string ("0437906573")
- `current_date`: Date to check validity

**Returns:**
```python
{
    "person_id": 1001,      # Student/Staff ID
    "person_type": 0        # 0=Student, 1=Staff
}
```
- `None`: If RFID not found or inactive

**Caching:**
- Cache key: `"{rfid_device_id}_{current_date}"`
- Cache hit: Returns immediately (fast)
- Cache miss: Queries database, caches result
- Auto-cleanup: When cache exceeds 1000 entries, removes 100 oldest

**Example:**
```python
cursor = conn.cursor()
rfid_info = service._get_or_fetch_rfid_info(
    cursor,
    rfid_device_id="0437906573",
    current_date=date.today()
)

if rfid_info:
    print(f"Person ID: {rfid_info['person_id']}")
    print(f"Type: {'Student' if rfid_info['person_type']==0 else 'Staff'}")
```

---

## Configuration

### Database Configuration

```python
DB_CONFIG = {
    "DRIVER": "{ODBC Driver 17 for SQL Server}",
    "SERVER": "NGXP69\\SQLEXPRESS",
    "DATABASE": "SMSBackup16-08-2025",
    "UID": "SA",
    "PWD": "admin@123",
    "Encrypt": "yes",
    "TrustServerCertificate": "yes",
}
```

**Environment Variable Overrides:**
```python
"DRIVER": os.getenv("DB_DRIVER", "{ODBC Driver 17 for SQL Server}")
"SERVER": os.getenv("DB_SERVER", "NGXP69\\SQLEXPRESS")
"DATABASE": os.getenv("DB_DATABASE", "SMSBackup16-08-2025")
"UID": os.getenv("DB_USER", "SA")
"PWD": os.getenv("DB_PASSWORD", "admin@123")
```

### Performance Configuration

```python
# Connection pool
CONNECTION_POOL_SIZE = 5              # Number of pre-warmed connections
CONNECTION_POOL_MAX_OVERFLOW = 10     # Max additional connections

# Caching
RFID_CACHE_MAX_SIZE = 1000            # Max cached RFID lookups
RFID_CACHE_CLEANUP_SIZE = 100         # Cleanup batch size

# Retry logic
MAX_DB_RETRIES = 3                    # DB connection retry attempts
DB_RETRY_DELAY = 2                    # Delay between retries (seconds)
CONNECTION_TIMEOUT = 30               # DB connection timeout (seconds)

# Duplicate prevention
DUPLICATE_SWIPE_THRESHOLD_SECONDS = 15  # Ignore duplicates within N seconds
```

### Logging Configuration

```python
# Log files
LOG_FILE = "logs/socket_service.log"     # Main operational log
OUTPUT_FILE = "logs/tcp_data_log.txt"    # Raw packet data
ERROR_LOG_FILE = "logs/socket_errors.log"  # Error-only log

# Log level
logging.basicConfig(
    level=logging.INFO,  # INFO, DEBUG, WARNING, ERROR
    format="%(asctime)s [%(levelname)s] [%(funcName)s:%(lineno)d] %(message)s",
    handlers=[
        logging.FileHandler(LOG_FILE),
        logging.StreamHandler()
    ]
)
```

---

## Events and Logging

### Log Levels

| Level | Usage | Example |
|-------|-------|---------|
| `DEBUG` | Detailed diagnostics | "Cache hit for RFID 0437906573" |
| `INFO` | Normal operations | "✓ Attendance recorded in 3.45ms" |
| `WARNING` | Recoverable issues | "RFID not found or inactive" |
| `ERROR` | Serious problems | "Database error processing attendance" |

### Common Log Messages

#### Successful Processing
```
[INFO] Client connected: ('127.0.0.1', 54321)
[INFO] RFID swipe detected - Status: 053, RFID (hex): 1A2B3C4D, RFID (decimal): 0437906573
[INFO] ✓ Attendance recorded in 3.45ms - StudentID=1001, Date=2025-10-13, Time=10:30:45
```

#### Cache Operations
```
[DEBUG] Cache hit for RFID 0437906573
[DEBUG] Cache cleanup: removed 100 oldest entries
```

#### Duplicate Detection
```
[INFO] Duplicate swipe ignored for StudentID=1001 at 10:30:50 (within 15s of last swipe at 10:30:45)
```

#### Errors
```
[ERROR] Database error processing attendance: ('HY000', 'Timeout expired')
[ERROR] Invalid RFID format: NotANumber
[WARNING] RFID 9999999999 not found or inactive for date 2025-10-13
```

### Performance Metrics

Logged for every successful attendance record:

```
✓ Attendance recorded in {elapsed_time:.2f}ms - {PersonType}ID={person_id}, Date={date}, Time={time}
```

**Examples:**
```
✓ Attendance recorded in 2.34ms - StudentID=1001, Date=2025-10-13, Time=10:30:45
✓ Attendance recorded in 7.89ms - StaffID=2001, Date=2025-10-13, Time=09:15:30
```

---

## Error Handling

### Exception Hierarchy

```python
try:
    # RFID processing
except pyodbc.Error as e:
    # Database errors (connection, query, timeout)
    error_logger.error(f"Database error: {e}", exc_info=True)
except ValueError as e:
    # Data conversion errors (RFID hex to int)
    error_logger.error(f"Value error: {e}")
except asyncio.TimeoutError:
    # Network timeouts
    logger.warning(f"Timeout error")
except Exception as e:
    # Unexpected errors
    error_logger.error(f"Unexpected error: {e}", exc_info=True)
```

### Error Recovery

#### Database Connection Failure

**Strategy:** Exponential backoff with retries

```python
attempt = 1
while attempt <= MAX_DB_RETRIES:
    try:
        conn = pyodbc.connect(connection_string)
        break
    except pyodbc.Error:
        wait_time = DB_RETRY_DELAY * attempt
        await asyncio.sleep(wait_time)
        attempt += 1
```

**Example:**
- Attempt 1: Immediate
- Attempt 2: Wait 2 seconds
- Attempt 3: Wait 4 seconds
- Give up: After 3 attempts

#### Connection Pool Exhaustion

**Strategy:** Create new connection on-demand

```python
try:
    conn = self.connection_pool.get_nowait()
except Exception:
    # Pool empty, create new connection
    conn = self._create_db_connection()
```

#### Invalid RFID Data

**Strategy:** Log and skip

```python
if not self._validate_rfid_data(rfid_data):
    logger.debug("Skipping invalid RFID data")
    return  # Don't process
```

### Error Codes

| Error | Cause | Solution |
|-------|-------|----------|
| Port already in use | Another process using port 9091 | Kill process or change port |
| Login timeout | Can't reach SQL Server | Check network, firewall, SQL Server status |
| RFID not found | RFID not in database | Add RFID to StudentTeacherRfidTable |
| Invalid RFID format | Malformed packet | Check device configuration |
| Connection reset | Client disconnected | Normal, connection will be cleaned up |

---

## Integration Examples

### Example 1: Standalone Server

```python
import asyncio
from StudentStaffAttendanceSocket import SocketService

async def main():
    service = SocketService(host="0.0.0.0", port=9091)
    try:
        await service.start()
    except KeyboardInterrupt:
        await service.stop()

if __name__ == "__main__":
    asyncio.run(main())
```

### Example 2: Custom RFID Processing

```python
class CustomSocketService(SocketService):
    async def save_rfid_data(self, rfid_data):
        # Custom pre-processing
        print(f"Processing RFID: {rfid_data.rfid_device_id}")
        
        # Call parent implementation
        await super().save_rfid_data(rfid_data)
        
        # Custom post-processing
        # Send notification, update cache, etc.
```

### Example 3: Testing

```python
import socket

# Send test packet
sock = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
sock.connect(("localhost", 9091))

packet = b"&&e136,862688071537186,053,1A2B3C4D,,251013103045,A,12.9716,N,77.5946,E,0.00,0.00"
sock.send(packet)
sock.close()

print("Test packet sent!")
```

---

## Performance Optimization Tips

1. **Increase Connection Pool** for high traffic:
   ```python
   CONNECTION_POOL_SIZE = 10
   ```

2. **Increase Cache Size** for many unique RFIDs:
   ```python
   RFID_CACHE_MAX_SIZE = 5000
   ```

3. **Add Database Indexes**:
   ```sql
   CREATE INDEX IX_RFID ON StudentTeacherRfidTable(RFID, StartDate, EndDate);
   CREATE INDEX IX_Recent ON StudentSwipeAttendance(StudentId, Date, SwipeTime DESC);
   ```

4. **Monitor Performance**:
   ```bash
   grep "recorded in" logs/socket_service.log | awk '{print $9}' | sort -n
   ```

---

**Last Updated:** October 13, 2025  
**Version:** 2.0  
**API Stability:** Stable
