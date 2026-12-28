using UnityEngine;
using UnityEngine.EventSystems;

namespace WealksPlayground.Systems.Scheduler.Samples {
    /// <summary>Plot that is planted with a click, grows on its own and is harvested with another click.</summary>
    public class FarmPlot : MonoBehaviour, IPointerClickHandler {
        // Editor variables
        [SerializeField]
        private Farm farm;
        [SerializeField]
        private Transform crop;
        [SerializeField]
        private float growthDuration;
        [SerializeField]
        private int growthStages;

        // Private variables
        private Vector3 grownScale;
        private int stage;
        private bool isPlanted;

        #region Unity methods
        private void Awake() {
            grownScale = crop.localScale;
            crop.gameObject.SetActive(false);
        }
        #endregion

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            if (!isPlanted)
                Plant();
            else if (stage == growthStages)
                Harvest();
        }
        #endregion

        #region Private methods
        private void Plant() {
            isPlanted = true;
            stage = 0;
            crop.gameObject.SetActive(true);
            Grow();
        }

        // Each stage schedules the next one, so the plot does not need its own Update.
        private void Grow() {
            stage++;
            crop.localScale = grownScale * stage / growthStages;
            if (stage < growthStages)
                farm.Scheduler.TryAddTask(name, growthDuration / (growthStages - 1), Grow);
        }

        private void Harvest() {
            isPlanted = false;
            crop.gameObject.SetActive(false);
            farm.AddHarvest();
        }
        #endregion
    }
}
