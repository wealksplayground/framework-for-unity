using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Systems.Scheduler.Runtime;

namespace WealksPlayground.Systems.Scheduler.Samples {
    /// <summary>Owns the scheduler that makes all the plots grow and counts the harvest.</summary>
    public class Farm : MonoBehaviour {
        // Public properties
        public Framework.Scheduler Scheduler { get; } = new Framework.Scheduler();

        // Editor variables
        [SerializeField]
        private TMP_Text harvestText;

        // Private variables
        private int harvestedCrops;

        #region Unity methods
        private void Update() {
            Scheduler.Update(Time.deltaTime);
        }
        #endregion

        #region Public methods
        public void AddHarvest() {
            harvestedCrops++;
            harvestText.text = $"HARVEST  {harvestedCrops}";
        }
        #endregion
    }
}
