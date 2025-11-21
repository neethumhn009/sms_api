# RFID Attendance System - Quick Start Guide

## 🚀 Get Started in 5 Minutes

### Step 1: Install Dependencies (2 minutes)

```bash
# Install Python packages
pip install pyodbc

# Verify installation
python -c "import pyodbc; print('✓ Ready to go!')"
```

### Step 2: Configure Database (1 minute)

**Option A: Use Default Settings**
- Server: `NGXP69\SQLEXPRESS`
- Database: `SMSBackup16-08-2025`
- Username: `SA`
- Password: `admin@123`

**Option B: Custom Settings**
```powershell
$env:DB_SERVER="YourServer\SQLEXPRESS"
$env:DB_DATABASE="YourDatabase"
$env:DB_PASSWORD="YourPassword"
```

### Step 3: Run the Server (1 minute)

```bash
python StudentStaffAttendanceSocket.py
```

**Expected Output:**
```
2025-10-13 10:30:00 [INFO] Initializing connection pool with 5 connections...
2025-10-13 10:30:00 [INFO] Connection pool initialized
2025-10-13 10:30:00 [INFO] Starting RFID Attendance Socket Service...
2025-10-13 10:30:00 [INFO] Server listening on 0.0.0.0:9091
```

### Step 4: Test It (1 minute)

**Open another terminal and run:**
```bash
python test_client.py
```

**You should see:**
```
✓ Connection successful!
✓ Data sent successfully!
✓ Server response received!
```

### Step 5: Check Results

```sql
-- Check attendance records
SELECT TOP 10 * 
FROM [dbo].[StudentSwipeAttendance]
ORDER BY SwipeTime DESC;
```

---

## 📋 What Happens When?

### Student Swipes RFID Card

```
1. RFID Device → Sends packet to port 9091
2. Server → Parses packet (extracts RFID, timestamp)
3. Server → Checks cache for RFID info
4. Server → Checks for duplicate (within 15 seconds)
5. Server → Inserts attendance record:
   - SwipeType = 0 (In)
   - Status = 1 (Present)  
   - AttendanceType = 0 (Automated)
6. Server → Logs: "✓ Attendance recorded in 3.45ms"
```

### Staff Swipes RFID Card

```
Same as student, but:
   - SwipeType alternates: 0 (In) → 1 (Out) → 0 (In)
```

---

## ⚙️ Configuration

### Change Duplicate Threshold

Edit `StudentStaffAttendanceSocket.py`:
```python
DUPLICATE_SWIPE_THRESHOLD_SECONDS = 30  # Changed from 15 to 30
```

### Change Port

```python
# In main() function:
service = SocketService(host="0.0.0.0", port=8080)  # Changed from 9091
```

### Enable Debug Logging

```python
logging.basicConfig(
    level=logging.DEBUG,  # Changed from INFO
    ...
)
```

---

## 🐛 Common Issues

### Port Already in Use

```bash
python check_port.py
# Follow prompts to kill the process
```

### Can't Connect to Database

```bash
# Test connection
python -c "
import pyodbc
conn = pyodbc.connect(
    'DRIVER={ODBC Driver 17 for SQL Server};'
    'SERVER=NGXP69\\\\SQLEXPRESS;'
    'DATABASE=SMSBackup16-08-2025;'
    'UID=SA;PWD=admin@123;'
)
print('✓ Connection works!')
"
```

**If fails:**
1. Check SQL Server is running
2. Enable TCP/IP in SQL Server Configuration Manager
3. Check firewall allows port 1433
4. Verify username/password

### RFID Not Found

**Add RFID to database:**
```sql
INSERT INTO [Transportation].[StudentTeacherRfidTable]
(RFID, PersonId, PersonType, StartDate, EndDate)
VALUES 
(1234567890, 1001, 0, '2025-01-01', NULL);  -- Student
--         ↑     ↑    ↑  PersonType: 0=Student, 1=Staff
```

---

## 📊 Monitor Performance

### Check Processing Time

```bash
# View recent performance
grep "Attendance recorded" logs/socket_service.log | tail -20

# Example output:
# ✓ Attendance recorded in 2.34ms - StudentID=1001
# ✓ Attendance recorded in 3.45ms - StudentID=1002
# ✓ Attendance recorded in 1.89ms - StudentID=1003
```

### Check Cache Hit Rate

```bash
# Count cache hits
grep "Cache hit" logs/socket_service.log | wc -l

# Count cache misses
grep "Cache miss" logs/socket_service.log | wc -l
```

---

## 🐳 Docker Quick Start

### Build and Run

```bash
# Start with Docker Compose
docker-compose up -d

# View logs
docker-compose logs -f

# Stop
docker-compose down
```

### Test from Container

```bash
docker exec rfid-attendance-server python test_client.py
```

---

## 📝 Database Quick Reference

### Required Tables

1. **StudentTeacherRfidTable** - Links RFID cards to people
2. **StudentSwipeAttendance** - Records student swipes
3. **StaffSwipeAttendance** - Records staff swipes

### Check Today's Attendance

```sql
-- Students
SELECT COUNT(DISTINCT StudentId) AS PresentStudents
FROM [dbo].[StudentSwipeAttendance]
WHERE Date = CAST(GETDATE() AS DATE);

-- Staff
SELECT COUNT(DISTINCT UserId) AS PresentStaff
FROM [HRMS].[StaffSwipeAttendance]
WHERE Date = CAST(GETDATE() AS DATE);
```

---

## 🎯 Performance Targets

| Metric | Target | Typical |
|--------|--------|---------|
| Processing Time (Cache Hit) | <5ms | 2-3ms |
| Processing Time (Cache Miss) | <10ms | 7-9ms |
| Concurrent Connections | 100+ | ∞ |
| Cache Hit Rate | >70% | 70-80% |

---

## 🔧 Quick Commands

```bash
# Start server
python StudentStaffAttendanceSocket.py

# Test server
python test_client.py

# Check port
python check_port.py

# View logs (live)
tail -f logs/socket_service.log

# Check errors only
tail -f logs/socket_errors.log

# Syntax check
python -m py_compile StudentStaffAttendanceSocket.py
```

---

## 📖 Need More Help?

- **Full Documentation**: See `README.md`
- **Troubleshooting**: See "Troubleshooting" section in README.md
- **Configuration**: See "Configuration" section in README.md
- **API Reference**: See "API Reference" section in README.md

---

## ✅ Quick Checklist

Before deploying to production:

- [ ] SQL Server is running and accessible
- [ ] Required tables exist with proper indexes
- [ ] RFID cards are registered in StudentTeacherRfidTable
- [ ] Test client works successfully
- [ ] Logs show successful attendance recording
- [ ] Performance is <10ms per swipe
- [ ] Duplicate detection is working (test within 15 seconds)
- [ ] Error handling tested (disconnect database, reconnect)

---

## 🎉 You're Ready!

The system is now processing RFID swipes and recording attendance automatically!

**Next Steps:**
1. Connect your RFID device to port 9091
2. Monitor logs for successful processing
3. Query database to see attendance records
4. Enjoy automated attendance tracking! 🚀

---

**Questions?** Check the full README.md for comprehensive documentation.
