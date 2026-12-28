using UnityEngine;
using Framework = WealksPlayground.Architecture.Blackboard.Runtime;

namespace WealksPlayground.Architecture.Blackboard.Samples {
    /// <summary>Writes the position of the intruder while it is in range and forgets it some time after losing it.</summary>
    public class SecurityCamera : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform intruder;
        [SerializeField]
        private Transform zone;
        [SerializeField]
        private Transform head;
        [SerializeField]
        private float range;
        [SerializeField]
        private float memoryDuration;

        // Private variables
        private float lostTime;

        #region Unity methods
        private void Update() {
            if (Vector3.Distance(intruder.position, zone.position) <= range) {
                ReportIntruder();
                return;
            }

            lostTime += Time.deltaTime;
            if (lostTime >= memoryDuration)
                Framework.Blackboard.TryRemove(AlertKeys.LastKnownPosition);
        }

        private void OnDestroy() {
            Framework.Blackboard.TryRemove(AlertKeys.LastKnownPosition);
        }
        #endregion

        #region Private methods
        private void ReportIntruder() {
            lostTime = 0f;
            head.rotation = Quaternion.LookRotation(intruder.position - head.position);
            if (!Framework.Blackboard.TrySet(AlertKeys.LastKnownPosition, intruder.position))
                Framework.Blackboard.TryAdd(AlertKeys.LastKnownPosition, intruder.position);
        }
        #endregion
    }
}
