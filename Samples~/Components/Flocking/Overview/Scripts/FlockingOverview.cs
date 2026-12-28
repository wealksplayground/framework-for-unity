using System.Text;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.Flocking.Runtime;

namespace WealksPlayground.Components.Flocking.Samples {
    /// <summary>Shows a hive for each type of agent. All of them follow a leader that goes in circles.</summary>
    public class FlockingOverview : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private FlockingHive[] hives;
        [SerializeField]
        private float leaderRadius;
        [SerializeField]
        private float leaderSpeed;
        [SerializeField]
        private TMP_Text stateText;

        // Private variables
        private Vector3[] centers;
        private float angle;
        private bool areLeadersMoving = true;

        #region Unity methods
        private void Awake() {
            centers = new Vector3[hives.Length];
            for (var i = 0; i < hives.Length; i++)
                centers[i] = hives[i].LeaderTarget.position;
        }

        private void Update() {
            if (areLeadersMoving)
                MoveLeaders();
            ShowState();
        }
        #endregion

        #region Public methods
        public void ToggleLeaders() {
            areLeadersMoving = !areLeadersMoving;
        }

        public void ToggleHive(int index) {
            hives[index].enabled = !hives[index].enabled;
        }
        #endregion

        #region Private methods
        private void MoveLeaders() {
            angle += leaderSpeed * Time.deltaTime;
            for (var i = 0; i < hives.Length; i++)
                hives[i].LeaderTarget.position = centers[i] + leaderRadius * (Quaternion.Euler(0f, angle, 0f) * Vector3.forward);
        }

        private void ShowState() {
            var state = new StringBuilder($"Leaders: {(areLeadersMoving ? "moving" : "stopped")}");
            foreach (var hive in hives)
                state.Append($"\n{hive.name}: {hive.transform.childCount} agents{(hive.enabled ? "" : ", stopped")}");
            stateText.text = state.ToString();
        }
        #endregion
    }
}
