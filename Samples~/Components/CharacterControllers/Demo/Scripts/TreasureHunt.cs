using TMPro;
using UnityEngine;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Shows how far the character is from the treasure.</summary>
    public class TreasureHunt : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Transform character;
        [SerializeField]
        private Transform treasure;
        [SerializeField]
        private float foundDistance;
        [SerializeField]
        private TMP_Text distanceText;

        #region Unity methods
        private void Update() {
            var distance = Vector3.Distance(character.position, treasure.position);
            distanceText.text = distance < foundDistance ? "TREASURE FOUND" : $"TREASURE  {distance:0} M";
        }
        #endregion
    }
}
