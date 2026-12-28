using UnityEngine;

namespace WealksPlayground.Components.TextEffects.Runtime.Structs {
    /// <summary>
    /// How a character is drawn in this frame. Every effect receives the state left by the previous one, so it
    /// must add to the values instead of replacing them.
    /// </summary>
    public struct CharState {
        /// <summary>Displacement from the original position, in local units of the text.</summary>
        public Vector3 Offset;
        /// <summary>Counterclockwise rotation around the centre of the character, in degrees.</summary>
        public float Rotation;
        /// <summary>Scale from the centre of the character. Starts at 1.</summary>
        public float Scale;
        /// <summary>Colour of the character. Starts as the one that TextMeshPro gave it.</summary>
        public Color32 Color;
    }
}
