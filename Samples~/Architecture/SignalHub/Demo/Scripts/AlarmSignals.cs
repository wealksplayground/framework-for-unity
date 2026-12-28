using WealksPlayground.Architecture.SignalHub.Runtime.Entities;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Signals of the alarm. The lever and the devices only share this class.</summary>
    public static class AlarmSignals {
        public static readonly Signal Raised = new Signal(typeof(AlarmLever), "Raised", false);
        public static readonly Signal Cleared = new Signal(typeof(AlarmLever), "Cleared", false);
    }
}
