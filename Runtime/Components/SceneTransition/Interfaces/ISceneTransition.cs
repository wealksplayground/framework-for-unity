using System;

namespace WealksPlayground.Components.SceneTransition.Runtime {
    /// <summary>
    /// Contract for a visual overlay that covers the screen while a scene loads. Implementations
    /// animate the overlay in and out, invoking the supplied callback once each animation ends so
    /// <see cref="SceneTransition"/> can sequence the load between them.
    /// </summary>
    public interface ISceneTransition {
        /// <summary>Animates the overlay into view; invoke <paramref name="onShowTransitionEnded"/> once the screen is fully covered.</summary>
        /// <param name="onShowTransitionEnded">Callback signalling that the overlay now hides the screen.</param>
        public void ShowTransition(Action onShowTransitionEnded);

        /// <summary>Animates the overlay out of view; invoke <paramref name="onHideTransitionEnded"/> once the screen is fully revealed.</summary>
        /// <param name="onHideTransitionEnded">Callback signalling that the overlay no longer hides the screen.</param>
        public void HideTransition(Action onHideTransitionEnded);
    }
}
