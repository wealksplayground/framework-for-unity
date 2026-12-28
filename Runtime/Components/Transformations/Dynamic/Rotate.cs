using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Rotates the transform indefinitely around a configurable axis at a constant angular speed, in the selected <see cref="Space"/>.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Dynamic/Rotate")]
    public sealed class Rotate : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private Vector3 direction;
        [SerializeField]
        private Space space;

        // Private variables
        private Vector3 normalizedDirection;

        #region Unity methods
        private void Awake() {
            normalizedDirection = direction.normalized;
        }

        private void Update() {
            transform.Rotate(normalizedDirection * (speed * Time.deltaTime), space);
        }
        #endregion
    }
}
