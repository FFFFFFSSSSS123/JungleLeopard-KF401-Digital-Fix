# Jungle Leopard KF401-DGT Digital Display Fix (`JL_vF_kf401Digital`)

A community-fixed version of the **Jungle Leopard KF401-DGT** CPU cooler digital display controller (`JL_Digital` / `JL_vF_kf401Digital`).

This fork fixes the common issues found in the stock software where:
- The cooler screen stays blank (`00`) on Windows startup or after waking from **Sleep / Hibernate** (even though the `.exe` is already running in Task Manager and previously required manual **End Task** + relaunch).
- CPU Temperature or CPU Wattage fails to read on modern Intel/AMD processors.

---

## What Was Fixed

1. **Reliable USB Serial (`CH554_CDC`) Handshake & Fragmented Read Handling**
   - Increased COM port probe timeout from `300ms` to `1000ms` during device scan so busy startups don't drop the handshake.
   - Buffered incoming serial bytes in `serialPort1_DataReceived` instead of discarding packets when the 16-byte handshake arrives in chunks.

2. **Automatic Reconnect Loop (`timer6`)**
   - Enabled background connection monitoring every 5 seconds.
   - Automatically re-scans and reconnects if no device was detected at boot (`PortName_cnt == 0`), if USB ports change, or if serial writes fail 4 consecutive times.

3. **Sleep / Wake Auto-Recovery (`SystemEvents.PowerModeChanged`)**
   - Automatically closes stale COM port handles and re-runs device handshake 3 seconds after Windows resumes from Sleep/Hibernate.

4. **Safe Config Path & Clean Autostart (`--autostart`)**
   - `SaveConfig()` now saves `Config_Data.Dat` in `AppDomain.CurrentDomain.BaseDirectory` rather than `Environment.CurrentDirectory` (preventing write issues in `System32` when launched via Task Scheduler).
   - Startup config loading no longer triggers redundant `HKLM\...\Run` registry writes.
   - Added `--autostart` CLI flag so Task Scheduler triggers exit silently if an instance is already running.

---

## Quick Start (Pre-built Release)

1. Download the latest `.zip` from the **[Releases](../../releases)** page.
2. Extract it to a permanent folder (for example, `C:\JL_vF_kf401Digital`).
3. Run `JL_vF_kf401Digital.exe` **as Administrator** *(Administrator privileges are required by `LibreHardwareMonitorLib` to read CPU temperature and wattage sensors)*.

### Recommended Windows Autostart Setup (Task Scheduler)

Because Windows `Run` registry keys cannot elevate applications automatically at logon, **Task Scheduler** is recommended:

1. Open **Task Scheduler** -> **Create Task**.
2. **General:**
   - Name: `JL KF401 Digital`
   - Check **Run with highest privileges**
3. **Triggers:**
   - New -> **At log on**
   - Check **Delay task for:** `10 seconds` *(lets USB Serial drivers initialize cleanly)*
4. **Actions:**
   - Program/script: `C:\JL_vF_kf401Digital\JL_vF_kf401Digital.exe`
   - Add arguments: `--autostart`
   - Start in: `C:\JL_vF_kf401Digital`
5. **Conditions:**
   - Uncheck *Start the task only if the computer is on AC power* (if using a laptop).

---

## Building from Source

### Requirements
- Windows x64
- **.NET Framework 4.7.2** Targeting Pack
- Visual Studio / MSBuild (or JetBrains Rider)
- NuGet CLI (to restore `packages.config`)

### Build Steps
```powershell
# 1. Restore NuGet packages
nuget restore JL_Digital.sln

# 2. Build Release x64
msbuild JL_Digital.csproj /t:Rebuild /p:Configuration=Release /p:Platform=x64
```

Output binaries will be generated in `bin\x64\Release\`.

---

## Disclaimer

This is an unofficial community patch for hardware compatibility and stability. Use at your own discretion. All original copyrights for `JL Digital` belong to their respective owners, and hardware sensor reading is powered by [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor).
