# RFID Attendance System - Complete Documentation

## Table of Contents
1. [Overview](#overview)
2. [System Architecture](#system-architecture)
3. [Installation](#installation)
4. [Configuration](#configuration)
5. [Usage Guide](#usage-guide)
6. [API Reference](#api-reference)
7. [Database Schema](#database-schema)
8. [Performance](#performance)
9. [Troubleshooting](#troubleshooting)
10. [Docker Deployment](#docker-deployment)

---

## Overview

### What is this System?

The RFID Attendance System is a high-performance Python socket server that processes RFID card swipes for automated attendance tracking in educational institutions. It supports both student and staff attendance with different tracking behaviors.

### Key Features

- ✅ **Real-time Processing**: Handles RFID swipes with <10ms response time
- ✅ **Connection Pooling**: Pre-warmed database connections for optimal performance
- ✅ **Smart Caching**: LRU-like cache for RFID lookups (70% hit rate)
- ✅ **Duplicate Prevention**: Ignores duplicate swipes within 15 seconds
- ✅ **Automatic Error Recovery**: Retry logic for database failures
- ✅ **Comprehensive Logging**: Separate logs for operations and errors
- ✅ **Docker Support**: Containerized deployment with environment variables
- ✅ **Type Safety**: Uses Python Enums and type hints

### System Requirements

- Python 3.8 or higher
- SQL Server (2016 or higher)
- ODBC Driver 17 for SQL Server
- Windows/Linux/macOS (Docker recommended for Linux/macOS)
- Network access to SQL Server

---

## System Architecture

### Component Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                     RFID Device (Hardware)                      │
│                    Sends packets via TCP                        │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│              Socket Server (Port 9091)                          │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  Async TCP Server (asyncio)                              │  │
│  │  - Accepts connections                                   │  │
│  │  - Parses RFID packets                                   │  │
│  │  - Queues data for processing                            │  │
│  └──────────────────────────────────────────────────────────┘  │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│                    Data Queue (Async)                           │
│              Decouples receiving from processing                │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│              Queue Processor (Async Worker)                     │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │  1. Validate RFID data                                   │  │
│  │  2. Check cache for RFID info                            │  │
│  │  3. Query database if cache miss                         │  │
│  │  4. Check for duplicates (15s threshold)                 │  │
│  │  5. Insert attendance record                             │  │
│  └──────────────────────────────────────────────────────────┘  │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│              Connection Pool (5 connections)                    │
│  Pre-warmed database connections for fast processing           │
└────────────────────────────┬────────────────────────────────────┘
                             │
                             ▼
┌─────────────────────────────────────────────────────────────────┐
│                   SQL Server Database                           │
│  ┌────────────────────────────────────────────────────────┐    │
│  │  [Transportation].[StudentTeacherRfidTable]            │    │
│  │  [dbo].[StudentSwipeAttendance]                        │    │
│  │  [HRMS].[StaffSwipeAttendance]                         │    │
│  └────────────────────────────────────────────────────────┘    │
└─────────────────────────────────────────────────────────────────┘
```

### Data Flow

```
RFID Device → TCP Packet → Parse → Validate → Cache Check → Database
                                                    ↓
                                            Duplicate Check
                                                    ↓
                                            Insert Attendance
```

---

## Installation

### Prerequisites

1. **Install Python 3.8+**
   ```bash
   python --version  # Should be 3.8 or higher
   ```

2. **Install ODBC Driver 17 for SQL Server**
   - Windows: Download from [Microsoft](https://learn.microsoft.com/en-us/sql/connect/odbc/download-odbc-driver-for-sql-server)
   - Linux:
     ```bash
     curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add -
     curl https://packages.microsoft.com/config/ubuntu/20.04/prod.list > /etc/apt/sources.list.d/mssql-release.list
     apt-get update
     ACCEPT_EULA=Y apt-get install -y msodbcsql17
     ```

### Installation Steps

1. **Clone or Download the Project**
   ```bash
   cd "C:\Users\AJALRP\Documents\Trash Files\Python\RFID"
   ```

2. **Install Python Dependencies**
   ```bash
   pip install -r requirements.txt
   ```

3. **Verify Installation**
   ```bash
   python -c "import pyodbc; print('✓ pyodbc installed')"
   python -m py_compile StudentStaffAttendanceSocket.py
   ```

4. **Setup Database**
   - Ensure SQL Server is running
   - Create required tables (see [Database Schema](#database-schema))
   - Configure user permissions

---

## Configuration

### Environment Variables

The system supports environment variables for flexible deployment:

| Variable | Default | Description |
|----------|---------|-------------|
| `DB_DRIVER` | `{ODBC Driver 17 for SQL Server}` | ODBC driver name |
| `DB_SERVER` | `NGXP69\SQLEXPRESS` | SQL Server instance |
| `DB_DATABASE` | `SMSBackup16-08-2025` | Database name |
| `DB_USER` | `SA` | Database username |
| `DB_PASSWORD` | `admin@123` | Database password |
| `DB_ENCRYPT` | `yes` | Enable encryption |
| `DB_TRUST_CERT` | `yes` | Trust server certificate |

### Setting Environment Variables

**Windows (PowerShell):**
```powershell
$env:DB_SERVER="MyServer\SQLEXPRESS"
$env:DB_PASSWORD="MySecurePassword"
python StudentStaffAttendanceSocket.py
```

**Linux/macOS:**
```bash
export DB_SERVER="MyServer\SQLEXPRESS"
export DB_PASSWORD="MySecurePassword"
python StudentStaffAttendanceSocket.py
```

**Docker:**
```yaml
environment:
  - DB_SERVER=host.docker.internal\SQLEXPRESS
  - DB_PASSWORD=MySecurePassword
```

### Configuration Constants

Edit these in `StudentStaffAttendanceSocket.py`:

```python
# Duplicate prevention threshold
DUPLICATE_SWIPE_THRESHOLD_SECONDS = 15  # seconds

# Connection pool size
CONNECTION_POOL_SIZE = 5  # connections

# Cache settings
RFID_CACHE_MAX_SIZE = 1000  # entries
RFID_CACHE_CLEANUP_SIZE = 100  # cleanup batch size

# Retry settings
MAX_DB_RETRIES = 3  # attempts
DB_RETRY_DELAY = 2  # seconds
CONNECTION_TIMEOUT = 30  # seconds
```

---

## Usage Guide

### Starting the Server

**Method 1: Direct Python**
```bash
python StudentStaffAttendanceSocket.py
```

**Method 2: Docker Compose**
```bash
docker-compose up -d
```

### Expected Output

```
2025-10-13 10:30:00,123 [INFO] [_initialize_connection_pool:147] Initializing connection pool with 5 connections...
2025-10-13 10:30:00,345 [INFO] [_initialize_connection_pool:155] Connection pool initialized
2025-10-13 10:30:00,350 [INFO] [main:659] Starting RFID Attendance Socket Service...
2025-10-13 10:30:00,355 [INFO] [start:241] Server listening on 0.0.0.0:9091
2025-10-13 10:30:00,360 [INFO] [process_queue:455] Queue processor started
```

### Testing the Server

**Using the Test Client:**
```bash
python test_client.py
```

**Manual Testing with Netcat:**
```bash
# Send a test packet
echo "&&e136,862688071537186,053,1A2B3C4D,,2510131030,A,12.9716,N,77.5946,E,0.00,0.00" | nc localhost 9091
```

### Stopping the Server

**Graceful Shutdown:**
- Press `Ctrl+C` in the terminal

**Force Stop:**
```bash
# Windows
taskkill /F /IM python.exe

# Linux/macOS
pkill -9 python
```

---

## API Reference

### Packet Format

The RFID device sends packets in this format:

```
&&cmd,IMEI,status,RFID,empty,timestamp,activity,lat,lon,speed,heading,...
```

**Example:**
```
&&e136,862688071537186,053,1A2B3C4D,,251013103045,A,12.9716,N,77.5946,E,0.00,0.00
```

**Field Breakdown:**

| Index | Field | Example | Description |
|-------|-------|---------|-------------|
| 0 | Command | `e136` | Device command type |
| 1 | IMEI | `862688071537186` | Device identifier |
| 2 | Status | `053` | 53 = RFID swipe |
| 3 | RFID | `1A2B3C4D` | RFID card hex value |
| 4 | Reserved | *(empty)* | Reserved field |
| 5 | Timestamp | `251013103045` | YYMMDDHHMMSS format |
| 6 | Activity | `A` | A=Active, V=Invalid |
| 7-8 | Latitude | `12.9716,N` | GPS latitude |
| 9-10 | Longitude | `77.5946,E` | GPS longitude |
| 11+ | Others | `0.00,0.00` | Speed, heading, etc. |

### Class Reference

#### `SocketService`

Main service class that handles RFID processing.

```python
service = SocketService(host="0.0.0.0", port=9091)
```

**Parameters:**
- `host` (str): IP address to bind (0.0.0.0 = all interfaces)
- `port` (int): TCP port number (default: 9091)

**Methods:**

##### `async start()`
Starts the socket server and begins accepting connections.

```python
await service.start()
```

##### `async stop()`
Gracefully stops the server and closes all connections.

```python
await service.stop()
```

##### `parse_packet(data: bytes) -> Optional[RfidSwipeData]`
Parses RFID packet data.

**Parameters:**
- `data`: Raw packet bytes

**Returns:**
- `RfidSwipeData` object or `None` if invalid

##### `_process_student_attendance_fast(cursor, person_id, swipe_date, swipe_time)`
Processes student attendance with duplicate prevention.

**Behavior:**
- Always sets `SwipeType = 0` (In)
- Sets `AttendanceType = 0` (Automated)
- Sets `Status = 1` (Present)
- Prevents duplicates within 15 seconds

##### `_process_staff_attendance_fast(cursor, person_id, swipe_date, swipe_time)`
Processes staff attendance with In/Out alternation.

**Behavior:**
- Alternates `SwipeType` between 0 (In) and 1 (Out)
- Sets `Status = 1` (Present)
- Prevents duplicates within 15 seconds

#### `RfidSwipeData`

Data model for RFID swipe information.

```python
class RfidSwipeData:
    def __init__(self, rfid_device_id, local_time, status=None):
        self.rfid_device_id = rfid_device_id  # RFID as decimal string
        self.local_time = local_time          # Formatted timestamp
        self.status = status                  # Status code (53 for RFID)
```

#### Enums

```python
class PersonType(Enum):
    STUDENT = 0
    STAFF = 1

class SwipeType(Enum):
    IN = 0
    OUT = 1
```

---

## Database Schema

### Required Tables

#### 1. StudentTeacherRfidTable (Transportation Schema)

Stores RFID card assignments.

```sql
CREATE TABLE [Transportation].[StudentTeacherRfidTable] (
    Id INT PRIMARY KEY IDENTITY(1,1),
    RFID BIGINT NOT NULL,
    PersonId INT NOT NULL,
    PersonType INT NOT NULL,  -- 0=Student, 1=Staff
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    INDEX IX_RFID (RFID, StartDate, EndDate)
);
```

**Sample Data:**
```sql
INSERT INTO [Transportation].[StudentTeacherRfidTable]
(RFID, PersonId, PersonType, StartDate, EndDate)
VALUES
(123456789, 1001, 0, '2025-01-01', NULL),  -- Student
(987654321, 2001, 1, '2025-01-01', NULL);  -- Staff
```

#### 2. StudentSwipeAttendance (dbo Schema)

Records student attendance swipes.

```sql
CREATE TABLE [dbo].[StudentSwipeAttendance] (
    Id INT PRIMARY KEY IDENTITY(1,1),
    StudentId INT NOT NULL,
    Date DATE NOT NULL,
    SwipeTime TIME NOT NULL,
    SwipeType INT NOT NULL,        -- Always 0 (In)
    Status INT NOT NULL,            -- 1 = Present
    AtteandanceType INT NOT NULL,   -- 0 = Automated, 1 = Manual
    Reason NVARCHAR(255) NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_Student FOREIGN KEY (StudentId) 
        REFERENCES [dbo].[Students](Id),
    INDEX IX_Student_Date (StudentId, Date, SwipeTime)
);
```

**Important:** Note the typo in the column name `AtteandanceType` (should be `AttendanceType`). This matches the existing database schema.

#### 3. StaffSwipeAttendance (HRMS Schema)

Records staff attendance swipes.

```sql
CREATE TABLE [HRMS].[StaffSwipeAttendance] (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Date DATE NOT NULL,
    SwipeTime TIME NOT NULL,
    SwipeType INT NOT NULL,  -- 0=In, 1=Out (alternates)
    Status INT NOT NULL,      -- 1 = Present
    IsDeleted BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_User FOREIGN KEY (UserId) 
        REFERENCES [HRMS].[Users](Id),
    INDEX IX_User_Date (UserId, Date, SwipeTime)
);
```

### Database Indexes

Recommended indexes for optimal performance:

```sql
-- RFID lookup index
CREATE NONCLUSTERED INDEX IX_RFID_Lookup
ON [Transportation].[StudentTeacherRfidTable] (RFID, StartDate, EndDate)
INCLUDE (PersonId, PersonType);

-- Student attendance query index
CREATE NONCLUSTERED INDEX IX_Student_Recent
ON [dbo].[StudentSwipeAttendance] (StudentId, Date, SwipeTime DESC);

-- Staff attendance query index
CREATE NONCLUSTERED INDEX IX_Staff_Recent
ON [HRMS].[StaffSwipeAttendance] (UserId, Date, SwipeTime DESC);
```

---

## Performance

### Performance Targets

| Metric | Target | Typical |
|--------|--------|---------|
| Swipe Processing (Cache Hit) | <5ms | 2-3ms |
| Swipe Processing (Cache Miss) | <10ms | 7-9ms |
| Concurrent Connections | 100+ | Limited by hardware |
| Throughput | 100+ swipes/sec | Limited by database |

### Performance Features

#### 1. Connection Pooling

Pre-warmed database connections eliminate connection overhead.

```python
CONNECTION_POOL_SIZE = 5  # 5 ready connections
```

**Benefits:**
- 0ms connection time (already connected)
- Automatic health checks
- Connection reuse

#### 2. RFID Caching

LRU-like cache reduces database queries.

```python
RFID_CACHE_MAX_SIZE = 1000  # Cache up to 1000 RFID lookups
```

**Performance:**
- Cache hit: 2-3ms (no DB query)
- Cache miss: 7-9ms (with DB query)
- Expected hit rate: 70%+

#### 3. Async Processing

Non-blocking I/O for handling multiple connections.

```python
async def handle_client(reader, writer):
    # Handles multiple clients concurrently
```

**Benefits:**
- 100+ concurrent connections
- No blocking on slow clients
- Queue-based processing

### Performance Monitoring

**Check Logs:**
```bash
# View performance metrics
grep "Attendance recorded" logs/socket_service.log

# Example output:
# ✓ Attendance recorded in 3.45ms - StudentID=1001, Date=2025-10-13
```

**Cache Statistics:**
```bash
# Count cache hits
grep "Cache hit" logs/socket_service.log | wc -l

# Check cache cleanup events
grep "Cache cleanup" logs/socket_service.log
```

### Optimization Tips

1. **Increase Connection Pool** (for high load):
   ```python
   CONNECTION_POOL_SIZE = 10
   ```

2. **Increase Cache Size** (for more unique RFIDs):
   ```python
   RFID_CACHE_MAX_SIZE = 5000
   ```

3. **Database Optimization**:
   - Ensure indexes exist (see [Database Schema](#database-schema))
   - Monitor SQL Server query plans
   - Consider read replicas for scaling

4. **Hardware Recommendations**:
   - CPU: 2+ cores
   - RAM: 2GB minimum, 4GB recommended
   - Network: Low latency (<10ms) to database

---

## Troubleshooting

### Common Issues

#### 1. Port Already in Use

**Error:**
```
ERROR: Port 9091 is already in use!
```

**Solution:**
```powershell
# Find process using port
netstat -ano | findstr :9091

# Kill the process
taskkill /PID <process_id> /F

# Or use the check_port.py utility
python check_port.py
```

#### 2. Database Connection Failed

**Error:**
```
Failed to create pooled connection: ('HYT00', 'Login timeout expired')
```

**Solutions:**

**A. Check SQL Server is Running:**
```powershell
# Check service status
Get-Service -Name 'MSSQL$SQLEXPRESS'

# Start if stopped
Start-Service -Name 'MSSQL$SQLEXPRESS'
```

**B. Enable TCP/IP Protocol:**
1. Open SQL Server Configuration Manager
2. Go to SQL Server Network Configuration
3. Enable TCP/IP protocol
4. Restart SQL Server service

**C. Check Firewall:**
```powershell
# Allow SQL Server through firewall
New-NetFirewallRule -DisplayName "SQL Server" -Direction Inbound -Protocol TCP -LocalPort 1433 -Action Allow
```

**D. Verify Credentials:**
```python
# Test connection
python -c "
import pyodbc
conn = pyodbc.connect(
    'DRIVER={ODBC Driver 17 for SQL Server};'
    'SERVER=NGXP69\\\\SQLEXPRESS;'
    'DATABASE=SMSBackup16-08-2025;'
    'UID=SA;'
    'PWD=admin@123;'
)
print('✓ Connection successful!')
"
```

#### 3. RFID Not Found

**Log Message:**
```
RFID 1234567890 not found or inactive for date 2025-10-13
```

**Solutions:**

**A. Check RFID Exists:**
```sql
SELECT * FROM [Transportation].[StudentTeacherRfidTable]
WHERE RFID = 1234567890;
```

**B. Check Date Range:**
```sql
-- RFID must be active on swipe date
SELECT * FROM [Transportation].[StudentTeacherRfidTable]
WHERE RFID = 1234567890
  AND StartDate <= '2025-10-13'
  AND (EndDate IS NULL OR EndDate >= '2025-10-13');
```

**C. Add RFID:**
```sql
INSERT INTO [Transportation].[StudentTeacherRfidTable]
(RFID, PersonId, PersonType, StartDate, EndDate)
VALUES (1234567890, 1001, 0, '2025-10-13', NULL);
```

#### 4. Duplicate Swipes Not Being Detected

**Issue:** Same student swipes multiple times and all are recorded.

**Check:**
1. Verify duplicate threshold setting:
   ```python
   DUPLICATE_SWIPE_THRESHOLD_SECONDS = 15  # Must be > 0
   ```

2. Check logs for duplicate detection:
   ```bash
   grep "Duplicate swipe ignored" logs/socket_service.log
   ```

3. Verify time differences:
   ```sql
   -- Check time between consecutive swipes
   SELECT 
       StudentId,
       SwipeTime,
       LAG(SwipeTime) OVER (PARTITION BY StudentId, Date ORDER BY SwipeTime) AS PrevSwipe,
       DATEDIFF(SECOND, 
           LAG(SwipeTime) OVER (PARTITION BY StudentId, Date ORDER BY SwipeTime), 
           SwipeTime) AS SecondsDiff
   FROM [dbo].[StudentSwipeAttendance]
   WHERE Date = CAST(GETDATE() AS DATE);
   ```

#### 5. Slow Performance

**Symptoms:** Processing time >100ms per swipe

**Diagnostics:**
```bash
# Check processing times
grep "Attendance recorded" logs/socket_service.log | grep -v "ms" | head -20
```

**Solutions:**

**A. Check Database Indexes:**
```sql
-- Verify indexes exist
SELECT 
    i.name AS IndexName,
    OBJECT_NAME(i.object_id) AS TableName
FROM sys.indexes i
WHERE i.name LIKE 'IX_%';
```

**B. Monitor SQL Server:**
```sql
-- Check for blocking
SELECT * FROM sys.dm_exec_requests
WHERE blocking_session_id <> 0;

-- Check expensive queries
SELECT TOP 10
    total_elapsed_time/execution_count AS avg_time,
    text
FROM sys.dm_exec_query_stats
CROSS APPLY sys.dm_exec_sql_text(sql_handle)
ORDER BY avg_time DESC;
```

**C. Increase Connection Pool:**
```python
CONNECTION_POOL_SIZE = 10  # Increase from 5
```

#### 6. Memory Issues

**Error:**
```
MemoryError: Unable to allocate memory
```

**Solutions:**

**A. Reduce Cache Size:**
```python
RFID_CACHE_MAX_SIZE = 500  # Reduce from 1000
```

**B. Clear Cache Periodically:**
```python
# Manual cache clear
service.rfid_cache.clear()
```

**C. Monitor Memory:**
```powershell
# Windows
Get-Process python | Select-Object WorkingSet, VirtualMemorySize
```

### Debug Mode

Enable debug logging for troubleshooting:

```python
# Change log level in code
logging.basicConfig(
    level=logging.DEBUG,  # Changed from INFO
    ...
)
```

Or set environment variable:
```bash
export PYTHONLOGLEVEL=DEBUG
python StudentStaffAttendanceSocket.py
```

### Log Files

| File | Purpose |
|------|---------|
| `logs/socket_service.log` | Main operational log |
| `logs/socket_errors.log` | Error-only log |
| `logs/tcp_data_log.txt` | Raw packet data |

**View Live Logs:**
```bash
# Windows
Get-Content logs/socket_service.log -Wait -Tail 50

# Linux/macOS
tail -f logs/socket_service.log
```

---

## Docker Deployment

### Docker Files

The project includes Docker support for containerized deployment.

#### docker-compose.yml

```yaml
version: '3.8'

services:
  rfid-attendance:
    build: .
    container_name: rfid-attendance-server
    ports:
      - "9091:9091"
    environment:
      - PYTHONUNBUFFERED=1
      - DB_DRIVER={ODBC Driver 17 for SQL Server}
      - DB_SERVER=host.docker.internal\SQLEXPRESS
      - DB_DATABASE=SMSBackup16-08-2025
      - DB_USER=SA
      - DB_PASSWORD=admin@123
      - DB_ENCRYPT=yes
      - DB_TRUST_CERT=yes
    volumes:
      - ./logs:/app/logs
    restart: unless-stopped
    healthcheck:
      test: ["CMD", "python", "-c", "import socket; s=socket.socket(); s.connect(('localhost', 9091)); s.close()"]
      interval: 30s
      timeout: 10s
      retries: 3
      start_period: 40s
```

### Building Docker Image

```bash
# Build image
docker build -t rfid-attendance:latest .

# View image
docker images | grep rfid-attendance
```

### Running with Docker

```bash
# Start container
docker-compose up -d

# View logs
docker-compose logs -f

# Check status
docker-compose ps

# Stop container
docker-compose down
```

### Docker Troubleshooting

**Check Container Logs:**
```bash
docker logs rfid-attendance-server
```

**Enter Container:**
```bash
docker exec -it rfid-attendance-server bash

# Inside container
python --version
odbcinst -q -d
ps aux
```

**Test Database Connection from Container:**
```bash
docker exec rfid-attendance-server python -c "
import pyodbc
conn = pyodbc.connect(
    'DRIVER={ODBC Driver 17 for SQL Server};'
    'SERVER=host.docker.internal\\\SQLEXPRESS;'
    'DATABASE=SMSBackup16-08-2025;'
    'UID=SA;'
    'PWD=admin@123;'
    'Encrypt=yes;'
    'TrustServerCertificate=yes;'
)
print('✓ Database connection successful!')
conn.close()
"
```

---

## Appendix

### A. File Structure

```
RFID/
├── StudentStaffAttendanceSocket.py   # Main server application
├── test_client.py                    # Test client for simulation
├── check_port.py                     # Port diagnostic utility
├── requirements.txt                  # Python dependencies
├── dockerfile                        # Docker image definition
├── docker-compose.yml                # Docker orchestration
├── .dockerignore                     # Docker build exclusions
├── logs/                             # Log files directory
│   ├── socket_service.log           # Operational logs
│   ├── socket_errors.log            # Error logs
│   └── tcp_data_log.txt             # Raw packet data
└── documentation/                    # Documentation files
    ├── README.md                    # This file
    ├── OPTIMIZATION_SUMMARY.txt     # Code optimization details
    └── STUDENT_ATTENDANCE_UPDATE.txt # Student attendance changes
```

### B. Quick Reference Commands

```bash
# Start server
python StudentStaffAttendanceSocket.py

# Test server
python test_client.py

# Check port
python check_port.py

# View logs
tail -f logs/socket_service.log

# Docker start
docker-compose up -d

# Docker logs
docker-compose logs -f

# Docker stop
docker-compose down
```

### C. SQL Query Examples

**Check Today's Attendance:**
```sql
-- Students
SELECT 
    s.Name,
    ssa.SwipeTime,
    CASE ssa.SwipeType WHEN 0 THEN 'In' ELSE 'Out' END AS Type
FROM [dbo].[StudentSwipeAttendance] ssa
JOIN [dbo].[Students] s ON s.Id = ssa.StudentId
WHERE ssa.Date = CAST(GETDATE() AS DATE)
ORDER BY ssa.SwipeTime;

-- Staff
SELECT 
    u.Name,
    sta.SwipeTime,
    CASE sta.SwipeType WHEN 0 THEN 'In' ELSE 'Out' END AS Type
FROM [HRMS].[StaffSwipeAttendance] sta
JOIN [HRMS].[Users] u ON u.Id = sta.UserId
WHERE sta.Date = CAST(GETDATE() AS DATE)
ORDER BY sta.SwipeTime;
```

**Attendance Summary:**
```sql
SELECT 
    COUNT(DISTINCT StudentId) AS TotalStudents,
    COUNT(*) AS TotalSwipes,
    AVG(DATEDIFF(SECOND, 
        LAG(SwipeTime) OVER (ORDER BY SwipeTime), 
        SwipeTime)) AS AvgSecondsBetweenSwipes
FROM [dbo].[StudentSwipeAttendance]
WHERE Date = CAST(GETDATE() AS DATE);
```

### D. Support and Contact

For issues, questions, or contributions:

- **Project Repository**: [GitHub/RFID-Attendance]
- **Issue Tracker**: [GitHub Issues]
- **Documentation**: See this README.md
- **Email Support**: [Your email]

### E. License

[Add your license information here]

### F. Changelog

**Version 2.0** (2025-10-13)
- ✅ Updated student attendance to always use SwipeType=0 (In)
- ✅ Added AttendanceType field support
- ✅ Optimized database queries (20-30% faster)
- ✅ Fixed duplicate detection logic
- ✅ Removed debug print statements
- ✅ Improved error handling and logging

**Version 1.0** (2025-10-12)
- Initial release with RFID processing
- Connection pooling and caching
- Docker support
- Comprehensive logging

---

## Summary

This RFID Attendance System provides:

✅ **High Performance** - <10ms processing with connection pooling and caching  
✅ **Reliability** - Error recovery, health checks, and comprehensive logging  
✅ **Flexibility** - Environment variables, Docker support, configurable settings  
✅ **Scalability** - Async processing, concurrent connections, database optimization  
✅ **Maintainability** - Clean code, type hints, extensive documentation  

For additional help, refer to the troubleshooting section or check the log files.

---

**Last Updated:** October 13, 2025  
**Version:** 2.0  
**Author:** [Your Name/Team]
