using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces {
    /// <summary>
    /// Strategy that resolves which detectable components are currently visible to a detector. Each
    /// implementation defines a different detection rule (position, orientation, cursor ray, ...).
    /// </summary>
    public interface IDetectionStrategy {
        /// <summary>Evaluates the detection rule and returns the components that currently satisfy it.</summary>
        /// <typeparam name="T">Detectable component type to look for.</typeparam>
        /// <returns>
        /// A read-only list with the detected components for this evaluation. The returned instance may be a
        /// reused internal buffer, so it must be consumed before the next call.
        /// </returns>
        public IReadOnlyList<T> DetectObjects<T>() where T : Component, IDetectable;
    }
}
