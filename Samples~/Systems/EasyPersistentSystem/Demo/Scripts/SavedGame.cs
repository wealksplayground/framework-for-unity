using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Systems.EasyPersistentSystem.Samples {
    /// <summary>What the game remembers of the player.</summary>
    public class SavedGame {
        public Vector3 PlayerPosition;
        public List<string> CollectedStars = new List<string>();
    }
}
