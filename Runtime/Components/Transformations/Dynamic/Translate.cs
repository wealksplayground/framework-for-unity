using UnityEngine;

namespace WealksPlayground.Components.Transformations.Runtime {
    /// <summary>Translates the transform indefinitely along a configurable direction at a constant linear speed, in the selected <see cref="Space"/>.</summary>
    [AddComponentMenu("Wealk's Playground/Transformations/Dynamic/Translate")]
    public sealed class Translate : MonoBehaviour {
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
            transform.Translate(normalizedDirection * (speed * Time.deltaTime), space);
        }
        #endregion
    }
}
