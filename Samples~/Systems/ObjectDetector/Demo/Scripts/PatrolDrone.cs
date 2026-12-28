using UnityEngine;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;

namespace WealksPlayground.Systems.ObjectDetector.Samples {
    /// <summary>Drone that flies in circles and turns on its light while the turret sees it.</summary>
    public class PatrolDrone : MonoBehaviour, IDetectable {
        // Public properties
        public bool CanBeDetected => isActiveAndEnabled;

        // Editor variables
        [SerializeField]
        private Vector3 center;
        [SerializeField]
        private float radius;
        [SerializeField]
        private float angularSpeed;
        [SerializeField]
        private Light alertLight;

        // Private variables
        private float angle;

        #region Unity methods
        private void Start() {
            angle = Vector3.SignedAngle(Vector3.forward, transform.position - center, Vector3.up);
        }

        private void Update() {
            angle += angularSpeed * Time.deltaTime;
            var direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            transform.SetPositionAndRotation(center + radius * direction, Quaternion.LookRotation(Vector3.Cross(Vector3.up, direction) * Mathf.Sign(angularSpeed)));
        }
        #endregion

        #region Public methods
        public void OnDetected() {
            alertLight.enabled = true;
        }

        public void OnLostDetection() {
            alertLight.enabled = false;
        }
        #endregion
    }
}
