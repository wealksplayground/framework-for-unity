using System;
using UnityEngine.Scripting;
using WealksPlayground.Components.Logger.Runtime.Enums;

namespace WealksPlayground.Components.Logger.Runtime.POCOs {
    [Serializable]
    [Preserve]
    public class LogMessage {
        /// <summary>The log message content.</summary>
        [Preserve]
        public string Message { get; set; }
        /// <summary>The severity level of the log message.</summary>
        [Preserve]
        public LogLevelType LogLevel { get; set; }
        /// <summary>The date and time when the log message was registered.</summary>
        [Preserve]
        public DateTime RegisteredDate { get; set; }
    }
}
