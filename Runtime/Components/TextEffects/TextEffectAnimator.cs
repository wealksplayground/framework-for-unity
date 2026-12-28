using System;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Definitions;
using WealksPlayground.Components.TextEffects.Runtime.Effects;
using WealksPlayground.Components.TextEffects.Runtime.Enums;
using WealksPlayground.Components.TextEffects.Runtime.Parsing;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;
using WealksPlayground.Components.TextEffects.Runtime.Rendering;
using WealksPlayground.Components.TextEffects.Runtime.Structs;
using WealksPlayground.Components.TextEffects.Runtime.Timing;
using Debug = UnityEngine.Debug;

namespace WealksPlayground.Components.TextEffects.Runtime {
    /// <summary>
    /// Animates character by character the TextMeshPro text of the same object, UI or 3D, following the effect
    /// tags written in it. Outside Play mode the text is shown clean, static and complete.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(TMP_Text))]
    [AddComponentMenu("Wealk's Playground/Components/TextEffectAnimator")]
    public sealed class TextEffectAnimator : MonoBehaviour {
        private const int NO_VERSION = -1;
        // The preprocessor starts counting at 1
        private const int UNPROCESSED_VERSION = 0;
        // TextMeshPro shrinks the 3D texts that are not orthographic by this factor
        private const float PERSPECTIVE_UNITS_PER_POINT = 0.1f;
        private static readonly TextEffectTagSet EMPTY_TAG_SET = new TextEffectTagSet();

        /// <summary>Raised once when an appearance is completed.</summary>
        public event Action Shown {
            add => timeline.Shown += value;
            remove => timeline.Shown -= value;
        }
        /// <summary>Raised once when an exit is completed.</summary>
        public event Action Hidden {
            add => timeline.Hidden += value;
            remove => timeline.Hidden -= value;
        }

        /// <summary>Effects and transitions that the text can use. Assigning a different one starts the text again.</summary>
        public TextEffectLibrary Library {
            get => library;
            set {
                library = value;
                if (isActiveAndEnabled) SyncLibrary();
            }
        }
        /// <summary>
        /// Multiplies the pace of the appearance, its pauses, the exit and its delay, for example to go faster
        /// while a button is held. The continuous effects keep their own pace.
        /// </summary>
        public float PlaybackSpeed {
            get => playbackSpeed;
            set => playbackSpeed = Mathf.Max(0f, value);
        }
        /// <summary>Current stage of the text.</summary>
        public TextEffectState State => timeline.State;

        // Lets the EditMode tests run the animation
        internal bool AnimatesInEditMode { get; set; }

        // Editor variables
        [SerializeField]
        [Tooltip("Effects and transitions that the text can use.")]
        private TextEffectLibrary library;
        [SerializeField]
        [Tooltip("Plays the appearance when the object is enabled and every time the text changes.")]
        private bool playOnEnable = true;
        [SerializeField]
        [Tooltip("Ignores the time scale, for example in pause menus.")]
        private bool useUnscaledTime;
        [SerializeField]
        [Min(0f)]
        [Tooltip("Multiplies the pace of the transitions and the pauses, but not of the continuous effects.")]
        private float playbackSpeed = 1f;

        // Private variables
        private readonly TextEffectTimeline timeline = new TextEffectTimeline();
        private readonly TextMeshBuffer meshBuffer = new TextMeshBuffer();
        private readonly List<ActiveEffect> activeEffects = new List<ActiveEffect>();
        private TextEffectParseResult currentText = TextEffectParseResult.Empty;
        private ActiveTransition appearance;
        private ActiveTransition disappearance;
        private TMP_Text textComponent;
        private TextEffectPreprocessor preprocessor;
        private ITextPreprocessor previousPreprocessor;
        private TextEffectTagSet installedTagSet;
        private int appliedVersion = NO_VERSION;
        private float elapsedTime;
        private bool isPaused;
        private bool usesReducedMotion;
        private int appliedRevision;

        #region Unity methods
        private void OnEnable() {
            // Not in Awake: after a script reload the Editor only calls OnEnable, and the reference is lost
            textComponent = GetComponent<TMP_Text>();
            previousPreprocessor = textComponent.textPreprocessor;
            textComponent.OnPreRenderText += HandlePreRenderText;
            isPaused = false;
            timeline.Reset();
            InstallPreprocessor();
        }

        private void LateUpdate() {
            if (IsPlaying()) Tick(useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);
            else SyncLibrary();
        }

        private void OnDisable() {
            timeline.Reset();
            meshBuffer.Clear();
            appliedVersion = NO_VERSION;

            // The text may have been destroyed first
            if (textComponent != null) {
                textComponent.OnPreRenderText -= HandlePreRenderText;
                if (ReferenceEquals(textComponent.textPreprocessor, preprocessor)) textComponent.textPreprocessor = previousPreprocessor;
                RequestMesh();
            }
        }

        private void OnValidate() {
            if (isActiveAndEnabled && preprocessor != null && textComponent != null) SyncLibrary();
        }
        #endregion

        #region Public methods
        /// <summary>
        /// Plays the appearance. During an exit, each character comes back from its current progress. It does
        /// nothing when the text is already visible or appearing.
        /// </summary>
        public void Show() {
            if (TrySyncText()) {
                timeline.Show();
                Draw();
            }
        }

        /// <summary>
        /// Plays the exit. During an appearance, the characters that are still hidden stay hidden and the others
        /// leave from their current progress. It does nothing when the text is already hidden or leaving.
        /// </summary>
        public void Hide() {
            if (TrySyncText()) {
                timeline.Hide();
                Draw();
            }
        }

        /// <summary>Completes the current transition at once, including its pending pauses.</summary>
        public void Skip() {
            if (TrySyncText()) {
                timeline.Skip();
                Draw();
            }
        }

        /// <summary>Freezes the transitions, the effects and the exit delay until <see cref="Resume"/>.</summary>
        public void Pause() {
            isPaused = true;
        }

        /// <summary>Goes on from the point where <see cref="Pause"/> froze the text.</summary>
        public void Resume() {
            isPaused = false;
        }
        #endregion

        internal void Tick(float deltaTime) {
            SyncLibrary();
            var transitionTime = deltaTime * playbackSpeed;
            var isNewText = TryStartPendingText(transitionTime);
            SyncEmptyText();
            SyncEffects();

            // Until the first mesh there are no characters, and the appearance would end at once
            if (!isPaused && !isNewText && appliedVersion != NO_VERSION) {
                var previousState = timeline.State;
                elapsedTime += deltaTime;
                timeline.Advance(transitionTime);

                if (timeline.State != previousState || IsMoving()) Draw();
            }
        }

        #region Private methods
        // The library gives another tag set when its list of definitions is edited
        private void SyncLibrary() {
            if (!ReferenceEquals(GetTagSet(), installedTagSet)) InstallPreprocessor();
        }

        private void InstallPreprocessor() {
            installedTagSet = GetTagSet();
            preprocessor = new TextEffectPreprocessor(new TextEffectParser(installedTagSet));
            textComponent.textPreprocessor = preprocessor;
            appliedVersion = NO_VERSION;
            // Its tags may not be in the new library
            currentText = TextEffectParseResult.Empty;
            RequestMesh();
        }

        // Assigning a preprocessor does not make TextMeshPro generate the text again
        private void RequestMesh() {
            textComponent.havePropertiesChanged = true;
            textComponent.SetAllDirty();
        }

        // A text assigned in this frame is not generated until the end of it, and the calls must act on it
        private bool TrySyncText() {
            if (isActiveAndEnabled && textComponent.havePropertiesChanged) textComponent.ForceMeshUpdate();
            if (isActiveAndEnabled) SyncEmptyText();

            return isActiveAndEnabled;
        }

        // Without this, a text that ends in the same frame in which another one replaces it would raise its event
        private bool TryStartPendingText(float deltaTime) {
            var previousVersion = appliedVersion;
            var isEnding = !isPaused && previousVersion != NO_VERSION && timeline.ChangesStateWithin(deltaTime);
            if (isEnding && textComponent.havePropertiesChanged) textComponent.ForceMeshUpdate();

            return appliedVersion != previousVersion;
        }

        // Called when the mesh is ready and before it is uploaded, so the first frame already has the effects
        private void HandlePreRenderText(TMP_TextInfo textInfo) {
            var isProcessed = preprocessor.TryTakeResult(out var result);
            var version = isProcessed ? preprocessor.Version : UNPROCESSED_VERSION;
            if (version != appliedVersion) StartText(isProcessed ? result : TextEffectParseResult.Empty, version);

            if (CanAnimate()) {
                meshBuffer.Capture(textInfo, textComponent.isOrthographic ? 1f : PERSPECTIVE_UNITS_PER_POINT, StoresLinearColors());
                timeline.SetCharacters(meshBuffer.TextPositions);
                WriteCharacters();
                // TextMeshPro uploads the whole mesh right after this
                meshBuffer.TakeChanges();
            } else {
                meshBuffer.Clear();
                timeline.SetCharacters(meshBuffer.TextPositions);
            }
        }

        // TextMeshPro does not raise OnPreRenderText for an empty text
        private void SyncEmptyText() {
            var isEmpty = !textComponent.havePropertiesChanged && textComponent.textInfo.characterCount == 0;

            // With a static font, the advanced generator draws nothing and does not even read the text
            if (isEmpty && !IsGeometrySupported()) preprocessor.PreprocessText(textComponent.text);

            if (isEmpty && preprocessor.Version != appliedVersion && preprocessor.TryTakeResult(out var result)) {
                StartText(result, preprocessor.Version);
                meshBuffer.Clear();
                timeline.SetCharacters(meshBuffer.TextPositions);
            }
        }

        private void StartText(TextEffectParseResult result, int version) {
            appliedVersion = version;
            elapsedTime = 0f;
            currentText = result;
            CreateEffects();

            // A static text is complete from its first frame, so it has nothing to wait for before raising Shown
            var isSupported = IsGeometrySupported();
            var pacedText = isSupported ? result : TextEffectParseResult.Empty;
            var hasDelay = TryGetExitDelay(result.Disappearance, out var delay);
            timeline.SetText(pacedText, appearance.Timing, disappearance.Timing, hasDelay ? delay : (float?)null, playOnEnable);

            foreach (var warning in result.Warnings)
                Warn(warning);
            if (!isSupported) Warn("The effects need the standard text generator and the normal geometry sorting; the text stays static.");
        }

        // The reduced motion and, in the Editor, the values of the definitions can change while a text is on screen.
        // Only the effects are replaced, so the times go on
        private void SyncEffects() {
            if (usesReducedMotion != TextEffectSettings.ReducedMotion || appliedRevision != TextEffectDefinition.Revision) {
                CreateEffects();
                timeline.SetTimings(appearance.Timing, disappearance.Timing);
                Draw();
            }
        }

        private void CreateEffects() {
            usesReducedMotion = TextEffectSettings.ReducedMotion;
            appliedRevision = TextEffectDefinition.Revision;
            appearance = CreateTransition(currentText.Appearance);
            disappearance = CreateTransition(currentText.Disappearance);
            activeEffects.Clear();

            foreach (var range in currentText.Ranges)
                if (library.TryGetEffect(range.Tag, out var definition) && IsAllowed(definition)) activeEffects.Add(new ActiveEffect(range, definition.Create(range.Parameters)));
        }

        private ActiveTransition CreateTransition(TransitionTag tag) {
            if (tag != null && library.TryGetTransition(tag.Preset, out var definition)) {
                var timing = new TransitionTiming(tag.GetDuration(definition.Duration), tag.GetStagger(definition.Stagger));
                return new ActiveTransition(IsAllowed(definition) ? definition.Create(tag.Parameters) : new FadeTransition(), timing);
            }

            return default;
        }

        private void Draw() {
            if (HasMeshToAnimate()) {
                if (meshBuffer.IsInSync(textComponent.textInfo)) {
                    WriteCharacters();
                    var changes = meshBuffer.TakeChanges();
                    if (changes != TMP_VertexDataUpdateFlags.None) textComponent.UpdateVertexData(changes);
                } else {
                    RequestMesh();
                }
            }
        }

        private void WriteCharacters() {
            for (var i = 0; i < meshBuffer.CharacterCount; i++)
                meshBuffer.Write(i, GetCharacterState(i));

            // Underlines, strikethroughs and marks span several characters, so they wait for all of them
            meshBuffer.WriteDecorations(timeline.IsComplete);
        }

        private CharState GetCharacterState(int index) {
            ref readonly var character = ref meshBuffer.GetCharacter(index);
            timeline.GetProgress(index, out var appearanceProgress, out var disappearanceProgress);

            // The default state has neither scale nor opacity
            var state = default(CharState);

            if (appearanceProgress > 0f && disappearanceProgress > 0f) {
                state.Scale = 1f;
                state.Color = character.Color;
                ApplyEffects(ref state, character.TextPosition, CreateContext(index, character, 1f));
                appearance.Apply(ref state, CreateContext(index, character, appearanceProgress));
                disappearance.Apply(ref state, CreateContext(index, character, disappearanceProgress));
            }

            return state;
        }

        private void ApplyEffects(ref CharState state, int textPosition, in CharContext context) {
            foreach (var activeEffect in activeEffects)
                if (activeEffect.Range.Contains(textPosition)) activeEffect.Effect.Apply(ref state, context);
        }

        [Conditional("UNITY_EDITOR")]
        private void Warn(string message) {
            Debug.LogWarning(message, this);
        }
        #endregion

        #region Auxiliar functions
        private TextEffectTagSet GetTagSet() {
            return library != null ? library.TagSet : EMPTY_TAG_SET;
        }

        private CharContext CreateContext(int index, in AnimatedCharacter character, float progress) {
            return new CharContext(index, elapsedTime, progress, character.FontSize, character.Center - meshBuffer.TextCenter);
        }

        private bool IsPlaying() {
            return Application.isPlaying || AnimatesInEditMode;
        }

        private bool CanAnimate() {
            return IsPlaying() && IsGeometrySupported();
        }

        private bool IsAllowed(TextEffectDefinition definition) {
            return !usesReducedMotion || !definition.IsMotion;
        }

        private bool IsMoving() {
            return timeline.IsTransitioning || (timeline.State == TextEffectState.Visible && activeEffects.Count > 0);
        }

        // While a change is pending the arrays no longer match the mesh on screen, and an empty text has no mesh
        private bool HasMeshToAnimate() {
            return CanAnimate()
                && meshBuffer.CharacterCount > 0
                && !textComponent.havePropertiesChanged
                && textComponent.textInfo.characterCount > 0;
        }

        // TextMeshPro converts the vertex colours of the 3D text; the Canvas converts those of the UI
        private bool StoresLinearColors() {
            return textComponent is TextMeshPro && QualitySettings.activeColorSpace == ColorSpace.Linear;
        }

        private static bool TryGetExitDelay(TransitionTag tag, out float delay) {
            delay = 0f;
            return tag != null && tag.TryGetDelay(out delay);
        }

        // The advanced generator does not index the characters by their position in the text with tags, and the
        // reverse sorting moves the vertices after OnPreRenderText
        private bool IsGeometrySupported() {
            var usesAdvancedGenerator = false;
            #if UGUI_ADVANCED_TEXT
            usesAdvancedGenerator = textComponent.enableAdvancedText || TMP_Settings.useAdvancedText;
            #endif

            return !usesAdvancedGenerator && textComponent.geometrySortingOrder == VertexSortingOrder.Normal;
        }
        #endregion
    }
}
