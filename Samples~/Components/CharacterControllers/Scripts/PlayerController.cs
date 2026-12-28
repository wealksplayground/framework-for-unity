using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime;

namespace WealksPlayground.Components.CharacterControllers.Samples {
    /// <summary>Player that possesses its character when the scene starts.</summary>
    public class PlayerController : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private CharacterBase character;

        // Private variables
        private readonly PossessionController controller = new PossessionController();

        #region Unity methods
        private void Start() {
            controller.Possess(character);
        }
        #endregion
    }
}
