using UnityEngine;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

namespace WealksPlayground.Components.Logger.Runtime {
    /// <summary>
    /// MonoBehaviour that holds the Inspector configuration and builds the <see cref="Runtime.Logger"/>
    /// instance it exposes. It does not enforce a single instance: that is up to the code that owns the logger.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Services/Logger")]
    public class LoggerComponent : MonoBehaviour {
        /// <summary>The logger built from this component's configuration.</summary>
        public Logger Logger => logger ??= CreateLogger();

        // Editor variables
        [SerializeField]
        private int maxLogMessages;
        [SerializeField]
        private FileHandlingType fileHandlingType;

        // Private variables
        private Logger logger;

        #region Unity methods
        private void Awake() {
            logger ??= CreateLogger();
        }
        #endregion

        #region Private methods
        private Logger CreateLogger() => new Logger(maxLogMessages, fileHandlingType);
        #endregion
    }
}
