using UnityEngine;
using WealksPlayground.Architecture.Possession.Runtime.Interfaces;

namespace WealksPlayground.Architecture.Possession.Samples {
    /// <summary>What the player needs from anything that it can control.</summary>
    public interface IMovablePawn : IPawn {
        Transform Transform { get; }
        void Move(Vector2 input);
    }
}
