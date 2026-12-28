using System;
using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;

namespace WealksPlayground.Architecture.Possession.Samples {
    /// <summary>Vehicle that only moves while a controller possesses it.</summary>
    public class VehiclePawn : MonoBehaviour, IPawn {
        // Public properties
        public event Action<string> Notified;

        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private float turnSpeed;
        [SerializeField]
        private Vector2 limits;
        [SerializeField]
        private GameObject marker;

        #region Public methods
        public void OnPossessed(IController controller) {
            marker.SetActive(true);
            Notified?.Invoke($"{name}.OnPossessed");
        }

        public void OnUnpossessed(IController controller) {
            marker.SetActive(false);
            Notified?.Invoke($"{name}.OnUnpossessed");
        }

        public void Drive(Vector2 input) {
            transform.Rotate(0f, input.x * turnSpeed * Time.deltaTime, 0f);
            var position = transform.position + input.y * speed * Time.deltaTime * transform.forward;
            position.x = Mathf.Clamp(position.x, -limits.x, limits.x);
            position.z = Mathf.Clamp(position.z, -limits.y, limits.y);
            transform.position = position;
        }
        #endregion
    }
}
