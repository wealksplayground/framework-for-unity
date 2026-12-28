using UnityEngine;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Turret that sweeps the room while the alarm is raised.</summary>
    public class AlarmTurret : AlarmListener {
        // Editor variables
        [SerializeField]
        private Transform head;
        [SerializeField]
        private Transform yoke;
        [SerializeField]
        private float sweepAngle;
        [SerializeField]
        private float speed;

        #region Unity methods
        private void Update() {
            var angle = IsAlarmRaised ? Mathf.Sin(Time.time * speed) * sweepAngle : 0f;
            head.localRotation = Quaternion.RotateTowards(head.localRotation, Quaternion.Euler(0f, angle, 0f), 180f * Time.deltaTime);
            // The yoke is a separate part of the model, so it has to turn with the head.
            yoke.localRotation = head.localRotation;
        }
        #endregion
    }
}
