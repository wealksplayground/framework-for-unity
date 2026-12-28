using UnityEngine;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Gate that closes while the alarm is raised.</summary>
    public class AlarmGate : AlarmListener {
        // Editor variables
        [SerializeField]
        private Transform curtain;
        [SerializeField]
        private float openScale;
        [SerializeField]
        private float speed;

        #region Unity methods
        private void Update() {
            var scale = curtain.localScale;
            scale.y = Mathf.MoveTowards(scale.y, IsAlarmRaised ? 1f : openScale, speed * Time.deltaTime);
            curtain.localScale = scale;
        }
        #endregion
    }
}
