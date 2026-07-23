# ModbusTcpDemo

A lightweight Modbus TCP **Server + Client** simulator built in C# / .NET (WinForms), designed as a debugging and integration-testing companion tool for industrial automation environments — an AI-assisted refactor of a utility originally built for real-world system integration work on AMR/AGV fleet deployments.

![Status](https://img.shields.io/badge/status-demo-blue) ![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4) ![NModbus](https://img.shields.io/badge/NModbus-3.0.81-blue) ![License](https://img.shields.io/badge/license-MIT-green)

---

## Background

During field integration and commissioning of automated systems, engineers routinely need to simulate or inspect Modbus TCP I/O — verifying that a PLC, robot controller, or fleet-management system correctly reads and writes coils/registers before the real hardware is wired up. Commercial tools like *Modbus Poll* cover part of this, but they're a separate application disconnected from the rest of the integration toolchain, and can't be adapted or extended to a project's specific workflow.

This project started as an internal utility I wrote for exactly that purpose — a self-contained Modbus TCP **Server** for standing in for a PLC/controller during integration testing, and a companion **Client** for observing and manually forcing I/O values without needing a third-party tool.

`ModbusTcpDemo` is a clean-room reconstruction of that tool: I used AI-assisted development (Claude Code) to refactor the original implementation into a decoupled, testable, and independently shareable version, and added a real-time **operation log panel** that wasn't part of the original — making the internal Modbus traffic (connect/disconnect, polling, reads, writes, errors) visible and auditable at a glance.

## Why not just use Modbus Poll?

[Modbus Poll](https://www.modbustools.com/modbus_poll.asp) is a solid, widely-used tool, but it comes with two practical limitations this project addresses:

- **It's not free.** Modbus Poll is commercial software with a 30-day trial that disconnects every 10 minutes; continued use requires a paid license.
- **It's master-only.** Simulating a slave/server device requires purchasing a separate product ("Modbus Slave") on top of the master license.

`ModbusTcpDemo` is free and open-source, and bundles **both roles — Server and Client — in a single application**, which better matches the actual integration-testing workflow: standing up a fake PLC/controller (Server) and observing/forcing its I/O (Client) at the same time, without juggling two separate licensed tools.

## What this demonstrates

- Practical understanding of the **Modbus TCP** protocol (coils, function codes, master/slave roles) in an industrial integration context
- Ability to design a **decoupled architecture** — communication logic (`Core` library) separated from UI, so the same service layer could drive a different front-end (WPF, web, CLI) with no changes
- Comfort with **asynchronous / event-driven design** in a WinForms app (background polling, thread-safe UI updates via `BeginInvoke`, avoiding feedback loops between "programmatic refresh" and "user-initiated write")
- Working effectively with AI coding tools (Claude Code) to refactor and modernize an existing codebase — not just generate code from scratch, but restructure something that already worked into something maintainable and demonstrable

## Features

- **Modbus TCP Server**
  - Configurable IP / Port
  - Start / Stop control with live listening status (color-coded LED indicator)
  - Optional **simulator mode**: randomly flips coil values on the server side to demonstrate external device writes being picked up by the client on the next poll cycle

- **Modbus TCP Client** (auto-attaches to the local server)
  - Connects automatically when the server starts; disconnects cleanly when it stops
  - Grid view of coils (address 0–23, with editable name column and checkbox-style value column)
  - Background polling (1-second interval) keeps the grid in sync with the server's actual state — whether changed locally, by the simulator, or by an external Modbus master
  - Connection status indicator (color-coded LED: green = connected, gray = disconnected, red = error)

- **Operation Log Panel**
  - Timestamped, categorized log stream in a dark terminal-style pane
  - Events: `SERVER_START`, `SERVER_STOP`, `CONNECT`, `DISCONNECT`, `POLL_READ`, `USER_WRITE`, `WRITE_ACK`, `WRITE_FAIL`, `SIMULATOR`, `ERROR`
  - Makes the entire request/response cycle visible without attaching a network sniffer
  - Auto-scrolling, auto-trimming (2000-line ring buffer), with a clear/reset button

- **Optional File Logging** (log4net)
  - Checkbox-toggle to write all log events to `LOG/log.txt`
  - Rolling file appender (5 MB per file, 20 backups)

## Architecture

```
ModbusTcpDemo/
├── ModbusTcpDemo.sln
├── src/
│   ├── ModbusTcpDemo.Core/          # Class Library — zero UI dependencies
│   │   ├── Services/
│   │   │   ├── ModbusServerService.cs    # Modbus TCP Slave (NModbus)
│   │   │   └── ModbusClientService.cs    # Modbus TCP Master (NModbus)
│   │   └── Models/
│   │       └── ModbusLogEventArgs.cs     # Timestamped log entry DTO
│   └── ModbusTcpDemo.UI/            # WinForms Application
│       ├── MainForm.cs                  # All form logic & event wiring
│       ├── MainForm.Designer.cs         # Control layout & styling
│       ├── Program.cs                   # Entry point
│       └── log4net.config              # File logging configuration
├── docs/
│   └── screenshots/
├── CLAUDE.md
├── README.md
└── LICENSE
```

The `Core` layer exposes connection/read/write operations and raises events (`LogMessage`, `CoilsUpdated`, `ConnectionStatusChanged`); the `UI` layer subscribes to these events and never touches the Modbus stack directly. This separation is what makes the log panel, the auto-sync grid, and future front-ends possible without rewriting the communication logic.

### Key Design Patterns

| Pattern | Where | Why |
|---|---|---|
| **Event-driven** | Core → UI | Decouples Modbus logic from UI framework |
| **Single-shot Timer** | Client polling | `AutoReset = false` — re-arms after each read to prevent overlapping polls |
| **`lock(_lock)`** | Client read/write | NModbus `IModbusMaster` is not thread-safe |
| **`_isRefreshing` gate** | Coil grid refresh | Prevents polling refresh from triggering spurious write-backs |
| **`BeginInvoke`** | Core → UI callbacks | All Core events fire on thread-pool threads |
| **`IDisposable`** | Both services | Proper cleanup of TCP sockets, timers, and event subscriptions |

## Tech Stack

| Technology | Version | Purpose |
|---|---|---|
| .NET Framework | 4.8 | Runtime |
| NModbus | 3.0.81 | Modbus TCP protocol implementation |
| log4net | 2.0.12 | Optional file logging |
| WinForms | — | Desktop UI framework |
| C# | 6.0+ | Language |

## Getting Started

### Prerequisites

- Windows 7+ (64-bit)
- [.NET Framework 4.8 Runtime](https://dotnet.microsoft.com/download/dotnet-framework/net48)
- [.NET SDK 10.0+](https://dotnet.microsoft.com/download) (for CLI builds) — OR — Visual Studio 2015+ with .NET desktop development workload

### Build & Run

```bash
git clone https://github.com/<your-username>/ModbusTcpDemo.git
cd ModbusTcpDemo

# CLI build
dotnet build ModbusTcpDemo.sln -c Release

# Run
start src/ModbusTcpDemo.UI/bin/Release/ModbusTcpDemo.exe
```

Or open `ModbusTcpDemo.sln` in Visual Studio, right-click `ModbusTcpDemo.UI` → **Set as Startup Project**, and press F5.

### Usage

1. Enter an IP/Port (defaults to `127.0.0.1:502`) and click **▶ Start Server**.
2. The Client panel connects automatically and begins polling coils 0–23.
3. Toggle a checkbox in the grid to write a coil (FC05) — watch the log panel confirm the write and the grid refresh on the next poll.
4. (Optional) Check **"Simulate Random Coil Changes"** to see server-side coil flips reflected automatically in the Client grid.
5. (Optional) Check **"Enable File Logging"** to persist all log events to `LOG/log.txt`.
6. (Optional) Connect an external tool like Modbus Poll to the same address to see both clients stay in sync.
7. Click **■ Stop Server** to cleanly tear down both the server and the client connection.

## Demo

![demo](docs/screenshots/demo.gif)

*(Start server → auto-connect → toggle a coil → simulator flips values → log panel updates in real time)*

## License

MIT — see [LICENSE](LICENSE) for details.
