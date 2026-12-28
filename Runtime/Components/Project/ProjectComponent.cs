using UnityEngine;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

namespace WealksPlayground.Components.Project.Runtime {
    /// <summary>
    /// MonoBehaviour that holds the Inspector configuration and builds the <see cref="Runtime.Project"/>
    /// instance it exposes. It keeps no singleton and does not reject duplicates: register the project as a
    /// service to share a single one.
    /// </summary>
    [AddComponentMenu("Wealk's Playground/Services/Project")]
    public sealed class ProjectComponent : MonoBehaviour {
        /// <summary>The project built from this component's configuration.</summary>
        public Project Project => project ??= CreateProject();

        // Editor variables
        [SerializeField]
        private FileHandlingType fileHandlingType;

        // Private variables
        private Project project;

        #region Unity methods
        private void Awake() {
            project ??= CreateProject();
        }
        #endregion

        #region Private methods
        private Project CreateProject() => new Project(fileHandlingType);
        #endregion
    }
}
