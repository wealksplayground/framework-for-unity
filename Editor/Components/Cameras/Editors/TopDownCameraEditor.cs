using UnityEditor;
using UnityEngine;

namespace WealksPlayground.Components.Cameras.Editor.Editors {
    /// <summary>
    /// Custom Inspector for <see cref="Runtime.TopDownCamera"/>. This camera takes no orientation input, so it only
    /// exposes its arm, focus and smoothing fields, and silently clamps the arm length and the follow smoothing time
    /// to be non-negative on apply.
    /// </summary>
    [CustomEditor(typeof(Runtime.TopDownCamera))]
    public class TopDownCameraEditor : UnityEditor.Editor {
        private const string TARGET_PROPERTY = "target";
        private const string ARM_LENGTH_PROPERTY = "armLength";
        private const string HORIZONTAL_ANGLE_PROPERTY = "horizontalAngle";
        private const string VERTICAL_ANGLE_PROPERTY = "verticalAngle";
        private const string FOCUS_OFFSET_PROPERTY = "focusOffset";
        private const string FOLLOW_SMOOTH_TIME_PROPERTY = "followSmoothTime";

        // Private variables
        private SerializedProperty targetProperty;
        private SerializedProperty armLengthProperty;
        private SerializedProperty horizontalAngleProperty;
        private SerializedProperty verticalAngleProperty;
        private SerializedProperty focusOffsetProperty;
        private SerializedProperty followSmoothTimeProperty;

        #region Unity methods
        private void OnEnable() {
            targetProperty = serializedObject.FindProperty(TARGET_PROPERTY);
            armLengthProperty = serializedObject.FindProperty(ARM_LENGTH_PROPERTY);
            horizontalAngleProperty = serializedObject.FindProperty(HORIZONTAL_ANGLE_PROPERTY);
            verticalAngleProperty = serializedObject.FindProperty(VERTICAL_ANGLE_PROPERTY);
            focusOffsetProperty = serializedObject.FindProperty(FOCUS_OFFSET_PROPERTY);
            followSmoothTimeProperty = serializedObject.FindProperty(FOLLOW_SMOOTH_TIME_PROPERTY);
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();

            DrawTarget();
            DrawArm();
            DrawFocus();
            DrawSmoothing();

            serializedObject.ApplyModifiedProperties();

            if (ClampInvalidValues())
                serializedObject.ApplyModifiedProperties();
        }
        #endregion

        #region Private methods
        private void DrawTarget() {
            EditorGUILayout.LabelField("Target", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(targetProperty);
        }

        private void DrawArm() {
            EditorGUILayout.LabelField("Arm settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(armLengthProperty);
            EditorGUILayout.PropertyField(horizontalAngleProperty);
            EditorGUILayout.PropertyField(verticalAngleProperty);
        }

        private void DrawFocus() {
            EditorGUILayout.LabelField("Focus settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(focusOffsetProperty);
        }

        private void DrawSmoothing() {
            EditorGUILayout.LabelField("Smoothing settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(followSmoothTimeProperty);
        }

        private bool ClampInvalidValues() {
            var changed = ClampMinimum(armLengthProperty, 0f);
            changed |= ClampMinimum(followSmoothTimeProperty, 0f);
            return changed;
        }
        #endregion

        #region Auxiliar functions
        private static bool ClampMinimum(SerializedProperty property, float minimum) {
            if (property.floatValue >= minimum) return false;

            property.floatValue = minimum;
            return true;
        }
        #endregion
    }
}
