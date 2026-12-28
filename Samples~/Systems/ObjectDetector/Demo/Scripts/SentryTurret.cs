using TMPro;
using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Strategies;
using Framework = WealksPlayground.Systems.ObjectDetector.Runtime;

namespace WealksPlayground.Systems.ObjectDetector.Samples {
    /// <summary>Turret that sweeps the area until something enters its field of view, and then follows the nearest target.</summary>
    public class SentryTurret : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform head;
        [SerializeField]
        private Transform yoke;
        [SerializeField]
        private LayerMask detectMask;
        [SerializeField]
        private float radius;
        [SerializeField]
        private float fieldOfView;
        [SerializeField]
        private float maxHeightDifference;
        [SerializeField]
        private float sweepSpeed;
        [SerializeField]
        private float followSpeed;
        [SerializeField]
        private TMP_Text targetsText;

        // Private variables
        private Framework.ObjectDetector<PatrolDrone> detector;

        #region Unity methods
        private void Awake() {
            detector = new Framework.ObjectDetector<PatrolDrone>(new ObjectOrientationStrategy(head, detectMask, radius, fieldOfView, radius, maxHeightDifference));
        }

        private void Update() {
            detector.UpdateDetection();
            var target = FindNearestTarget();
            if (target == null)
                head.Rotate(0f, sweepSpeed * Time.deltaTime, 0f);
            else
                Follow(target);

            // The yoke is a separate part of the model, so it has to turn with the head.
            yoke.rotation = head.rotation;
            targetsText.text = detector.DetectedObjects.Count == 0 ? "SEARCHING" : $"TARGETS  {detector.DetectedObjects.Count}";
        }
        #endregion

        #region Private methods
        private PatrolDrone FindNearestTarget() {
            PatrolDrone nearest = null;
            var nearestDistance = float.MaxValue;
            foreach (var drone in detector.DetectedObjects) {
                var distance = (drone.transform.position - head.position).sqrMagnitude;
                if (distance >= nearestDistance)
                    continue;

                nearest = drone;
                nearestDistance = distance;
            }

            return nearest;
        }

        private void Follow(PatrolDrone target) {
            var direction = target.transform.position - head.position;
            direction.y = 0f;
            head.rotation = Quaternion.RotateTowards(head.rotation, Quaternion.LookRotation(direction), followSpeed * Time.deltaTime);
        }
        #endregion
    }
}
