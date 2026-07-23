using System;

namespace ModbusTcpDemo.Core.Models
{
    /// <summary>
    /// Represents a single log entry from the Modbus Server or Client service.
    /// Provides a standardized timestamped format for the UI log panel.
    /// </summary>
    public class ModbusLogEventArgs : EventArgs
    {
        /// <summary>
        /// When the event occurred.
        /// </summary>
        public DateTime Timestamp { get; set; }

        /// <summary>
        /// Short event type identifier (e.g. SERVER_START, CONNECT, POLL_READ, ERROR).
        /// </summary>
        public string EventType { get; set; }

        /// <summary>
        /// Human-readable description of the event.
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Returns the formatted log line: [HH:mm:ss.fff] [EVENT_TYPE] Message
        /// </summary>
        public override string ToString()
        {
            return $"[{Timestamp:HH:mm:ss.fff}] [{EventType}] {Message}";
        }
    }
}
