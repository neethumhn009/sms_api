"""
Helper script to check if port 9091 is in use and optionally kill the process.
"""
import subprocess
import sys


def check_port_usage(port=9091):
    """Check which process is using the specified port."""
    try:
        # Run netstat to find the process using the port
        result = subprocess.run(
            ["netstat", "-ano"],
            capture_output=True,
            text=True,
            check=True
        )
        
        lines = result.stdout.split('\n')
        processes = []
        
        for line in lines:
            if f':{port}' in line and 'LISTENING' in line:
                parts = line.split()
                if len(parts) >= 5:
                    pid = parts[-1]
                    processes.append({
                        'address': parts[1],
                        'pid': pid
                    })
        
        if not processes:
            print(f"✓ Port {port} is available (not in use)")
            return None
        
        print(f"✗ Port {port} is in use by the following process(es):")
        for proc in processes:
            print(f"  - Address: {proc['address']}, PID: {proc['pid']}")
            
            # Try to get process name
            try:
                tasklist_result = subprocess.run(
                    ["tasklist", "/FI", f"PID eq {proc['pid']}", "/FO", "CSV", "/NH"],
                    capture_output=True,
                    text=True,
                    check=True
                )
                if tasklist_result.stdout.strip():
                    process_name = tasklist_result.stdout.split(',')[0].strip('"')
                    print(f"    Process Name: {process_name}")
            except Exception:
                pass
        
        return processes
    
    except subprocess.CalledProcessError as e:
        print(f"Error running netstat: {e}")
        return None
    except Exception as e:
        print(f"Unexpected error: {e}")
        return None


def kill_process(pid):
    """Kill a process by PID."""
    try:
        result = subprocess.run(
            ["taskkill", "/PID", str(pid), "/F"],
            capture_output=True,
            text=True
        )
        if result.returncode == 0:
            print(f"✓ Successfully killed process {pid}")
            return True
        else:
            print(f"✗ Failed to kill process {pid}: {result.stderr}")
            return False
    except Exception as e:
        print(f"Error killing process: {e}")
        return False


def main():
    port = 9091
    print(f"Checking port {port}...\n")
    
    processes = check_port_usage(port)
    
    if not processes:
        return 0
    
    print("\nOptions:")
    print("  1. Kill the process(es) automatically")
    print("  2. Exit (kill manually)")
    
    try:
        choice = input("\nEnter your choice (1 or 2): ").strip()
        
        if choice == "1":
            print("\nKilling processes...")
            for proc in processes:
                kill_process(proc['pid'])
            
            print("\nRechecking port...")
            check_port_usage(port)
        else:
            print("\nTo kill manually, run:")
            for proc in processes:
                print(f"  taskkill /PID {proc['pid']} /F")
    
    except KeyboardInterrupt:
        print("\n\nOperation cancelled.")
        return 1
    
    return 0


if __name__ == "__main__":
    sys.exit(main())
