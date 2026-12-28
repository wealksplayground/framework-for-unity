using UnityEngine;
using Framework = WealksPlayground.Architecture.Blackboard.Runtime;

namespace WealksPlayground.Architecture.Blackboard.Samples {
    /// <summary>Flies to the last known position of the intruder, or back to its base when there is none.</summary>
    public class GuardDrone : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private Vector3 formationOffset;

        // Private variables
        private Vector3 basePosition;

        #region Unity methods
        private void Start() {
            basePosition = transform.position;
        }

        private void Update() {
            var hasAlert = Framework.Blackboard.TryGet(AlertKeys.LastKnownPosition, out var intruderPosition);
            var destination = hasAlert ? intruderPosition + formationOffset : basePosition;
            var direction = destination - transform.position;
            direction.y = 0f;

            transform.position = Vector3.MoveTowards(transform.position, destination, speed * Time.deltaTime);
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), 360f * Time.deltaTime);
        }
        #endregion
    }
}
