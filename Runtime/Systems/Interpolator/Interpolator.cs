using System;
using System.Collections.Generic;
using UnityEngine;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;
using WealksPlayground.Systems.Interpolator.Runtime.Enums;
using WealksPlayground.Systems.Interpolator.Runtime.Interfaces;
using WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Color;
using WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Float;
using WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Integer;
using WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Quaternion;
using WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector2;
using WealksPlayground.Systems.Interpolator.Runtime.Interpolations.Vector3;

namespace WealksPlayground.Systems.Interpolator.Runtime {
    /// <summary>
    /// Manages a collection of active interpolations, driving them from Unity's Update and FixedUpdate
    /// loops. Interpolations are identified by a unique string key and removed automatically on completion.
    /// </summary>
    public class Interpolator {
        // Private variables
        private readonly Dictionary<string, IInterpolation> interpolations;
        private readonly List<IInterpolation> deltaTimeInterpolations;
        private readonly List<IInterpolation> fixedDeltaTimeInterpolations;
        private readonly List<IInterpolation> processingInterpolations;
        private readonly List<IInterpolation> completedInterpolations;

        /// <summary>Initializes a new instance of the <see cref="Interpolator"/> class.</summary>
        public Interpolator() {
            interpolations = new Dictionary<string, IInterpolation>();
            deltaTimeInterpolations = new List<IInterpolation>();
            fixedDeltaTimeInterpolations = new List<IInterpolation>();
            processingInterpolations = new List<IInterpolation>();
            completedInterpolations = new List<IInterpolation>();
        }

        #region Public calls
        /// <summary>Registers a new Lerp interpolation for float.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddLerp(InterpolationTimeType time, float from, float to, InterpolationConfiguration<float> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new FloatLerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new Lerp interpolation for Vector2.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddLerp(InterpolationTimeType time, Vector2 from, Vector2 to, InterpolationConfiguration<Vector2> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new Vector2LerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new Lerp interpolation for Vector3.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddLerp(InterpolationTimeType time, Vector3 from, Vector3 to, InterpolationConfiguration<Vector3> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new Vector3LerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new Lerp interpolation for Color.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddLerp(InterpolationTimeType time, Color from, Color to, InterpolationConfiguration<Color> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new ColorLerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new Lerp interpolation for int.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddLerp(InterpolationTimeType time, int from, int to, InterpolationConfiguration<int> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new IntLerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new LerpAngle interpolation for float (handles 360° wrap-around).</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddLerpAngle(InterpolationTimeType time, float from, float to, InterpolationConfiguration<float> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new FloatLerpAngleInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new MoveTowards interpolation for float.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddMoveTowards(InterpolationTimeType time, float from, float to, InterpolationConfiguration<float> configuration, SpeedInterpolationConfiguration speedConfig) {
            return TryAddInterpolation(time, new FloatMoveTowardsInterpolation(from, to, speedConfig, configuration));
        }

        /// <summary>Registers a new MoveTowards interpolation for int.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddMoveTowards(InterpolationTimeType time, int from, int to, InterpolationConfiguration<int> configuration, SpeedInterpolationConfiguration speedConfig) {
            return TryAddInterpolation(time, new IntMoveTowardsInterpolation(from, to, speedConfig, configuration));
        }

        /// <summary>Registers a new MoveTowards interpolation for Vector2.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddMoveTowards(InterpolationTimeType time, Vector2 from, Vector2 to, InterpolationConfiguration<Vector2> configuration, SpeedInterpolationConfiguration speedConfig) {
            return TryAddInterpolation(time, new Vector2MoveTowardsInterpolation(from, to, speedConfig, configuration));
        }

        /// <summary>Registers a new MoveTowards interpolation for Vector3.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddMoveTowards(InterpolationTimeType time, Vector3 from, Vector3 to, InterpolationConfiguration<Vector3> configuration, SpeedInterpolationConfiguration speedConfig) {
            return TryAddInterpolation(time, new Vector3MoveTowardsInterpolation(from, to, speedConfig, configuration));
        }

        /// <summary>Registers a new RotateTowards interpolation for Quaternion.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddRotateTowards(InterpolationTimeType time, Quaternion from, Quaternion to, InterpolationConfiguration<Quaternion> configuration, SpeedInterpolationConfiguration speedConfig) {
            return TryAddInterpolation(time, new QuaternionRotateTowardsInterpolation(from, to, speedConfig, configuration));
        }

        /// <summary>Registers a new Slerp interpolation for Vector3.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddSlerp(InterpolationTimeType time, Vector3 from, Vector3 to, InterpolationConfiguration<Vector3> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new Vector3SlerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new Slerp interpolation for Quaternion.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddSlerp(InterpolationTimeType time, Quaternion from, Quaternion to, InterpolationConfiguration<Quaternion> configuration, TimeInterpolationConfiguration timeConfig) {
            return TryAddInterpolation(time, new QuaternionSlerpInterpolation(from, to, timeConfig, configuration));
        }

        /// <summary>Registers a new SmoothDamp interpolation for float.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddSmoothDamp(InterpolationTimeType time, float from, float to, InterpolationConfiguration<float> configuration, SmoothDampInterpolationConfiguration smoothDampConfig) {
            return TryAddInterpolation(time, new FloatSmoothDampInterpolation(from, to, smoothDampConfig, configuration));
        }

        /// <summary>Registers a new SmoothDamp interpolation for int.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddSmoothDamp(InterpolationTimeType time, int from, int to, InterpolationConfiguration<int> configuration, SmoothDampInterpolationConfiguration smoothDampConfig) {
            return TryAddInterpolation(time, new IntSmoothDampInterpolation(from, to, smoothDampConfig, configuration));
        }

        /// <summary>Registers a new SmoothDamp interpolation for Vector2.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddSmoothDamp(InterpolationTimeType time, Vector2 from, Vector2 to, InterpolationConfiguration<Vector2> configuration, SmoothDampInterpolationConfiguration smoothDampConfig) {
            return TryAddInterpolation(time, new Vector2SmoothDampInterpolation(from, to, smoothDampConfig, configuration));
        }

        /// <summary>Registers a new SmoothDamp interpolation for Vector3.</summary>
        /// <param name="time">Update loop that drives this interpolation.</param>
        public bool TryAddSmoothDamp(InterpolationTimeType time, Vector3 from, Vector3 to, InterpolationConfiguration<Vector3> configuration, SmoothDampInterpolationConfiguration smoothDampConfig) {
            return TryAddInterpolation(time, new Vector3SmoothDampInterpolation(from, to, smoothDampConfig, configuration));
        }

        /// <summary>Pauses the interpolation with the given key. Returns false if not found or already paused.</summary>
        /// <param name="key">Unique key of the interpolation to pause.</param>
        public bool TryPauseInterpolation(string key) {
            if (key == null || !interpolations.TryGetValue(key, out IInterpolation interpolation)) {
                Debug.LogError($"Interpolation with key '{key}' does not exist.");
                return false;
            }

            if (interpolation.IsPaused) {
                Debug.LogError($"Interpolation with key '{key}' is already paused.");
                return false;
            }

            interpolation.Pause();
            return true;
        }

        /// <summary>Resumes the interpolation with the given key. Returns false if not found or not paused.</summary>
        /// <param name="key">Unique key of the interpolation to resume.</param>
        public bool TryResumeInterpolation(string key) {
            if (key == null || !interpolations.TryGetValue(key, out IInterpolation interpolation)) {
                Debug.LogError($"Interpolation with key '{key}' does not exist.");
                return false;
            }

            if (!interpolation.IsPaused) {
                Debug.LogError($"Interpolation with key '{key}' is not paused.");
                return false;
            }

            interpolation.Resume();
            return true;
        }

        /// <summary>Removes the interpolation with the given key from all active collections. Returns false if not found.</summary>
        /// <param name="key">Unique key of the interpolation to remove.</param>
        public bool TryRemoveInterpolation(string key) {
            if (key == null || !interpolations.TryGetValue(key, out IInterpolation interpolation)) {
                Debug.LogError($"Interpolation with key '{key}' does not exist.");
                return false;
            }

            RemoveInterpolation(interpolation);
            return true;
        }

        /// <summary>Advances all DeltaTime interpolations by one step; removes completed ones.</summary>
        /// <param name="deltaTime">Frame delta time in seconds.</param>
        public void Update(float deltaTime) {
            ProcessInterpolations(deltaTimeInterpolations, deltaTime);
        }

        /// <summary>Advances all FixedDeltaTime interpolations by one step; removes completed ones.</summary>
        /// <param name="fixedDeltaTime">Fixed physics delta time in seconds.</param>
        public void FixedUpdate(float fixedDeltaTime) {
            ProcessInterpolations(fixedDeltaTimeInterpolations, fixedDeltaTime);
        }
        #endregion

        #region Private methods
        private bool TryAddInterpolation(InterpolationTimeType time, IInterpolation interpolation) {
            if (string.IsNullOrWhiteSpace(interpolation.Key)) {
                Debug.LogError("Interpolation key cannot be null or whitespace.");
                return false;
            }

            if (time == InterpolationTimeType.None) {
                Debug.LogError("Interpolation time type cannot be 'None'.");
                return false;
            }

            if (interpolations.ContainsKey(interpolation.Key)) {
                Debug.LogError($"Interpolation with key '{interpolation.Key}' already exists.");
                return false;
            }

            IncludeInterpolation(time, interpolation);
            return true;
        }

        // Iterates a copy because callbacks may add or remove interpolations. The buffers are cleared on entry
        // rather than on exit, so a callback that throws does not leave stale entries for the next step.
        private void ProcessInterpolations(List<IInterpolation> source, float time) {
            processingInterpolations.Clear();
            processingInterpolations.AddRange(source);
            completedInterpolations.Clear();

            for (var i = processingInterpolations.Count - 1; i >= 0; --i) {
                var interpolation = processingInterpolations[i];
                if (IsActive(interpolation) && ProcessInterpolation(interpolation, time))
                    completedInterpolations.Add(interpolation);
            }

            for (var i = 0; i < completedInterpolations.Count; i++) {
                var interpolation = completedInterpolations[i];
                if (IsActive(interpolation)) {
                    RemoveInterpolation(interpolation);
                    interpolation.Complete();
                }
            }
        }

        private bool ProcessInterpolation(IInterpolation interpolation, float time) {
            interpolation.Interpolate(time);
            return interpolation.IsCompleted;
        }

        private bool IsActive(IInterpolation interpolation) {
            return interpolations.TryGetValue(interpolation.Key, out var active) && ReferenceEquals(active, interpolation);
        }

        private void IncludeInterpolation(InterpolationTimeType time, IInterpolation interpolation) {
            switch (time) {
                case InterpolationTimeType.DeltaTime:
                    deltaTimeInterpolations.Add(interpolation);
                    break;
                case InterpolationTimeType.FixedDeltaTime:
                    fixedDeltaTimeInterpolations.Add(interpolation);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(time), time, null);
            }

            interpolations[interpolation.Key] = interpolation;
        }

        private void RemoveInterpolation(IInterpolation interpolation) {
            interpolations.Remove(interpolation.Key);
            deltaTimeInterpolations.Remove(interpolation);
            fixedDeltaTimeInterpolations.Remove(interpolation);
        }
        #endregion
    }
}
