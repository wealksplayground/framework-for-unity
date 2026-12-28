using UnityEngine;

namespace WealksPlayground.Systems.Scheduler.Samples {
    /// <summary>Bell that swings when its task finishes.</summary>
    public class TaskBell : MonoBehaviour {
        // Public properties
        public string Key => key;
        public float Duration => duration;
        public int Rings { get; private set; }

        // Editor variables
        [SerializeField]
        private string key;
        [SerializeField]
        private float duration;
        [SerializeField]
        private Transform bell;
        [SerializeField]
        private float swingAngle;

        // Private variables
        private float swing;

        #region Unity methods
        private void Update() {
            swing = Mathf.MoveTowards(swing, 0f, Time.deltaTime);
            bell.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(swing * 20f) * swingAngle * swing);
        }
        #endregion

        #region Public methods
        public void Ring() {
            Rings++;
            swing = 1f;
        }
        #endregion
    }
}
