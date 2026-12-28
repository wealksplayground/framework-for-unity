using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;

namespace WealksPlayground.Architecture.Possession.Samples {
    /// <summary>Character on foot. It disappears while the player is in a vehicle.</summary>
    public class WalkerPawn : MonoBehaviour, IMovablePawn {
        // Public properties
        public Transform Transform => transform;

        // Editor variables
        [SerializeField]
        private float speed;

        #region Public methods
        public void OnPossessed(IController controller) {
            gameObject.SetActive(true);
        }

        public void OnUnpossessed(IController controller) {
            gameObject.SetActive(false);
        }

        public void Move(Vector2 input) {
            transform.position += speed * Time.deltaTime * new Vector3(input.x, 0f, input.y);
        }
        #endregion
    }
}
