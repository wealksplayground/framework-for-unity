using UnityEngine;
using WealksPlayground.Architecture.Blackboard.Runtime.POCOs;

namespace WealksPlayground.Architecture.Blackboard.Samples {
    /// <summary>What the security systems share. It is the only thing that they know in common.</summary>
    public static class AlertKeys {
        public static readonly BlackboardKey<Vector3> LastKnownPosition = new BlackboardKey<Vector3>();
    }
}
