using System;
using UnityEngine;

namespace WealksPlayground.Systems.Pooling.Samples {
    /// <summary>Flies straight and notifies when it can be reused.</summary>
    public class Projectile : MonoBehaviour {
        // Public properties
        public event Action<Projectile> Finished;

        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private float lifetime;

        // Private variables
        private float elapsedTime;

        #region Unity methods
        // The state of the previous shot must not reach the next one.
        private void OnEnable() {
            elapsedTime = 0f;
        }

        private void Update() {
            transform.position += speed * Time.deltaTime * transform.forward;
            elapsedTime += Time.deltaTime;
            if (elapsedTime >= lifetime)
                Finished?.Invoke(this);
        }
        #endregion
    }
}
