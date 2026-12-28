using System;
using System.Collections.Generic;
using WealksPlayground.Components.TextEffects.Runtime.Enums;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;

namespace WealksPlayground.Components.TextEffects.Runtime.Timing {
    // Each character keeps the progress of the appearance and of the exit separately. Interrupting one with the
    // other never jumps, even when they use different presets: the first one freezes and the second one starts
    internal sealed class TextEffectTimeline {
        public event Action Shown;
        public event Action Hidden;

        public TextEffectState State { get; private set; }
        public bool IsTransitioning => State == TextEffectState.Appearing || State == TextEffectState.Disappearing;
        // Already true in the first frame of an instantaneous appearance
        public bool IsComplete => State == TextEffectState.Visible || (State == TextEffectState.Appearing && clock >= endTime);

        // Private variables
        private CharacterTrack[] tracks = Array.Empty<CharacterTrack>();
        private TextEffectParseResult text = TextEffectParseResult.Empty;
        private TransitionTiming appearanceTiming;
        private TransitionTiming disappearanceTiming;
        private float? exitDelay;
        private int characterCount;
        private float trailingPause;
        private bool usesPacing;
        private float clock;
        private float endTime;

        #region Public methods
        // A text that replaces another one without playing keeps the state: a visible one waits for its delay again,
        // and an exit in progress goes on with the new characters
        public void SetText(TextEffectParseResult newText, TransitionTiming appearance, TransitionTiming disappearance, float? delay, bool restarts) {
            text = newText;
            exitDelay = delay;
            characterCount = 0;
            SetTimings(appearance, disappearance);

            if (restarts || State == TextEffectState.Appearing) Restart();
            else if (State == TextEffectState.Visible) Enter(TextEffectState.Visible, 0f);
        }

        public void SetTimings(TransitionTiming appearance, TransitionTiming disappearance) {
            appearanceTiming = appearance;
            disappearanceTiming = disappearance;
            endTime = GetEndTime();
        }

        // Called on every mesh generation, because the layout decides which characters are visible. The clock goes on
        public void SetCharacters(ReadOnlySpan<int> textPositions) {
            AddTracks(textPositions.Length);
            characterCount = textPositions.Length;
            SetPauseOffsets(textPositions);
            SetBeats(textPositions);
            endTime = GetEndTime();
        }

        public void Reset() {
            characterCount = 0;
            Enter(TextEffectState.Hidden, 0f);
        }

        public void Show() {
            if (State == TextEffectState.Hidden) Restart();
            else if (State == TextEffectState.Disappearing) ReturnToVisible();
        }

        public void Hide() {
            if (State == TextEffectState.Appearing || State == TextEffectState.Visible) StartExit(0f);
        }

        public void Skip() {
            if (State == TextEffectState.Appearing) FinishAppearance(0f);
            else if (State == TextEffectState.Disappearing) FinishExit();
        }

        public bool ChangesStateWithin(float deltaTime) {
            var waitsToLeave = State == TextEffectState.Visible && exitDelay.HasValue;
            return (IsTransitioning && clock + deltaTime >= endTime) || (waitsToLeave && clock + deltaTime >= exitDelay.Value);
        }

        // The time left over from a state goes to the next one, so the result does not depend on the frame rate
        public void Advance(float deltaTime) {
            clock += deltaTime;

            if (State == TextEffectState.Appearing && clock >= endTime) FinishAppearance(clock - endTime);
            if (State == TextEffectState.Visible && exitDelay.HasValue && clock >= exitDelay.Value) StartExit(clock - exitDelay.Value);
            if (State == TextEffectState.Disappearing && clock >= endTime) FinishExit();
        }

        public void GetProgress(int index, out float appearance, out float disappearance) {
            ref readonly var track = ref tracks[index];
            appearance = State == TextEffectState.Hidden ? 0f : 1f;
            disappearance = 1f;

            if (State == TextEffectState.Appearing) {
                var elapsed = clock - GetAppearanceStart(index);
                appearance = Rise(track.InitialAppearance, elapsed, appearanceTiming.Duration);
                disappearance = Rise(track.InitialDisappearance, elapsed, appearanceTiming.Duration);
            } else if (State == TextEffectState.Disappearing) {
                appearance = track.InitialAppearance;
                disappearance = Fall(track.InitialDisappearance, clock - index * disappearanceTiming.Stagger, disappearanceTiming.Duration);
            }
        }
        #endregion

        #region Private methods
        private void Restart() {
            for (var i = 0; i < characterCount; i++)
                tracks[i].SetInitialProgress(0f, 1f);

            usesPacing = true;
            Enter(TextEffectState.Appearing, 0f);
        }

        private void Enter(TextEffectState state, float initialClock) {
            State = state;
            clock = initialClock;
            endTime = GetEndTime();
        }

        private void FinishAppearance(float excess) {
            Enter(TextEffectState.Visible, excess);
            Shown?.Invoke();
        }

        private void FinishExit() {
            Enter(TextEffectState.Hidden, 0f);
            Hidden?.Invoke();
        }

        private void StartExit(float excess) {
            FreezeProgress();
            Enter(TextEffectState.Disappearing, excess);
        }

        private void ReturnToVisible() {
            FreezeProgress();
            usesPacing = false;
            Enter(TextEffectState.Appearing, 0f);
        }

        private void FreezeProgress() {
            for (var i = 0; i < characterCount; i++) {
                GetProgress(i, out var appearance, out var disappearance);

                // A character that is already hidden can start again from the beginning without being noticed
                if (appearance <= 0f || disappearance <= 0f) tracks[i].SetInitialProgress(0f, 1f);
                else tracks[i].SetInitialProgress(appearance, disappearance);
            }
        }

        private void AddTracks(int count) {
            if (tracks.Length < count) Array.Resize(ref tracks, Math.Max(count, tracks.Length * 2));

            for (var i = characterCount; i < count; i++) {
                // Characters that a new layout adds in the middle of a transition follow the last one
                if (IsTransitioning && characterCount > 0) tracks[i] = tracks[characterCount - 1];
                else tracks[i].SetInitialProgress(State == TextEffectState.Disappearing ? 1f : 0f, 1f);
            }
        }

        private void SetPauseOffsets(ReadOnlySpan<int> textPositions) {
            var offset = 0f;
            var nextPause = 0;

            for (var i = 0; i < textPositions.Length; i++) {
                for (; nextPause < text.Pauses.Count && text.Pauses[nextPause].Position <= textPositions[i]; nextPause++)
                    offset += text.Pauses[nextPause].Duration;
                tracks[i].PauseOffset = offset;
            }

            trailingPause = 0f;
            for (; nextPause < text.Pauses.Count; nextPause++)
                trailingPause += text.Pauses[nextPause].Duration;
        }

        // A speed divides the wait before each character that follows it
        private void SetBeats(ReadOnlySpan<int> textPositions) {
            var beat = 0f;
            var speed = 1f;
            var nextSpeed = 0;

            for (var i = 0; i < textPositions.Length; i++) {
                for (; nextSpeed < text.Speeds.Count && text.Speeds[nextSpeed].Position <= textPositions[i]; nextSpeed++)
                    speed = text.Speeds[nextSpeed].Multiplier;

                if (i > 0) beat += 1f / speed;
                tracks[i].Beat = beat;
            }
        }

        private float GetAppearanceStart(int index) {
            if (usesPacing) return tracks[index].Beat * appearanceTiming.Stagger + tracks[index].PauseOffset;

            return index * appearanceTiming.Stagger;
        }

        private float GetEndTime() {
            var end = 0f;

            for (var i = 0; i < characterCount && IsTransitioning; i++) {
                ref readonly var track = ref tracks[i];

                if (State == TextEffectState.Appearing) {
                    var remaining = 1f - Math.Min(track.InitialAppearance, track.InitialDisappearance);
                    end = Math.Max(end, GetAppearanceStart(i) + remaining * appearanceTiming.Duration);
                } else if (!track.IsHidden) {
                    end = Math.Max(end, i * disappearanceTiming.Stagger + track.InitialDisappearance * disappearanceTiming.Duration);
                }
            }

            return State == TextEffectState.Appearing && usesPacing ? end + trailingPause : end;
        }
        #endregion

        #region Auxiliar functions
        private static float Rise(float from, float elapsed, float duration) {
            if (elapsed < 0f) return from;
            return duration > 0f ? Math.Min(1f, from + elapsed / duration) : 1f;
        }

        private static float Fall(float from, float elapsed, float duration) {
            if (elapsed < 0f) return from;
            return duration > 0f ? Math.Max(0f, from - elapsed / duration) : 0f;
        }
        #endregion
    }
}
