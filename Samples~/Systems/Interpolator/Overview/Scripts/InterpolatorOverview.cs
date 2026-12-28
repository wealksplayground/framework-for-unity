using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;
using WealksPlayground.Systems.Interpolator.Runtime.Enums;
using Framework = WealksPlayground.Systems.Interpolator.Runtime;

namespace WealksPlayground.Systems.Interpolator.Samples {
    /// <summary>Plays every interpolation of the module, one on each object of the floor.</summary>
    public class InterpolatorOverview : MonoBehaviour {
        // Editor variables
        [Header("Lerp: float, Vector2, Vector3 and Color. The number is the int")]
        [SerializeField]
        private Transform[] lerpTargets;
        [SerializeField]
        private TMP_Text lerpNumber;
        [Header("LerpAngle, Slerp Vector3, Slerp Quaternion and RotateTowards")]
        [SerializeField]
        private Transform[] rotationTargets;
        [Header("MoveTowards: float, Vector2 and Vector3. The number is the int")]
        [SerializeField]
        private Transform[] moveTargets;
        [SerializeField]
        private TMP_Text moveNumber;
        [Header("SmoothDamp: float, Vector2 and Vector3. The number is the int")]
        [SerializeField]
        private Transform[] smoothTargets;
        [SerializeField]
        private TMP_Text smoothNumber;
        [Header("Settings")]
        [SerializeField]
        private float duration;
        [SerializeField]
        private AnimationCurve[] curves;
        [SerializeField]
        private Color startColor;
        [SerializeField]
        private Color endColor;
        [SerializeField]
        private TMP_Text stateText;

        // Private variables
        private static readonly string[] CurveNames = { "Linear", "Ease", "Overshoot" };
        private readonly Framework.Interpolator interpolator = new Framework.Interpolator();
        private readonly Dictionary<Transform, Vector3> origins = new Dictionary<Transform, Vector3>();
        private readonly HashSet<string> runningKeys = new HashSet<string>();
        private InterpolationTimeType timeType = InterpolationTimeType.DeltaTime;
        private int curveIndex;
        private int completedInterpolations;
        private bool isCurveClamped;

        #region Unity methods
        private void Awake() {
            foreach (var group in new[] { lerpTargets, rotationTargets, moveTargets, smoothTargets })
                foreach (var target in group)
                    origins[target] = target.position;
        }

        private void Update() {
            interpolator.Update(Time.deltaTime);
            stateText.text = $"Curve: {CurveNames[curveIndex]}\nClampCurveResult: {isCurveClamped}\nTime: {timeType}\n" +
                $"Running: {runningKeys.Count}\nCompleted: {completedInterpolations}";
        }

        private void FixedUpdate() {
            interpolator.FixedUpdate(Time.fixedDeltaTime);
        }
        #endregion

        #region Public methods
        public void PlayLerp() {
            var settings = CreateTimeSettings();
            interpolator.TryAddLerp(timeType, 0f, 1f, Configure<float>("Lerp float", value => Move(lerpTargets[0], value * Vector3.up)), settings);
            interpolator.TryAddLerp(timeType, 0, 100, Configure<int>("Lerp int", value => lerpNumber.text = value.ToString()), settings);
            interpolator.TryAddLerp(timeType, Vector2.zero, new Vector2(0.4f, 1f), Configure<Vector2>("Lerp Vector2", value => Move(lerpTargets[1], value)), settings);
            interpolator.TryAddLerp(timeType, Vector3.zero, new Vector3(0.4f, 1f, -0.6f), Configure<Vector3>("Lerp Vector3", value => Move(lerpTargets[2], value)), settings);
            interpolator.TryAddLerp(timeType, startColor, endColor, Configure<Color>("Lerp Color", value => Paint(lerpTargets[3], value)), settings);
        }

        public void PlayRotation() {
            var settings = CreateTimeSettings();
            // LerpAngle takes the short way: from 330 to 30 it turns 60 degrees, not 300.
            interpolator.TryAddLerpAngle(timeType, 330f, 30f, Configure<float>("LerpAngle", value => rotationTargets[0].rotation = Quaternion.Euler(0f, 0f, value)), settings);
            // Slerp keeps the distance to the centre, so the object draws an arc.
            interpolator.TryAddSlerp(timeType, 0.6f * Vector3.left, 0.6f * Vector3.up, Configure<Vector3>("Slerp Vector3", value => Move(rotationTargets[1], value)), settings);
            interpolator.TryAddSlerp(timeType, Quaternion.identity, Quaternion.Euler(0f, 170f, 0f), Configure<Quaternion>("Slerp Quaternion", value => rotationTargets[2].rotation = value), settings);
            interpolator.TryAddRotateTowards(timeType, Quaternion.identity, Quaternion.Euler(0f, 170f, 0f), Configure<Quaternion>("RotateTowards", value => rotationTargets[3].rotation = value), new SpeedInterpolationConfiguration { Speed = 170f / duration });
        }

        public void PlayMoveTowards() {
            var settings = new SpeedInterpolationConfiguration { Speed = 1f / duration };
            interpolator.TryAddMoveTowards(timeType, 0f, 1f, Configure<float>("MoveTowards float", value => Move(moveTargets[0], value * Vector3.up)), settings);
            interpolator.TryAddMoveTowards(timeType, 0, 100, Configure<int>("MoveTowards int", value => moveNumber.text = value.ToString()), new SpeedInterpolationConfiguration { Speed = 100f / duration });
            interpolator.TryAddMoveTowards(timeType, Vector2.zero, new Vector2(0.4f, 1f), Configure<Vector2>("MoveTowards Vector2", value => Move(moveTargets[1], value)), settings);
            interpolator.TryAddMoveTowards(timeType, Vector3.zero, new Vector3(0.4f, 1f, -0.6f), Configure<Vector3>("MoveTowards Vector3", value => Move(moveTargets[2], value)), settings);
        }

        public void PlaySmoothDamp() {
            // Without a threshold it would get closer and closer without finishing.
            var settings = new SmoothDampInterpolationConfiguration { SmoothTime = duration / 4f, Threshold = 0.001f };
            interpolator.TryAddSmoothDamp(timeType, 0f, 1f, Configure<float>("SmoothDamp float", value => Move(smoothTargets[0], value * Vector3.up)), settings);
            interpolator.TryAddSmoothDamp(timeType, 0, 100, Configure<int>("SmoothDamp int", value => smoothNumber.text = value.ToString()), new SmoothDampInterpolationConfiguration { SmoothTime = duration / 4f, Threshold = 0.5f });
            interpolator.TryAddSmoothDamp(timeType, Vector2.zero, new Vector2(0.4f, 1f), Configure<Vector2>("SmoothDamp Vector2", value => Move(smoothTargets[1], value)), settings);
            interpolator.TryAddSmoothDamp(timeType, Vector3.zero, new Vector3(0.4f, 1f, -0.6f), Configure<Vector3>("SmoothDamp Vector3", value => Move(smoothTargets[2], value)), settings);
        }

        public void PlayAll() {
            RemoveAll();
            PlayLerp();
            PlayRotation();
            PlayMoveTowards();
            PlaySmoothDamp();
        }

        public void PauseAll() {
            foreach (var key in runningKeys)
                interpolator.TryPauseInterpolation(key);
        }

        public void ResumeAll() {
            foreach (var key in runningKeys)
                interpolator.TryResumeInterpolation(key);
        }

        public void RemoveAll() {
            foreach (var key in runningKeys)
                interpolator.TryRemoveInterpolation(key);
            runningKeys.Clear();
        }

        public void SetCurve(int index) {
            curveIndex = index;
        }

        public void ToggleClamp() {
            isCurveClamped = !isCurveClamped;
        }

        public void ToggleTimeType() {
            timeType = timeType == InterpolationTimeType.DeltaTime ? InterpolationTimeType.FixedDeltaTime : InterpolationTimeType.DeltaTime;
        }
        #endregion

        #region Private methods
        private TimeInterpolationConfiguration CreateTimeSettings() {
            return new TimeInterpolationConfiguration { Duration = duration, Curve = curves[curveIndex], ClampCurveResult = isCurveClamped };
        }

        // Adding a key that is still running replaces nothing, so the previous interpolation is removed first.
        private InterpolationConfiguration<T> Configure<T>(string key, Action<T> onInterpolation) {
            if (!runningKeys.Add(key))
                interpolator.TryRemoveInterpolation(key);

            return new InterpolationConfiguration<T> {
                Key = key,
                OnInterpolation = onInterpolation,
                OnComplete = () => {
                    completedInterpolations++;
                    runningKeys.Remove(key);
                }
            };
        }

        private void Move(Transform target, Vector3 offset) {
            target.position = origins[target] + offset;
        }

        private static void Paint(Transform target, Color color) {
            target.GetComponentInChildren<Renderer>().material.color = color;
        }
        #endregion
    }
}
