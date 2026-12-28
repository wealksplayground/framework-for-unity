using UnityEditor;
using UnityEngine;

namespace WealksPlayground.Components.Cameras.Editor.Editors {
    /// <summary>
    /// Custom Inspector for <see cref="Runtime.FirstPersonCamera"/> that groups the orientation, position, head-bob
    /// and breathing fields, disables the yaw limits while yaw is free, and silently clamps invalid values on apply so
    /// smoothing times stay non-negative and every angular range keeps its minimum below its maximum.
    /// </summary>
    [CustomEditor(typeof(Runtime.FirstPersonCamera))]
    public class FirstPersonCameraEditor : UnityEditor.Editor {
        private const string TARGET_PROPERTY = "target";
        private const string FREE_YAW_PROPERTY = "freeYaw";
        private const string MIN_YAW_PROPERTY = "minYaw";
        private const string MAX_YAW_PROPERTY = "maxYaw";
        private const string MIN_PITCH_PROPERTY = "minPitch";
        private const string MAX_PITCH_PROPERTY = "maxPitch";
        private const string LOOK_SENSITIVITY_PROPERTY = "lookSensitivity";
        private const string ORIENTATION_SMOOTHING_PROPERTY = "orientationSmoothing";
        private const string INVERT_Y_PROPERTY = "invertY";
        private const string POSITION_OFFSET_PROPERTY = "positionOffset";
        private const string HEADBOB_MAX_VERTICAL_INTENSITY_PROPERTY = "headbobMaxVerticalIntensity";
        private const string HEADBOB_MAX_ROLL_PROPERTY = "headbobMaxRoll";
        private const string HEADBOB_MAX_SPEED_PROPERTY = "headbobMaxSpeed";
        private const string HEADBOB_RANDOMNESS_PROPERTY = "headbobRandomness";
        private const string HEADBOB_SMOOTHING_PROPERTY = "headbobSmoothing";
        private const string BREATHING_INTENSITY_PROPERTY = "breathingIntensity";
        private const string BREATHING_SPEED_PROPERTY = "breathingSpeed";

        // Private variables
        private SerializedProperty targetProperty;
        private SerializedProperty freeYawProperty;
        private SerializedProperty minYawProperty;
        private SerializedProperty maxYawProperty;
        private SerializedProperty minPitchProperty;
        private SerializedProperty maxPitchProperty;
        private SerializedProperty lookSensitivityProperty;
        private SerializedProperty orientationSmoothingProperty;
        private SerializedProperty invertYProperty;
        private SerializedProperty positionOffsetProperty;
        private SerializedProperty headbobMaxVerticalIntensityProperty;
        private SerializedProperty headbobMaxRollProperty;
        private SerializedProperty headbobMaxSpeedProperty;
        private SerializedProperty headbobRandomnessProperty;
        private SerializedProperty headbobSmoothingProperty;
        private SerializedProperty breathingIntensityProperty;
        private SerializedProperty breathingSpeedProperty;

        #region Unity methods
        private void OnEnable() {
            targetProperty = serializedObject.FindProperty(TARGET_PROPERTY);
            freeYawProperty = serializedObject.FindProperty(FREE_YAW_PROPERTY);
            minYawProperty = serializedObject.FindProperty(MIN_YAW_PROPERTY);
            maxYawProperty = serializedObject.FindProperty(MAX_YAW_PROPERTY);
            minPitchProperty = serializedObject.FindProperty(MIN_PITCH_PROPERTY);
            maxPitchProperty = serializedObject.FindProperty(MAX_PITCH_PROPERTY);
            lookSensitivityProperty = serializedObject.FindProperty(LOOK_SENSITIVITY_PROPERTY);
            orientationSmoothingProperty = serializedObject.FindProperty(ORIENTATION_SMOOTHING_PROPERTY);
            invertYProperty = serializedObject.FindProperty(INVERT_Y_PROPERTY);
            positionOffsetProperty = serializedObject.FindProperty(POSITION_OFFSET_PROPERTY);
            headbobMaxVerticalIntensityProperty = serializedObject.FindProperty(HEADBOB_MAX_VERTICAL_INTENSITY_PROPERTY);
            headbobMaxRollProperty = serializedObject.FindProperty(HEADBOB_MAX_ROLL_PROPERTY);
            headbobMaxSpeedProperty = serializedObject.FindProperty(HEADBOB_MAX_SPEED_PROPERTY);
            headbobRandomnessProperty = serializedObject.FindProperty(HEADBOB_RANDOMNESS_PROPERTY);
            headbobSmoothingProperty = serializedObject.FindProperty(HEADBOB_SMOOTHING_PROPERTY);
            breathingIntensityProperty = serializedObject.FindProperty(BREATHING_INTENSITY_PROPERTY);
            breathingSpeedProperty = serializedObject.FindProperty(BREATHING_SPEED_PROPERTY);
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();

            EditorGUILayout.HelpBox("Look input is pushed in each frame through HandleInput(Vector2); this camera reads no device.", MessageType.Info);

            DrawTarget();
            DrawOrientation();
            DrawPosition();
            DrawHeadbob();
            DrawBreathing();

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

        private void DrawOrientation() {
            EditorGUILayout.LabelField("Orientation settings", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(freeYawProperty);
            using (new EditorGUI.DisabledScope(freeYawProperty.boolValue)) {
                EditorGUILayout.PropertyField(minYawProperty);
                EditorGUILayout.PropertyField(maxYawProperty);
            }

            EditorGUILayout.PropertyField(minPitchProperty);
            EditorGUILayout.PropertyField(maxPitchProperty);
            EditorGUILayout.PropertyField(lookSensitivityProperty);
            EditorGUILayout.PropertyField(orientationSmoothingProperty);
            EditorGUILayout.PropertyField(invertYProperty);
        }

        private void DrawPosition() {
            EditorGUILayout.LabelField("Position settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(positionOffsetProperty);
        }

        private void DrawHeadbob() {
            EditorGUILayout.LabelField("Headbob settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(headbobMaxVerticalIntensityProperty);
            EditorGUILayout.PropertyField(headbobMaxRollProperty);
            EditorGUILayout.PropertyField(headbobMaxSpeedProperty);
            EditorGUILayout.PropertyField(headbobRandomnessProperty);
            EditorGUILayout.PropertyField(headbobSmoothingProperty);
        }

        private void DrawBreathing() {
            EditorGUILayout.LabelField("Breathing settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(breathingIntensityProperty);
            EditorGUILayout.PropertyField(breathingSpeedProperty);
        }

        private bool ClampInvalidValues() {
            var changed = ClampMinimum(lookSensitivityProperty, 0f);
            changed |= ClampMinimum(orientationSmoothingProperty, 0f);
            changed |= ClampMinimum(headbobMaxVerticalIntensityProperty, 0f);
            changed |= ClampMinimum(headbobMaxRollProperty, 0f);
            changed |= ClampMinimum(headbobMaxSpeedProperty, 0f);
            changed |= ClampMinimum(headbobRandomnessProperty, 0f);
            changed |= ClampMinimum(headbobSmoothingProperty, 0f);
            changed |= ClampMinimum(breathingIntensityProperty, 0f);
            changed |= ClampMinimum(breathingSpeedProperty, 0f);
            changed |= EnsureAscending(minYawProperty, maxYawProperty);
            changed |= EnsureAscending(minPitchProperty, maxPitchProperty);
            return changed;
        }
        #endregion

        #region Auxiliar functions
        private static bool ClampMinimum(SerializedProperty property, float minimum) {
            if (property.floatValue >= minimum) return false;

            property.floatValue = minimum;
            return true;
        }

        private static bool EnsureAscending(SerializedProperty minProperty, SerializedProperty maxProperty) {
            if (minProperty.floatValue <= maxProperty.floatValue) return false;

            var reordered = minProperty.floatValue;
            minProperty.floatValue = maxProperty.floatValue;
            maxProperty.floatValue = reordered;
            return true;
        }
        #endregion
    }
}
