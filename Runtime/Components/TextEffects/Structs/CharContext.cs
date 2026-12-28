using UnityEngine;

namespace WealksPlayground.Components.TextEffects.Runtime.Structs {
    /// <summary>Data that an effect can read about the character it is changing.</summary>
    public readonly struct CharContext {
        /// <summary>Position among the visible characters, without counting spaces or line breaks.</summary>
        public readonly int Index;
        /// <summary>Seconds since the text started.</summary>
        public readonly float Time;
        /// <summary>Progress of the transition: from 0 to 1 when the character appears and from 1 to 0 when it leaves.</summary>
        public readonly float Progress;
        /// <summary>Size of one em, in local units of the text. Distances are multiplied by it.</summary>
        public readonly float FontSize;
        /// <summary>Centre of the character measured from the centre of the whole text, in local units of the text.</summary>
        public readonly Vector3 Position;

        /// <summary>Initializes a new instance of the <see cref="CharContext"/> struct.</summary>
        /// <param name="index">Position among the visible characters.</param>
        /// <param name="time">Seconds since the text started.</param>
        /// <param name="progress">Progress of the transition, between 0 and 1.</param>
        /// <param name="fontSize">Size of one em, in local units of the text.</param>
        /// <param name="position">Centre of the character measured from the centre of the text.</param>
        public CharContext(int index, float time, float progress, float fontSize, Vector3 position = default) {
            Index = index;
            Time = time;
            Progress = progress;
            FontSize = fontSize;
            Position = position;
        }
    }
}
