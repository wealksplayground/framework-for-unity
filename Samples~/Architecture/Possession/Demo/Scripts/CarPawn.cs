using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;

namespace WealksPlayground.Architecture.Possession.Samples {
    /// <summary>Car that brakes on its own when the player gets out.</summary>
    public class CarPawn : MonoBehaviour, IMovablePawn {
        // Public properties
        public Transform Transform => transform;
        public Vector3 ExitPosition => exitPoint.position;

        // Editor variables
        [SerializeField]
        private float maxSpeed;
        [SerializeField]
        private float acceleration;
        [SerializeField]
        private float turnSpeed;
        [SerializeField]
        private Transform exitPoint;
        [SerializeField]
        private Transform[] wheels;
        [SerializeField]
        private float wheelRadius;

        // Private variables
        private Vector2 input;
        private float currentSpeed;

        #region Unity methods
        private void Update() {
            currentSpeed = Mathf.MoveTowards(currentSpeed, input.y * maxSpeed, acceleration * Time.deltaTime);
            var distance = currentSpeed * Time.deltaTime;
            transform.Rotate(0f, input.x * turnSpeed * currentSpeed / maxSpeed * Time.deltaTime, 0f);
            transform.position += distance * transform.forward;

            foreach (var wheel in wheels)
                wheel.Rotate(distance / wheelRadius * Mathf.Rad2Deg, 0f, 0f);
        }
        #endregion

        #region Public methods
        public void OnPossessed(IController controller) { }

        public void OnUnpossessed(IController controller) {
            input = Vector2.zero;
        }

        public void Move(Vector2 input) {
            this.input = input;
        }
        #endregion
    }
}
