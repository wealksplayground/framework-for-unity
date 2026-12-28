using UnityEngine;
using UnityEngine.InputSystem;

namespace WealksPlayground.Architecture.Blackboard.Samples {
    /// <summary>Moves the intruder with WASD inside the room.</summary>
    public class IntruderMovement : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private Vector2 limits;

        #region Unity methods
        private void Update() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var direction = new Vector3(keyboard.dKey.value - keyboard.aKey.value, 0f, keyboard.wKey.value - keyboard.sKey.value);
            var position = transform.position + speed * Time.deltaTime * Vector3.ClampMagnitude(direction, 1f);
            position.x = Mathf.Clamp(position.x, -limits.x, limits.x);
            position.z = Mathf.Clamp(position.z, -limits.y, limits.y);
            transform.position = position;
        }
        #endregion
    }
}
