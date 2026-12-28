using UnityEditor;
using UnityEngine;

namespace WealksPlayground.Components.Cameras.Editor.Editors {
    /// <summary>
    /// Custom Inspector for <see cref="Runtime.ShoulderCamera"/> that groups the arm, yaw, pitch, look, focus,
    /// shoulder, follow and collision fields. It disables the yaw limits while yaw wraps freely and the collision
    /// parameters while collision is off, then silently clamps the distances, the shoulder offset magnitude and the
    /// smoothing times to be non-negative and keeps each angular range ascending on apply.
    /// </summary>
    [CustomEditor(typeof(Runtime.ShoulderCamera))]
    public class ShoulderCameraEditor : UnityEditor.Editor {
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
        private const string START_RIGHT_SHOULDER_PROPERTY = "startRightShoulder";
        private const string LATERAL_OFFSET_MAGNITUDE_PROPERTY = "lateralOffsetMagnitude";
        private const string SHOULDER_SWAP_DURATION_PROPERTY = "shoulderSwapDuration";
        private const string FOLLOW_SMOOTH_TIME_PROPERTY = "followSmoothTime";
        private const string USE_COLLISION_PROPERTY = "useCollision";
        private const string BLOCKING_MASK_PROPERTY = "blockingMask";
        private const string COLLISION_RADIUS_PROPERTY = "collisionRadius";
        private const string COLLISION_SAFETY_MARGIN_PROPERTY = "collisionSafetyMargin";
        private const string COLLISION_RETRACTION_TIME_PROPERTY = "collisionRetractionTime";
        private const string COLLISION_RECOVERY_TIME_PROPERTY = "collisionRecoveryTime";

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
        private SerializedProperty startRightShoulderProperty;
        private SerializedProperty lateralOffsetMagnitudeProperty;
        private SerializedProperty shoulderSwapDurationProperty;
        private SerializedProperty followSmoothTimeProperty;
        private SerializedProperty useCollisionProperty;
        private SerializedProperty blockingMaskProperty;
        private SerializedProperty collisionRadiusProperty;
        private SerializedProperty collisionSafetyMarginProperty;
        private SerializedProperty collisionRetractionTimeProperty;
        private SerializedProperty collisionRecoveryTimeProperty;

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
            startRightShoulderProperty = serializedObject.FindProperty(START_RIGHT_SHOULDER_PROPERTY);
            lateralOffsetMagnitudeProperty = serializedObject.FindProperty(LATERAL_OFFSET_MAGNITUDE_PROPERTY);
            shoulderSwapDurationProperty = serializedObject.FindProperty(SHOULDER_SWAP_DURATION_PROPERTY);
            followSmoothTimeProperty = serializedObject.FindProperty(FOLLOW_SMOOTH_TIME_PROPERTY);
            useCollisionProperty = serializedObject.FindProperty(USE_COLLISION_PROPERTY);
            blockingMaskProperty = serializedObject.FindProperty(BLOCKING_MASK_PROPERTY);
            collisionRadiusProperty = serializedObject.FindProperty(COLLISION_RADIUS_PROPERTY);
            collisionSafetyMarginProperty = serializedObject.FindProperty(COLLISION_SAFETY_MARGIN_PROPERTY);
            collisionRetractionTimeProperty = serializedObject.FindProperty(COLLISION_RETRACTION_TIME_PROPERTY);
            collisionRecoveryTimeProperty = serializedObject.FindProperty(COLLISION_RECOVERY_TIME_PROPERTY);
        }

        public override void OnInspectorGUI() {
            serializedObject.Update();

            EditorGUILayout.HelpBox("Look input is pushed in each frame through HandleInput(Vector2); this camera reads no device.", MessageType.Info);

            DrawTarget();
            DrawArmAndOrientation();
            DrawLookAndFocus();
            DrawShoulder();
            DrawFollow();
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

        private void DrawArmAndOrientation() {
            EditorGUILayout.LabelField("Arm", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(armLengthProperty);

            EditorGUILayout.LabelField("Yaw", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(limitYawProperty);
            using (new EditorGUI.DisabledScope(!limitYawProperty.boolValue)) {
                EditorGUILayout.PropertyField(minYawProperty);
                EditorGUILayout.PropertyField(maxYawProperty);
            }

            EditorGUILayout.LabelField("Pitch", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(minPitchProperty);
            EditorGUILayout.PropertyField(maxPitchProperty);
        }

        private void DrawLookAndFocus() {
            EditorGUILayout.LabelField("Look", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(lookSensitivityProperty);
            EditorGUILayout.PropertyField(invertYProperty);

            EditorGUILayout.LabelField("Focus", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(focusOffsetProperty);
        }

        private void DrawShoulder() {
            EditorGUILayout.LabelField("Shoulder", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(startRightShoulderProperty);
            EditorGUILayout.PropertyField(lateralOffsetMagnitudeProperty);
            EditorGUILayout.PropertyField(shoulderSwapDurationProperty);
        }

        private void DrawFollow() {
            EditorGUILayout.LabelField("Follow", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(followSmoothTimeProperty);
        }

        private void DrawCollision() {
            EditorGUILayout.LabelField("Collision", EditorStyles.boldLabel);

            EditorGUILayout.PropertyField(useCollisionProperty);
            using (new EditorGUI.DisabledScope(!useCollisionProperty.boolValue)) {
                EditorGUILayout.PropertyField(blockingMaskProperty);
                EditorGUILayout.PropertyField(collisionRadiusProperty);
                EditorGUILayout.PropertyField(collisionSafetyMarginProperty);
                EditorGUILayout.PropertyField(collisionRetractionTimeProperty);
                EditorGUILayout.PropertyField(collisionRecoveryTimeProperty);
            }
        }

        private bool ClampInvalidValues() {
            var changed = ClampMinimum(armLengthProperty, 0f);
            changed |= ClampMinimum(lookSensitivityProperty, 0f);
            changed |= ClampMinimum(lateralOffsetMagnitudeProperty, 0f);
            changed |= ClampMinimum(shoulderSwapDurationProperty, 0f);
            changed |= ClampMinimum(followSmoothTimeProperty, 0f);
            changed |= ClampMinimum(collisionRadiusProperty, 0f);
            changed |= ClampMinimum(collisionSafetyMarginProperty, 0f);
            changed |= ClampMinimum(collisionRetractionTimeProperty, 0f);
            changed |= ClampMinimum(collisionRecoveryTimeProperty, 0f);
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
