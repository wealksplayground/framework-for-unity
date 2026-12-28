using UnityEditor;
using UnityEngine;

namespace WealksPlayground.Components.Cameras.Editor.Editors {
    /// <summary>
    /// Custom Inspector for <see cref="Runtime.ThirdPersonCamera"/> that groups the arm, orbit, focus, follow,
    /// auto-recenter and collision fields. It disables the yaw limits while yaw wraps freely, the recenter timings
    /// while auto-recenter is off, and the collision parameters while collision is off, then silently clamps
    /// distances and smoothing times to be non-negative and keeps each angular range ascending on apply.
    /// </summary>
    [CustomEditor(typeof(Runtime.ThirdPersonCamera))]
    public class ThirdPersonCameraEditor : UnityEditor.Editor {
        private const string TARGET_PROPERTY = "target";
        private const string ARM_LENGTH_PROPERTY = "armLength";
        private const string LIMIT_YAW_PROPERTY = "limitYaw";
        private const string MIN_YAW_PROPERTY = "minYaw";
        private const string MAX_YAW_PROPERTY = "maxYaw";
        private const string MIN_PITCH_PROPERTY = "minPitch";
        private const string MAX_PITCH_PROPERTY = "maxPitch";
        private const string LOOK_SENSITIVITY_PROPERTY = "lookSensitivity";
        private const string INVERT_Y_PROPERTY = "invertY";
        private const string FOCUS_OFFSET_PROPERTY = "focusOffset";
        private const string FOLLOW_SMOOTH_TIME_PROPERTY = "followSmoothTime";
        private const string ENABLE_AUTO_RECENTER_PROPERTY = "enableAutoRecenter";
        private const string RECENTER_DELAY_PROPERTY = "recenterDelay";
        private const string RECENTER_SMOOTH_TIME_PROPERTY = "recenterSmoothTime";
        private const string ENABLE_COLLISION_PROPERTY = "enableCollision";
        private const string BLOCKING_MASK_PROPERTY = "blockingMask";
        private const string SPHERE_RADIUS_PROPERTY = "sphereRadius";
        private const string SAFETY_MARGIN_PROPERTY = "safetyMargin";
        private const string RETRACTION_SMOOTH_TIME_PROPERTY = "retractionSmoothTime";
        private const string RECOVERY_SMOOTH_TIME_PROPERTY = "recoverySmoothTime";

        // Private variables
        private SerializedProperty targetProperty;
        private SerializedProperty armLengthProperty;
        private SerializedProperty limitYawProperty;
        private SerializedProperty minYawProperty;
        private SerializedProperty maxYawProperty;
        private SerializedProperty minPitchProperty;
        private SerializedProperty maxPitchProperty;
        private SerializedProperty lookSensitivityProperty;
        private SerializedProperty invertYProperty;
        private SerializedProperty focusOffsetProperty;
        private SerializedProperty followSmoothTimeProperty;
        private SerializedProperty enableAutoRecenterProperty;
        private SerializedProperty recenterDelayProperty;
        private SerializedProperty recenterSmoothTimeProperty;
        private SerializedProperty enableCollisionProperty;
        private SerializedProperty blockingMaskProperty;
        private SerializedProperty sphereRadiusProperty;
        private SerializedProperty safetyMarginProperty;
        private SerializedProperty retractionSmoothTimeProperty;
        private SerializedProperty recoverySmoothTimeProperty;

        #region Unity methods
        private void OnEnable() {
            targetProperty = serializedObject.FindProperty(TARGET_PROPERTY);
            armLengthProperty = serializedObject.FindProperty(ARM_LENGTH_PROPERTY);
            limitYawProperty = serializedObject.FindProperty(LIMIT_YAW_PROPERTY);
            minYawProperty = serializedObject.FindProperty(MIN_YAW_PROPERTY);
            maxYawProperty = serializedObject.FindProperty(MAX_YAW_PROPERTY);
            minPitchProperty = serializedObject.FindProperty(MIN_PITCH_PROPERTY);
            maxPitchProperty = serializedObject.FindProperty(MAX_PITCH_PROPERTY);
            lookSensitivityProperty = serializedObject.FindProperty(LOOK_SENSITIVITY_PROPERTY);
            invertYProperty = serializedObject.FindProperty(INVERT_Y_PROPERTY);
            focusOffsetProperty = serializedObject.FindProperty(FOCUS_OFFSET_PROPERTY);
            followSmoothTimeProperty = serializedObject.FindProperty(FOLLOW_SMOOTH_TIME_PROPERTY);
            enableAutoRecenterProperty = serializedObject.FindProperty(ENABLE_AUTO_RECENTER_PROPERTY);
            recenterDelayProperty = serializedObject.FindProperty(RECENTER_DELAY_PROPERTY);
            recenterSmoothTimeProperty = serializedObject.FindProperty(RECENTER_SMOOTH_TIME_PROPERTY);
            enableCollisionProperty = serializedObject.FindProperty(ENABLE_COLLISION_PROPERTY);
            blockingMaskProperty = serializedObject.FindProperty(BLOCKING_MASK_PROPERTY);
            sphereRadiusProperty = serializedObject.FindProperty(SPHERE_RADIUS_PROPERTY);
            safetyMarginProperty = serializedObject.FindProperty(SAFETY_MARGIN_PROPERTY);
            retractionSmoothTimeProperty = serializedObject.FindProperty(RETRACTION_SMOOTH_TIME_PROPERTY);
            recoverySmoothTimeProperty = serializedObject.FindProperty(RECOVERY_SMOOTH_TIME_PROPERTY);
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();

            EditorGUILayout.HelpBox("Look input is pushed in each frame through HandleInput(Vector2); this camera reads no device.", MessageType.Info);

            DrawTarget();
            DrawArm();
            DrawOrbit();
            DrawFocusAndFollow();
            DrawAutoRecenter();
            DrawCollision();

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
        }

        private void DrawOrbit() {
            EditorGUILayout.LabelField("Orbit settings", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(limitYawProperty);
            using (new EditorGUI.DisabledScope(!limitYawProperty.boolValue)) {
                EditorGUILayout.PropertyField(minYawProperty);
                EditorGUILayout.PropertyField(maxYawProperty);
            }

            EditorGUILayout.PropertyField(minPitchProperty);
            EditorGUILayout.PropertyField(maxPitchProperty);
            EditorGUILayout.PropertyField(lookSensitivityProperty);
            EditorGUILayout.PropertyField(invertYProperty);
        }

        private void DrawFocusAndFollow() {
            EditorGUILayout.LabelField("Focus settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(focusOffsetProperty);

            EditorGUILayout.LabelField("Follow settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(followSmoothTimeProperty);
        }

        private void DrawAutoRecenter() {
            EditorGUILayout.LabelField("Auto-recenter settings", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(enableAutoRecenterProperty);
            using (new EditorGUI.DisabledScope(!enableAutoRecenterProperty.boolValue)) {
                EditorGUILayout.PropertyField(recenterDelayProperty);
                EditorGUILayout.PropertyField(recenterSmoothTimeProperty);
            }
        }

        private void DrawCollision() {
            EditorGUILayout.LabelField("Collision settings", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(enableCollisionProperty);
            using (new EditorGUI.DisabledScope(!enableCollisionProperty.boolValue)) {
                EditorGUILayout.PropertyField(blockingMaskProperty);
                EditorGUILayout.PropertyField(sphereRadiusProperty);
                EditorGUILayout.PropertyField(safetyMarginProperty);
                EditorGUILayout.PropertyField(retractionSmoothTimeProperty);
                EditorGUILayout.PropertyField(recoverySmoothTimeProperty);
            }
        }

        private bool ClampInvalidValues() {
            var changed = ClampMinimum(armLengthProperty, 0f);
            changed |= ClampMinimum(lookSensitivityProperty, 0f);
            changed |= ClampMinimum(followSmoothTimeProperty, 0f);
            changed |= ClampMinimum(recenterDelayProperty, 0f);
            changed |= ClampMinimum(recenterSmoothTimeProperty, 0f);
            changed |= ClampMinimum(sphereRadiusProperty, 0f);
            changed |= ClampMinimum(safetyMarginProperty, 0f);
            changed |= ClampMinimum(retractionSmoothTimeProperty, 0f);
            changed |= ClampMinimum(recoverySmoothTimeProperty, 0f);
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
