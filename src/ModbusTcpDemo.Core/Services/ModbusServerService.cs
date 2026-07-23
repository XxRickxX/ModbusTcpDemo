using System;
using System.Net;
using System.Net.Sockets;
using ModbusTcpDemo.Core.Models;
using NModbus;

namespace ModbusTcpDemo.Core.Services
{
    /// <summary>
    /// Modbus TCP Server (Slave) service.
    /// Listens for incoming Modbus TCP connections and maintains a coil data store.
    /// The data store can be manipulated externally via SetCoilValue() to simulate
    /// field device behavior.
    /// </summary>
    public class ModbusServerService : IDisposable
    {
        private TcpListener _tcpListener;
        private IModbusSlaveNetwork _slaveNetwork;
        private volatile bool _isRunning;
        private readonly object _lock = new object();
        private bool _disposed;

        /// <summary>
        /// Modbus slave unit ID. Default is 1.
        /// </summary>
        public byte SlaveUnitId { get; set; } = 1;

        /// <summary>
        /// Whether the server is currently listening.
        /// </summary>
        public bool IsRunning
        {
            get { return _isRunning; }
        }

        /// <summary>
        /// Fired when the server generates a loggable event.
        /// </summary>
        public event Action<ModbusLogEventArgs> ServerUpdate;

        /// <summary>
        /// Fired when the server running state changes.
        /// </summary>
        public event Action<bool> ServerStatusChanged;

        /// <summary>
        /// Reference to the internal data store, populated after Start() succeeds.
        /// Null if the server is not running.
        /// </summary>
        public ISlaveDataStore DataStore { get; private set; }

        /// <summary>
        /// Start the Modbus TCP server on the specified IP and port.
        /// </summary>
        /// <param name="ip">IP address to bind to (e.g. "127.0.0.1").</param>
        /// <param name="port">TCP port to listen on (default Modbus TCP: 502).</param>
        public void Start(string ip, int port)
        {
            if (_isRunning)
            {
                FireServerUpdate("SERVER_START", "Server is already running.");
                return;
            }

            try
            {
                IPAddress ipAddress = IPAddress.Parse(ip);
                _tcpListener = new TcpListener(ipAddress, port);
                _tcpListener.Start();
                _isRunning = true;

                var factory = new ModbusFactory();
                _slaveNetwork = factory.CreateSlaveNetwork(_tcpListener);
                var slave = factory.CreateSlave(SlaveUnitId);
                _slaveNetwork.AddSlave(slave);
                DataStore = slave.DataStore;

                // Fire-and-forget listen; NModbus handles the accept loop internally
                _slaveNetwork.ListenAsync();

                FireServerUpdate("SERVER_START",
                    $"Server listening on {ip}:{port} (Slave ID: {SlaveUnitId})");
                ServerStatusChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                _isRunning = false;
                FireServerUpdate("ERROR", $"Failed to start server: {ex.Message}");
                // Re-throw so the UI can react if needed
                throw;
            }
        }

        /// <summary>
        /// Stop the Modbus TCP server and release the listening socket.
        /// </summary>
        public void Stop()
        {
            if (!_isRunning) return;

            try
            {
                _tcpListener?.Stop();
            }
            catch (Exception ex)
            {
                FireServerUpdate("ERROR", $"Error stopping server: {ex.Message}");
            }
            finally
            {
                _isRunning = false;
                DataStore = null;
                _slaveNetwork = null;
                FireServerUpdate("SERVER_STOP", "Server stopped.");
                ServerStatusChanged?.Invoke(false);
            }
        }

        /// <summary>
        /// Write a single coil value to the internal data store.
        /// This is used to simulate external device writes that the client
        /// will then pick up via polling.
        /// </summary>
        /// <param name="address">Coil address (0-based).</param>
        /// <param name="value">true = ON, false = OFF.</param>
        public void SetCoilValue(ushort address, bool value)
        {
            if (!_isRunning || DataStore == null) return;

            try
            {
                DataStore.CoilDiscretes.WritePoints(address, new[] { value });
            }
            catch (Exception ex)
            {
                FireServerUpdate("ERROR",
                    $"Failed to set coil {address}: {ex.Message}");
            }
        }

        /// <summary>
        /// Read a single coil value from the internal data store.
        /// </summary>
        public bool GetCoilValue(ushort address)
        {
            if (!_isRunning || DataStore == null) return false;
            return DataStore.CoilDiscretes.ReadPoints(address, 1)[0];
        }

        /// <summary>
        /// Read all coil values from the internal data store.
        /// </summary>
        public bool[] GetAllCoilValues(ushort startAddress, ushort quantity)
        {
            if (!_isRunning || DataStore == null) return new bool[quantity];
            return DataStore.CoilDiscretes.ReadPoints(startAddress, quantity);
        }

        private void FireServerUpdate(string eventType, string message)
        {
            ServerUpdate?.Invoke(new ModbusLogEventArgs
            {
                Timestamp = DateTime.Now,
                EventType = eventType,
                Message = message
            });
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            Stop();
            _tcpListener = null;
        }
    }
}
