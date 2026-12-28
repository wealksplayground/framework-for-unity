using UnityEditor;
using UnityEngine;

namespace WealksPlayground.Components.Transformations.Editor.Editors {
    /// <summary>
    /// Custom Inspector for <see cref="Runtime.Path"/> that edits the waypoint list, adds new waypoints, and lets
    /// the user drag them directly in the Scene view through position handles.
    /// </summary>
    [CustomEditor(typeof(Runtime.Path))]
    public class PathEditor : UnityEditor.Editor {
        private const string POINTS_PROPERTY = "points";
        private const string SMOOTH_PATH_PROPERTY = "smoothPath";
        private const string SMOOTH_AMOUNT_PROPERTY = "smoothAmount";
        private const string CLOSED_PATH_PROPERTY = "closedPath";
        private const float HANDLE_LABEL_OFFSET = 0.2f;

        // Private variables
        private SerializedProperty pointsProperty;
        private SerializedProperty smoothPathProperty;
        private SerializedProperty smoothAmountProperty;
        private SerializedProperty closedPathProperty;

        #region Unity methods
        private void OnEnable() {
            pointsProperty = serializedObject.FindProperty(POINTS_PROPERTY);
            smoothPathProperty = serializedObject.FindProperty(SMOOTH_PATH_PROPERTY);
            smoothAmountProperty = serializedObject.FindProperty(SMOOTH_AMOUNT_PROPERTY);
            closedPathProperty = serializedObject.FindProperty(CLOSED_PATH_PROPERTY);
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();

            EditorGUILayout.PropertyField(pointsProperty, new GUIContent("Waypoints"), true);

            EditorGUILayout.PropertyField(smoothPathProperty);
            using (new EditorGUI.DisabledScope(!smoothPathProperty.boolValue))
                EditorGUILayout.PropertyField(smoothAmountProperty);

            EditorGUILayout.PropertyField(closedPathProperty);

            if (GUILayout.Button("Add Waypoint"))
                AddWaypoint();

            EditorGUILayout.HelpBox("Drag the waypoints directly in the Scene view to reshape the path.", MessageType.Info);

            serializedObject.ApplyModifiedProperties();
        }

        private void OnSceneGUI() {
            serializedObject.Update();

            DrawSceneHandles();

            serializedObject.ApplyModifiedProperties();
        }
        #endregion

        #region Private methods
        private void AddWaypoint() {
            var index = pointsProperty.arraySize;
            pointsProperty.arraySize++;

            pointsProperty.GetArrayElementAtIndex(index).vector3Value = GetNextWaypointPosition(index);
        }

        private void DrawSceneHandles() {
            for (var i = 0; i < pointsProperty.arraySize; i++) {
                var waypointProperty = pointsProperty.GetArrayElementAtIndex(i);
                var current = waypointProperty.vector3Value;

                Handles.Label(current + Vector3.up * HANDLE_LABEL_OFFSET, i.ToString());

                EditorGUI.BeginChangeCheck();
                var moved = Handles.PositionHandle(current, Quaternion.identity);
                if (EditorGUI.EndChangeCheck())
                    waypointProperty.vector3Value = moved;
            }

            DrawScenePolyline();
        }

        private void DrawScenePolyline() {
            Handles.color = Color.gray;
            for (var i = 0; i < pointsProperty.arraySize - 1; i++) {
                var from = GetWaypointPosition(i);
                var to = GetWaypointPosition(i + 1);
                Handles.DrawLine(from, to);
            }

            if (closedPathProperty.boolValue && pointsProperty.arraySize >= 2) {
                var first = GetWaypointPosition(0);
                var last = GetWaypointPosition(pointsProperty.arraySize - 1);
                Handles.DrawLine(last, first);
            }
        }
        #endregion

        #region Auxiliar functions
        private Vector3 GetNextWaypointPosition(int index) {
            if (index == 0)
                return ((Runtime.Path)target).transform.position;

            return GetWaypointPosition(index - 1) + Vector3.forward;
        }

        private Vector3 GetWaypointPosition(int index) {
            return pointsProperty.GetArrayElementAtIndex(index).vector3Value;
        }
        #endregion
    }
}
