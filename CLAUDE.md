# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

**ModbusTcpDemo** is a standalone WinForms desktop application that simulates a Modbus TCP Server + Client pair. It is designed as a portfolio/showcase project for industrial automation roles. The project was extracted and refactored from the parent `ActiveShuttleTrigger` application, keeping only the Modbus communication core and redesigning the UI for clarity and modern appearance.

### What it does

- Starts a **Modbus TCP Server** (slave) on a user-specified IP:Port
- An **embedded Modbus TCP Client** (master) auto-connects to the server
- Polls 24 coils (addresses 0–23) every 1 second and displays their values in a DataGridView
- Users can manually toggle coil values via checkboxes (Write Single Coil, FC05)
- An optional **simulator** randomly flips coil values on the server side to demonstrate external device writes
- All events (connect, disconnect, poll, write, errors) are logged to a **dark-themed log panel** and optionally to a **log4net file** (`LOG/log.txt`)
- Clean architecture: **Core class library** (no UI dependencies) + **WinForms UI** project

## Build

This is a .NET Framework 4.8 solution with two projects in traditional (non-SDK) `.csproj` format.

### Prerequisites

- Windows 7+
- .NET Framework 4.8
- .NET SDK 10.0+ (for `dotnet build`) — OR — Visual Studio 2015+ with .NET desktop workload

### Build Commands

```bash
# From the ModbusTcpDemo directory:
dotnet build ModbusTcpDemo.sln -c Debug
dotnet build ModbusTcpDemo.sln -c Release
```

Or open `ModbusTcpDemo.sln` in Visual Studio and press F5.

**Important:** The solution has TWO projects. `ModbusTcpDemo.Core` is a class library (cannot be started directly). `ModbusTcpDemo.UI` is the WinForms executable. Right-click `ModbusTcpDemo.UI` → **Set as Startup Project** before running in VS.

### Output

- Debug: `src/ModbusTcpDemo.UI/bin/Debug/ModbusTcpDemo.exe`
- Release: `src/ModbusTcpDemo.UI/bin/Release/ModbusTcpDemo.exe`

### NuGet Dependencies

Only one external dependency: **NModbus 3.0.81**. The package is referenced via `packages.config` with a HintPath pointing to the parent project's shared `packages/` folder (3 levels up: `..\..\..\packages\`). If moving this project to a standalone location, run `nuget restore` first or update the HintPath.

log4net 2.0.12 is also referenced (from the same shared packages folder) for optional file logging.

## Architecture

```
ModbusTcpDemo/
├── ModbusTcpDemo.sln
├── CLAUDE.md
├── README.md
├── LICENSE (MIT)
├── .gitignore
├── docs/screenshots/
└── src/
    ├── ModbusTcpDemo.Core/          # Class Library — zero UI dependencies
    │   ├── Services/
    │   │   ├── ModbusServerService.cs   # Modbus TCP Slave wrapper
    │   │   └── ModbusClientService.cs   # Modbus TCP Master wrapper
    │   └── Models/
    │       └── ModbusLogEventArgs.cs    # Timestamped log entry DTO
    └── ModbusTcpDemo.UI/            # WinForms Application
        ├── MainForm.cs                 # All form logic (event handlers, log, simulator)
        ├── MainForm.Designer.cs        # Control declarations and layout
        ├── MainForm.resx
        ├── Program.cs                  # Entry point
        └── log4net.config              # log4net rolling file configuration
```

### Communication Flow

```
[User clicks Start] → MainForm → ServerService.Start()
                                → ClientService.Connect() + StartPolling()

[1s timer fires] → ClientService.OnPollElapsed() → ReadCoils(0, 24)
    → CoilsUpdated event → MainForm (via BeginInvoke) → RefreshCoilTable()

[User checks checkbox] → CellValueChanged → ClientService.WriteSingleCoil()

[Simulator timer] → ServerService.SetCoilValue() → Client polls → table updates
```

All Core→UI communication is event-driven. Core has zero references to `System.Windows.Forms`.

## Key Design Patterns

### Thread Safety

| Pattern | Where | Why |
|---|---|---|
| `lock(_lock)` | `ModbusClientService` — all `_master.ReadCoils()` / `WriteSingleCoil()` calls | NModbus `IModbusMaster` is not thread-safe |
| `AutoReset = false` Timer | `ModbusClientService.StartPolling()` | Single-shot timer, re-arms after each read to prevent overlapping polls under slow network |
| `BeginInvoke` + `IsDisposed` guard | All Core→UI event handlers in `MainForm` | Core events fire on thread-pool threads; UI updates must happen on the UI thread |
| `_isRefreshingCoils` boolean gate | `MainForm` — `RefreshCoilTable()` sets it, `CellValueChanged` checks it | Prevents polling refresh from triggering spurious FC05 write-backs |

### Event Logging

All log entries use the format: `[HH:mm:ss.fff] [EVENT_TYPE] Message`

Log event types: `SERVER_START`, `SERVER_STOP`, `CONNECT`, `DISCONNECT`, `POLL_READ`, `USER_WRITE`, `WRITE_ACK`, `WRITE_FAIL`, `SIMULATOR`, `ERROR`

Two output channels:
1. **UI RichTextBox** (`txtLog`) — always active, dark-themed, auto-scroll, trims at 2000 lines
2. **log4net file** — only when `chkEnableFileLogging` is checked; writes to `LOG/log.txt` with 5MB rolling files, 20 backups

The `AppendLog()` method is the single unified entry point for both channels.

### Services Lifecycle

Both `ModbusServerService` and `ModbusClientService` implement `IDisposable`. Cleanup order in `MainForm_FormClosing`:
1. Stop simulator timer
2. Unsubscribe all events
3. `Client.StopPolling()` → `Client.Disconnect()` → `Server.Stop()`
4. `Server.Dispose()` → `Client.Dispose()`

### Config File Loading

`log4net.config` uses explicit path loading:
```csharp
var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log4net.config");
XmlConfigurator.Configure(new FileInfo(configPath));
```
This avoids ambiguity with the no-argument `Configure()` which reads from `App.config`.

## Key Files Reference

| File | Lines | Purpose |
|---|---|---|
| `MainForm.cs` | ~330 | All form logic: event wiring, server/client lifecycle, coil grid, log panel, simulator |
| `MainForm.Designer.cs` | ~440 | Control declarations, layout, styling (modern flat design, dark log panel) |
| `ModbusServerService.cs` | ~160 | Wraps TcpListener + NModbus slave; `Start/Stop/SetCoilValue` |
| `ModbusClientService.cs` | ~200 | Wraps TcpClient + NModbus master; `Connect/Disconnect/StartPolling/WriteSingleCoil` |
| `ModbusLogEventArgs.cs` | ~30 | Timestamped log entry DTO with `ToString()` override |
| `log4net.config` | ~15 | log4net RollingFileAppender → `LOG/log.txt` |
| `Program.cs` | ~15 | Standard WinForms entry point |

## UI Color Scheme

Modern flat design with these key values:

| Element | Color | Hex |
|---|---|---|
| Title bar | Dark blue-gray | `#2C3E50` |
| Start button | Green | `#27AE60` |
| Stop button | Red | `#E74C3C` |
| Status dot (running) | Green | `#2ECC71` |
| Status dot (stopped) | Gray | `#95A5A6` |
| Status dot (error) | Red | `#E74C3C` |
| Log panel background | Dark terminal | `#1E1E1E` |
| Log panel text | Light gray | `#D4D4D4` |
| Form background | Light gray-white | `#F0F2F5` |
| Group boxes | White | `#FFFFFF` |

## Relationship to Parent Project

This project was extracted from `ActiveShuttleTrigger` on 2026-07-23. The parent is a full AMS (ActiveShuttle Management System) fleet control application. The Modbus functionality was isolated, cleaned of all AMS-specific business logic, and re-architected as a standalone general-purpose demo.

### What was kept (patterns from parent)
- NModbus 3.0.81 API usage (CreateSlave, CreateMaster, ReadCoils, WriteSingleCoil)
- Thread safety patterns (lock, AutoReset=false timer, BeginInvoke)
- Refresh guard pattern (`_isRefreshingCoils` / `_isRefreshingModbusClient` in parent)
- log4net RollingFileAppender configuration

### What was removed (AMS-specific)
- Socket.IO client, REST client, all robot fleet management code
- JSON configuration file persistence (PathHandler, FileInformation)
- Gate control state machine
- Job trigger panels, wait-for-trigger logic
- Newtonsoft.Json dependency

### What was added (new for demo)
- Core/UI project separation (parent has everything in one project)
- Modern flat UI styling (parent uses classic WinForms gray)
- Simulator feature (server-side random coil changes)
- Professional README.md for GitHub
