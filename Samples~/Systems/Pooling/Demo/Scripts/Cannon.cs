using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Framework = WealksPlayground.Systems.Pooling.Runtime;

namespace WealksPlayground.Systems.Pooling.Samples {
    /// <summary>Fires while the space bar is held. It only creates a projectile when the pool has none.</summary>
    public class Cannon : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Projectile projectilePrefab;
        [SerializeField]
        private Transform muzzle;
        [SerializeField]
        private float shotInterval;
        [SerializeField]
        private float turnSpeed;
        [SerializeField]
        private float maxAngle;
        [SerializeField]
        private TMP_Text shotsText;

        // Private variables
        private readonly Framework.Pool pool = new Framework.Pool();
        private Quaternion initialRotation;
        private float angle;
        private float cooldown;
        private int shots;
        private int createdProjectiles;

        #region Unity methods
        private void Start() {
            initialRotation = transform.rotation;
        }

        private void Update() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            angle = Mathf.Clamp(angle + (keyboard.dKey.value - keyboard.aKey.value) * turnSpeed * Time.deltaTime, -maxAngle, maxAngle);
            transform.rotation = Quaternion.Euler(0f, angle, 0f) * initialRotation;

            cooldown -= Time.deltaTime;
            if (keyboard.spaceKey.isPressed && cooldown <= 0f)
                Fire();
        }
        #endregion

        #region Private methods
        private void Fire() {
            if (!pool.TryGet<Projectile>(out var projectile)) {
                projectile = Instantiate(projectilePrefab);
                projectile.Finished += Recycle;
                createdProjectiles++;
            }

            projectile.transform.SetPositionAndRotation(muzzle.position, muzzle.rotation);
            projectile.gameObject.SetActive(true);
            cooldown = shotInterval;
            shots++;
            shotsText.text = $"SHOTS  {shots}     CREATED  {createdProjectiles}";
        }

        private void Recycle(Projectile projectile) {
            projectile.gameObject.SetActive(false);
            pool.TryReturn(projectile);
        }
        #endregion
    }
}
