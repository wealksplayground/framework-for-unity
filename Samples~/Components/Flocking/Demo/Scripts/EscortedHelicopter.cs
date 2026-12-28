using UnityEngine;
using UnityEngine.InputSystem;

namespace WealksPlayground.Components.Flocking.Samples {
    /// <summary>Helicopter of the player. The hive has it as its leader, so the drones go wherever it goes.</summary>
    public class EscortedHelicopter : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform rotor;
        [SerializeField]
        private float speed;
        [SerializeField]
        private float acceleration;
        [SerializeField]
        private float maxTilt;
        [SerializeField]
        private Vector2 limits;

        // Private variables
        private Vector3 velocity;
        private float heading;

        #region Unity methods
        private void Update() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var input = new Vector3(keyboard.dKey.value - keyboard.aKey.value, 0f, keyboard.wKey.value - keyboard.sKey.value);
            velocity = Vector3.MoveTowards(velocity, speed * Vector3.ClampMagnitude(input, 1f), acceleration * Time.deltaTime);

            var position = transform.position + velocity * Time.deltaTime;
            position.x = Mathf.Clamp(position.x, -limits.x, limits.x);
            position.z = Mathf.Clamp(position.z, -limits.y, limits.y);
            transform.position = position;

            if (input != Vector3.zero)
                heading = Mathf.MoveTowardsAngle(heading, Mathf.Atan2(input.x, input.z) * Mathf.Rad2Deg, 180f * Time.deltaTime);
            transform.rotation = Quaternion.Euler(maxTilt * velocity.magnitude / speed, heading, 0f);
            rotor.Rotate(0f, 900f * Time.deltaTime, 0f, Space.Self);
        }
        #endregion
    }
}
