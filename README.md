# Modbus TCP Server/Client Simulator

[![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4?logo=.net)](https://dotnet.microsoft.com/)
[![NModbus](https://img.shields.io/badge/NModbus-3.0.81-blue)](https://github.com/NModbus/NModbus)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey)]()

A standalone **Modbus TCP Server & Client simulator** built with C# and WinForms.  
Designed as a lightweight alternative to commercial Modbus debugging tools (e.g., Modbus Poll) for industrial automation development and testing.

---

## ✨ Features

- **Modbus TCP Server** — Start/stop a Modbus slave on any IP:Port with configurable slave ID
- **Embedded Modbus TCP Client** — Auto-connects to the local server; polls coils every second
- **Interactive Coil Monitor** — 24-coil DataGridView with real-time value display and manual toggle (Write Single Coil, FC05)
- **Operation Log Panel** — Timestamped event log with terminal-style dark theme
- **External Write Simulation** — Optional random coil flips on the server side to demonstrate external device writes
- **Clean Architecture** — Core library (UI-free) + WinForms UI, ready for future WPF/Web frontends
- **Thread-Safe** — All Modbus operations are guarded against concurrent access; UI updates are marshalled properly

---

## 🖼️ Screenshots

> *Screenshots will be added here. For now, build and run to see the UI.*

![Screenshot placeholder](docs/screenshots/placeholder.png)

---

## 🏗️ Architecture

```
┌──────────────────────────────────────────┐
│          ModbusTcpDemo.UI (WinForms)      │
│  ┌──────────┐ ┌──────────┐ ┌───────────┐ │
│  │ Server   │ │ Client   │ │ Log Panel │ │
│  │ Panel    │ │ Panel    │ │           │ │
│  └────┬─────┘ └────┬─────┘ └───────────┘ │
│       │             │                     │
├───────┼─────────────┼─────────────────────┤
│       ▼             ▼                     │
│  ┌────────────────────────────────────┐   │
│  │   ModbusTcpDemo.Core (Class Lib)   │   │
│  │  ┌──────────────┐ ┌──────────────┐ │   │
│  │  │ ServerService│ │ClientService │ │   │
│  │  │ (NModbus     │ │(NModbus      │ │   │
│  │  │  Slave)      │ │ Master)      │ │   │
│  │  └──────────────┘ └──────────────┘ │   │
│  └────────────────────────────────────┘   │
└──────────────────────────────────────────┘

Communication: C# Events
Thread safety: lock() + BeginInvoke
```

### Key Design Patterns

| Pattern | Where | Why |
|---|---|---|
| **Event-driven** | Core → UI communication | Decouples Modbus logic from UI framework |
| **Single-shot Timer** | Client polling | Prevents overlapping reads under slow network |
| **`lock(_lock)`** | Client read/write | NModbus master is not thread-safe |
| **`_isRefreshing` guard** | DGV cell refresh | Prevents poll-refresh from triggering spurious writes |
| **`BeginInvoke`** | Cross-thread UI updates | All Core events fire on thread-pool threads |
| **`IDisposable`** | Both services | Proper cleanup of TCP sockets and timers |

---

## 🚀 Quick Start

### Prerequisites

- Windows 7+ (64-bit)
- [.NET Framework 4.8 Runtime](https://dotnet.microsoft.com/download/dotnet-framework/net48)
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download) (for building)
- OR Visual Studio 2019+ with .NET desktop development workload

### Build & Run

```bash
# Clone the repository
git clone https://github.com/YOUR_USERNAME/ModbusTcpDemo.git
cd ModbusTcpDemo

# Build
dotnet build ModbusTcpDemo.sln -c Release

# Run
start src/ModbusTcpDemo.UI/bin/Release/net48/ModbusTcpDemo.exe
```

### Usage

1. Enter the server IP (default: `127.0.0.1`) and Port (default: `502`)
2. Click **▶ Start Server** — the server starts listening and the client auto-connects
3. The **Coil Monitor** table displays 24 coils (addresses 0–23)
4. **Check/uncheck** the Value column to write coil values (FC05)
5. Watch the **Operation Log** for real-time event tracking
6. Enable **"Simulate Random Coil Changes"** to see server-side writes reflected automatically
7. Click **■ Stop Server** to shut down

---

## 📁 Project Structure

```
ModbusTcpDemo/
├── ModbusTcpDemo.sln
├── .gitignore
├── LICENSE
├── README.md
├── docs/
│   └── screenshots/
└── src/
    ├── ModbusTcpDemo.Core/           # Class Library (.NET 4.8)
    │   ├── ModbusTcpDemo.Core.csproj
    │   ├── Services/
    │   │   ├── ModbusServerService.cs    # Modbus TCP Slave wrapper
    │   │   └── ModbusClientService.cs    # Modbus TCP Master wrapper
    │   └── Models/
    │       └── ModbusLogEventArgs.cs     # Log entry model
    │
    └── ModbusTcpDemo.UI/            # WinForms Application (.NET 4.8)
        ├── ModbusTcpDemo.UI.csproj
        ├── Program.cs                   # Entry point
        ├── MainForm.cs                  # Form logic
        └── MainForm.Designer.cs         # Form layout
```

---

## 📋 Log Event Types

| Event | Description |
|---|---|
| `SERVER_START` | Server began listening on IP:Port |
| `SERVER_STOP` | Server stopped |
| `CONNECT` | Client connected to server |
| `DISCONNECT` | Client disconnected |
| `POLL_READ` | Periodic coil read result (shows summary) |
| `USER_WRITE` | User toggled a coil in the UI |
| `WRITE_ACK` | Write confirmed by server |
| `WRITE_FAIL` | Write operation failed |
| `SIMULATOR` | Random coil change from simulator |
| `ERROR` | Any error event |

Format: `[HH:mm:ss.fff] [EVENT_TYPE] Message`

---

## 🔧 Tech Stack

| Technology | Version | Purpose |
|---|---|---|
| .NET Framework | 4.8 | Runtime |
| .NET SDK | 10.0 | Build tooling |
| NModbus | 3.0.81 | Modbus TCP protocol implementation |
| WinForms | — | Desktop UI framework |
| C# | 7.3 | Language |

---

## 🎯 What This Demonstrates

This project showcases practical skills relevant to **industrial automation / solutions engineering** roles:

| Skill | Evidence |
|---|---|
| **Industrial Protocol Knowledge** | Modbus TCP (coils, function codes, master/slave architecture) |
| **C# Desktop Development** | WinForms with modern flat-UI styling, DataGridView, event-driven design |
| **TCP/IP Networking** | Raw TcpClient/TcpListener, port binding, connection lifecycle management |
| **Multi-threading** | Thread-safe UI updates (BeginInvoke), lock-based concurrent access, Timer patterns |
| **Software Architecture** | Separation of Concerns (Core/UI), event-driven communication, IDisposable cleanup |
| **Code Quality** | XML documentation, consistent naming, no warnings |
| **Technical Writing** | This README, inline code comments, architecture diagrams |

---

## 📄 License

MIT — see [LICENSE](LICENSE) for details.

---

## 🤝 Contributing

This is a portfolio demo project. Suggestions and forks are welcome!  
For major changes, please open an issue first to discuss what you would like to change.
