using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools.Constraints;
using UnityEngine.TextCore;
using WealksPlayground.Components.TextEffects.Runtime;
using WealksPlayground.Components.TextEffects.Runtime.Definitions;
using WealksPlayground.Components.TextEffects.Runtime.Enums;
using WealksPlayground.Components.TextEffects.Runtime.Interfaces;
using WealksPlayground.Components.TextEffects.Runtime.POCOs;
using WealksPlayground.Components.TextEffects.Runtime.Structs;
using Is = UnityEngine.TestTools.Constraints.Is;
using Object = UnityEngine.Object;

namespace WealksPlayground.Components.TextEffects.Tests {
    [TestFixture(typeof(TextMeshProUGUI))]
    [TestFixture(typeof(TextMeshPro))]
    public class TextEffectAnimatorTests {
        private const string MIXED_TEXT = "<b>uno</b> <wave freq=1 amp=0.5 phase=0><color=#FF0000>dos</color>\n<sprite=0> x</wave> tres";
        private const string MIXED_CLEAN_TEXT = "<b>uno</b> <color=#FF0000>dos</color>\n<sprite=0> x tres";
        private const float FONT_SIZE = 20f;
        private const float TOLERANCE = 0.001f;

        // Private variables
        private readonly Type textType;
        private readonly List<Object> createdObjects = new List<Object>();
        private TextEffectLibrary library;

        public TextEffectAnimatorTests(Type textType) {
            this.textType = textType;
        }

        [SetUp]
        public void SetUp() {
            var definitionTypes = new[] { typeof(WaveEffectDefinition), typeof(FadeTransitionDefinition), typeof(ScaleTransitionDefinition), typeof(DropTransitionDefinition), typeof(ShakeEffectDefinition), typeof(RainbowEffectDefinition), typeof(PulseEffectDefinition), typeof(SwingEffectDefinition), typeof(SlideTransitionDefinition), typeof(SlamTransitionDefinition), typeof(TintEffectDefinition) };
            library = ScriptableObject.CreateInstance<TextEffectLibrary>();
            createdObjects.Add(library);

            var serializedLibrary = new SerializedObject(library);
            var definitions = serializedLibrary.FindProperty("definitions");
            definitions.arraySize = definitionTypes.Length;
            for (var i = 0; i < definitionTypes.Length; i++) {
                var definition = ScriptableObject.CreateInstance(definitionTypes[i]);
                createdObjects.Add(definition);
                definitions.GetArrayElementAtIndex(i).objectReferenceValue = definition;
            }
            serializedLibrary.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown() {
            TextEffectSettings.ReducedMotion = false;
            foreach (var createdObject in createdObjects)
                if (createdObject != null) Object.DestroyImmediate(createdObject);
            createdObjects.Clear();
        }

        [Test]
        public void CharacterIndex_WithNativeTagsSpritesAndLineBreaks_IsThePositionInTheCleanText() {
            var text = CreateAnimatedText(MIXED_TEXT, out _, prepare: target => target.spriteAsset = CreateSpriteAsset());
            var sprites = 0;

            for (var i = 0; i < text.textInfo.characterCount; i++) {
                var character = text.textInfo.characterInfo[i];

                if (character.elementType == TMP_TextElementType.Sprite) {
                    Assert.That(MIXED_CLEAN_TEXT.Substring(character.index), Does.StartWith("<sprite=0>"));
                    sprites++;
                } else if (character.isVisible || character.character == '\n') {
                    Assert.That(MIXED_CLEAN_TEXT[character.index], Is.EqualTo(character.character));
                }
            }

            Assert.That(sprites, Is.EqualTo(1));
            Assert.That(VisibleCharacters(text), Has.Count.EqualTo(12));
        }

        [Test]
        public void Tick_WithMixedTags_MovesOnlyTheCharactersOfTheRange() {
            var text = CreateAnimatedText(MIXED_TEXT, out var animator);
            var reference = CreateText(MIXED_CLEAN_TEXT);
            var rangeStart = MIXED_CLEAN_TEXT.IndexOf("<color", StringComparison.Ordinal);
            var rangeEnd = MIXED_CLEAN_TEXT.IndexOf(" tres", StringComparison.Ordinal);

            // A quarter of a cycle is the top of the wave
            animator.Tick(0.25f);

            foreach (var i in VisibleCharacters(text)) {
                var position = text.textInfo.characterInfo[i].index;
                var expected = position >= rangeStart && position < rangeEnd ? 0.5f * EmSize(text) : 0f;
                AssertDisplacement(text, reference, i, expected);
            }
        }

        [Test]
        public void MeshGeneration_WithoutAnyTick_AlreadyUploadsTheEffect() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0.25>ab</wave>", out _);
            var reference = CreateText("ab");

            AssertDisplacement(text, reference, 0, 0f);
            AssertDisplacement(text, reference, 1, -0.5f * EmSize(text));
        }

        [Test]
        public void Tick_AfterAWholeCycle_ReturnsToTheOriginalVertices() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            var reference = CreateText("ab");

            for (var i = 0; i < 8; i++)
                animator.Tick(0.125f);

            AssertDisplacement(text, reference, 0, 0f);
            AssertDisplacement(text, reference, 1, 0f);
        }

        [Test]
        public void MeshGeneration_AfterResizingTheContainer_KeepsTheTime() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            var reference = CreateText("ab");
            animator.Tick(0.25f);

            text.rectTransform.sizeDelta = new Vector2(400f, 90f);
            reference.rectTransform.sizeDelta = new Vector2(400f, 90f);
            text.ForceMeshUpdate();
            reference.ForceMeshUpdate();

            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));
        }

        [Test]
        public void MeshGeneration_WithANewText_StartsTheTimeAgain() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            animator.Tick(0.25f);

            text.text = "<wave freq=1 amp=0.5 phase=0>cd</wave>";
            text.ForceMeshUpdate();

            AssertDisplacement(text, CreateText("cd"), 0, 0f);
        }

        [Test]
        public void Tick_WithSizeTags_ScalesTheDistanceWithTheCharacter() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>a<size=50%>b</size></wave>", out var animator);
            var reference = CreateText("a<size=50%>b</size>");

            animator.Tick(0.25f);

            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));
            AssertDisplacement(text, reference, 1, 0.25f * EmSize(text));
        }

        [Test]
        public void Tick_AfterMeasuringALongerText_KeepsTheMeshValid() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            text.GetPreferredValues(new string('x', 500));

            animator.Tick(0.25f);
            text.ForceMeshUpdate();
            animator.Tick(0f);

            AssertDisplacement(text, CreateText("ab"), 0, 0.5f * EmSize(text));
        }

        [Test]
        public void Tick_AfterEmptyingTheText_DoesNotDrawThePreviousOne() {
            var text = CreateAnimatedText("<wave>ab</wave>", out var animator);

            text.text = string.Empty;
            text.ForceMeshUpdate();

            Assert.DoesNotThrow(() => animator.Tick(0.1f));
            Assert.That(text.textInfo.characterCount, Is.Zero);
        }

        [Test]
        public void SetCharArray_SkipsThePreprocessorAndStopsTheEffects() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>abcdef</wave>", out var animator);
            var reference = CreateText("abcdef");

            text.SetCharArray("abcdef".ToCharArray());
            text.ForceMeshUpdate();
            animator.Tick(0.25f);
            AssertDisplacement(text, reference, 0, 0f);

            text.SetText("<wave freq=1 amp=0.5 phase=0>abcdef</wave>");
            text.ForceMeshUpdate();
            animator.Tick(0.25f);
            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));
        }

        [Test]
        public void Disable_RestoresThePreviousPreprocessorAndTheMesh() {
            var previous = new UpperCasePreprocessor();
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator, prepare: target => target.textPreprocessor = previous);
            animator.Tick(0.25f);
            Assert.That(text.textPreprocessor, Is.Not.SameAs(previous));

            animator.enabled = false;
            text.text = "ab";
            text.ForceMeshUpdate();

            Assert.That(text.textPreprocessor, Is.SameAs(previous));
            AssertDisplacement(text, CreateText("AB"), 0, 0f);
        }

        [Test]
        public void OutsidePlayMode_ShowsTheCleanTextWithoutEffects() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0.25>ab</wave>", out var animator);
            var reference = CreateText("ab");

            animator.AnimatesInEditMode = false;
            text.ForceMeshUpdate();

            Assert.That(text.GetParsedText(), Is.EqualTo("ab"));
            AssertDisplacement(text, reference, 1, 0f);
        }

        [Test]
        public void Tick_WithTwoHundredCharacters_DoesNotAllocate() {
            var content = string.Concat(Enumerable.Repeat("abcdefghij", 20));
            var text = CreateAnimatedText($"<wave>{content}</wave>", out var animator);
            Assert.That(VisibleCharacters(text), Has.Count.EqualTo(200));
            animator.Tick(0.016f);

            Assert.That(() => animator.Tick(0.016f), Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void FirstFrame_WithAnAppearance_UploadsEveryCharacterHidden() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=1>ab", out _);
            AssertHidden(text);

            text.text = "<in fade dur=1 stagger=1>cd";
            text.ForceMeshUpdate();
            AssertHidden(text);
        }

        [Test]
        public void VisibleText_WithoutEffects_IsTheSameAsWithoutTheAnimator() {
            var text = CreateAnimatedText("<in scale dur=1><u>ab</u> <mark>cd</mark>", out var animator, prepare: SetGradient);
            var reference = CreateText("<u>ab</u> <mark>cd</mark>", SetGradient);

            animator.Tick(5f);

            Assert.That(animator.State, Is.EqualTo(TextEffectState.Visible));
            Assert.That(UploadedColors(text), Is.EqualTo(UploadedColors(reference)));
            for (var i = 0; i < 2; i++)
                AssertDisplacement(text, reference, i, 0f);
        }

        [Test]
        public void Fade_ChangesTheOpacityAndKeepsTheGradient() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0>ab", out var animator, prepare: SetGradient);
            var reference = CreateText("ab", SetGradient);

            animator.Tick(0.5f);

            AssertDisplacement(text, reference, 0, 0f);
            var colors = UploadedColors(text);
            var originals = UploadedColors(reference);
            for (var i = 0; i < 8; i++) {
                Assert.That(colors[i].a, Is.EqualTo(127).Within(1));
                Assert.That((colors[i].r, colors[i].g, colors[i].b), Is.EqualTo((originals[i].r, originals[i].g, originals[i].b)));
            }
        }

        [Test]
        public void Scale_GrowsTheCharacterFromItsCentre() {
            var text = CreateAnimatedText("<in scale dur=1 stagger=0>ab", out var animator);
            var reference = CreateText("ab");

            animator.Tick(0.5f);

            var vertices = UploadedVertices(text, 1);
            var originals = UploadedVertices(reference, 1);
            var center = (originals[0] + originals[2]) * 0.5f;
            for (var i = 0; i < 4; i++)
                Assert.That(Vector3.Distance(vertices[i], center + (originals[i] - center) * 0.5f), Is.Zero.Within(TOLERANCE));
        }

        [Test]
        public void Drop_FallsFromTheDistanceInEm() {
            var text = CreateAnimatedText("<in drop dur=1 stagger=0 dist=2>ab", out var animator);
            var reference = CreateText("ab");

            animator.Tick(0.5f);
            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));

            animator.Tick(0.5f);
            AssertDisplacement(text, reference, 0, 0f);
        }

        [Test]
        public void Effect_ThatChangesTheTone_GivesTheSameColorAsTextMeshPro() {
            var tone = new Color32(100, 150, 200, 255);
            var text = CreateAnimatedText("<tint>ab</tint>", out _, prepare: SetGradient);
            var reference = CreateText("ab", target => target.color = tone);

            Assert.That(UploadedColors(text), Is.EqualTo(UploadedColors(reference)));
        }

        [Test]
        public void Decorations_AreOnlyVisibleWhenEveryCharacterIs() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0><out fade dur=1 stagger=0><u>ab</u>", out var animator);
            Assert.That(DecorationAlphas(text), Is.Not.Empty.And.All.Zero);

            animator.Tick(0.5f);
            Assert.That(DecorationAlphas(text), Is.All.Zero);

            animator.Tick(0.5f);
            Assert.That(DecorationAlphas(text), Has.Some.GreaterThan(0));

            animator.Hide();
            Assert.That(DecorationAlphas(text), Is.All.Zero);
        }

        [Test]
        public void Decorations_WithoutAppearance_AreVisibleInTheFirstFrame() {
            var text = CreateAnimatedText("<u>ab</u>", out _);

            Assert.That(DecorationAlphas(text), Has.Some.GreaterThan(0));
        }

        [Test]
        public void WithoutPlayOnEnable_TheTextWaitsForShow() {
            var text = CreateAnimatedText("ab", out var animator, playOnEnable: false);
            animator.Tick(5f);
            AssertHidden(text);

            text.text = "cd";
            text.ForceMeshUpdate();
            AssertHidden(text);

            animator.Show();
            AssertDisplacement(text, CreateText("cd"), 0, 0f);
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(255));
        }

        [Test]
        public void Resize_InTheMiddleOfTheAppearance_DoesNotRestartIt() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0>ab", out var animator);
            animator.Tick(0.5f);

            text.rectTransform.sizeDelta = new Vector2(400f, 90f);
            text.ForceMeshUpdate();
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(127).Within(1));

            text.text = "<in fade dur=1 stagger=0>ab";
            text.ForceMeshUpdate();
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(127).Within(1));
        }

        [Test]
        public void Hide_InTheMiddleOfTheAppearance_DoesNotChangeTheFrame() {
            var text = CreateAnimatedText("<in drop dur=1 stagger=0.5><out scale dur=1 stagger=0>abc", out var animator);
            animator.Tick(1f);
            var vertices = UploadedVertices(text, 1);
            var colors = UploadedColors(text);

            animator.Hide();

            Assert.That(UploadedVertices(text, 1), Is.EqualTo(vertices));
            Assert.That(UploadedColors(text), Is.EqualTo(colors));
        }

        [Test]
        public void Skip_RightAfterAssigningAText_CompletesTheNewOne() {
            var text = CreateAnimatedText("<in fade>ab", out var animator);
            var shownCount = 0;
            animator.Shown += () => shownCount++;

            text.text = "<in fade dur=1><pause=3>cd<pause=3>";
            animator.Skip();
            animator.Tick(10f);

            Assert.That(shownCount, Is.EqualTo(1));
            Assert.That(text.GetParsedText(), Is.EqualTo("cd"));
            Assert.That(UploadedColors(text)[4].a, Is.EqualTo(255));
        }

        [Test]
        public void Pause_FreezesTheTransitionAndTheEffects() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0><wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            var reference = CreateText("ab");
            animator.Tick(0.25f);

            animator.Pause();
            animator.Tick(0.5f);
            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(63).Within(1));

            animator.Resume();
            animator.Tick(0.5f);
            AssertDisplacement(text, reference, 0, -0.5f * EmSize(text));
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(191).Within(1));
        }

        [Test]
        public void EmptyText_StillCompletesItsAppearance() {
            var text = CreateAnimatedText("ab", out var animator);
            animator.Tick(0.1f);
            var shownCount = 0;
            animator.Shown += () => shownCount++;

            text.text = "<pause=1>";
            text.ForceMeshUpdate();
            animator.Tick(0.5f);
            Assert.That(shownCount, Is.Zero);

            animator.Tick(0.5f);
            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void SyntaxExample_PlaysFromTheStartToTheExit() {
            var text = CreateAnimatedText("<in fade dur=0.3 stagger=0.04><out drop dur=0.2 delay=2>\n"
                + "Cuidado con el <wave freq=2 amp=0.1>dragón</wave>...<pause=0.5> ¡corre!", out var animator);
            var hiddenCount = 0;
            animator.Hidden += () => hiddenCount++;
            var visible = VisibleCharacters(text);
            var firstAfterPause = text.textInfo.characterInfo[visible.First(i => text.textInfo.characterInfo[i].character == '¡')].vertexIndex;
            Assert.That(visible, Has.Count.EqualTo(28));

            // The 21 previous characters have already entered, and the pause goes on
            animator.Tick(1.3f);
            Assert.That(UploadedColors(text)[firstAfterPause - 1].a, Is.EqualTo(255));
            Assert.That(UploadedColors(text)[firstAfterPause].a, Is.Zero);

            animator.Tick(0.6f);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Visible));

            animator.Tick(2f);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Disappearing));

            animator.Tick(2f);
            Assert.That(hiddenCount, Is.EqualTo(1));
            AssertHidden(text);
        }

        [Test]
        public void AutoSizedText_KeepsTheEffects() {
            void EnableAutoSizing(TMP_Text target) {
                target.enableAutoSizing = true;
                target.fontSizeMin = 1f;
                target.fontSizeMax = 300f;
                target.rectTransform.sizeDelta = new Vector2(30f, 10f);
            }
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>abcdef</wave>", out var animator, prepare: EnableAutoSizing);
            var reference = CreateText("abcdef", EnableAutoSizing);

            animator.Tick(0.25f);

            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text) * text.fontSize / FONT_SIZE);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Tick_WithNothingMoving_DoesNotTouchTheMesh(bool isVisible) {
            var text = CreateAnimatedText(isVisible ? "ab" : "<wave>ab</wave>", out var animator, playOnEnable: isVisible);
            animator.Tick(1f);
            var mesh = text.textInfo.meshInfo[0].mesh;
            var marker = Enumerable.Repeat(Vector3.one, mesh.vertexCount).ToArray();
            mesh.vertices = marker;

            animator.Tick(1f);

            Assert.That(mesh.vertices, Is.EqualTo(marker));
        }

        [TestCase("drop", "scale")]
        [TestCase("slam", "slide")]
        public void Tick_DuringATransitionWithTwoHundredCharacters_DoesNotAllocate(string appearance, string disappearance) {
            var content = string.Concat(Enumerable.Repeat("abcdefghij", 20));
            CreateAnimatedText($"<in {appearance} dur=1 stagger=0.01><out {disappearance} delay=0><speed=2><wave><shake><pulse><swing><rainbow>{content}", out var animator);
            animator.Tick(0.1f);

            Assert.That(() => animator.Tick(0.1f), Is.Not.AllocatingGCMemory());
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Appearing));

            animator.Skip();
            animator.Tick(0.1f);
            Assert.That(() => animator.Tick(0.1f), Is.Not.AllocatingGCMemory());
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Disappearing));
        }

        [Test]
        public void ReducedMotion_StopsTheMovementAndKeepsTheColor() {
            TextEffectSettings.ReducedMotion = true;
            var text = CreateAnimatedText("<wave><shake><pulse><swing><rainbow>ab</rainbow></swing></pulse></shake></wave>", out var animator);
            var reference = CreateText("ab");

            animator.Tick(0.3f);

            AssertDisplacement(text, reference, 0, 0f);
            AssertDisplacement(text, reference, 1, 0f);
            Assert.That(UploadedColors(text), Is.Not.EqualTo(UploadedColors(reference)));
        }

        [TestCase("drop")]
        [TestCase("scale")]
        [TestCase("slide")]
        [TestCase("slam")]
        public void ReducedMotion_ReplacesTheTransitionWithAFadeOfTheSameTiming(string preset) {
            TextEffectSettings.ReducedMotion = true;
            var text = CreateAnimatedText($"<in {preset} dur=1 stagger=0>a<pause=0.25>b", out var animator);

            animator.Tick(0.5f);

            AssertDisplacement(text, CreateText("ab"), 0, 0f);
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(127).Within(1));
            Assert.That(UploadedColors(text)[4].a, Is.EqualTo(63).Within(1));
        }

        [Test]
        public void ReducedMotion_ChangedWithATextOnScreen_DoesNotStartItAgain() {
            var text = CreateAnimatedText("<wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            var reference = CreateText("ab");
            animator.Tick(0.25f);
            var shownCount = 0;
            animator.Shown += () => shownCount++;

            TextEffectSettings.ReducedMotion = true;
            animator.Tick(0f);
            AssertDisplacement(text, reference, 0, 0f);

            TextEffectSettings.ReducedMotion = false;
            animator.Tick(0f);
            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));
            Assert.That(shownCount, Is.Zero);
        }

        [Test]
        public void Slam_WithoutStagger_ScalesTheWholeTextAroundItsCentre() {
            const string content = "ab <sprite=0>\ncde";
            var text = CreateAnimatedText($"<in slam dur=1 stagger=0 from=3 rebound=0>{content}", out var animator);
            var reference = CreateText(content);
            var bounds = new Bounds(UploadedVertices(reference, 0)[0], Vector3.zero);
            foreach (var i in VisibleCharacters(reference))
                foreach (var vertex in UploadedVertices(reference, i))
                    bounds.Encapsulate(vertex);
            AssertHidden(text);

            animator.Tick(0.3f);

            foreach (var i in VisibleCharacters(reference)) {
                var expected = UploadedVertices(reference, i).Select(vertex => bounds.center + (vertex - bounds.center) * 2.5f).ToArray();
                var actual = UploadedVertices(text, i);
                for (var j = 0; j < expected.Length; j++)
                    Assert.That(Vector3.Distance(actual[j], expected[j]), Is.Zero.Within(TOLERANCE), $"vertex {j} of character {i}");
            }
        }

        [Test]
        public void SpeedTag_ChangesThePaceOfTheLaterCharacters() {
            var text = CreateAnimatedText("<in fade dur=0 stagger=0.5>a<speed=5>bc", out var animator);

            animator.Tick(0.15f);

            Assert.That(new[] { 0, 4, 8 }.Select(i => (int)UploadedColors(text)[i].a), Is.EqualTo(new[] { 255, 255, 0 }));
        }

        [Test]
        public void PlaybackSpeed_ChangesTheTransitionAndNotTheEffects() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0><wave freq=1 amp=0.5 phase=0>ab</wave>", out var animator);
            animator.PlaybackSpeed = 2f;

            animator.Tick(0.25f);

            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(127).Within(1));
            AssertDisplacement(text, CreateText("ab"), 0, 0.5f * EmSize(text));
        }

        [Test]
        public void PlaybackSpeed_ChangesThePausesTheDelayAndTheExit() {
            CreateAnimatedText("<out fade dur=1 stagger=0 delay=2>a<pause=1>b", out var animator);
            animator.PlaybackSpeed = 4f;

            animator.Tick(0.25f);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Visible));

            animator.Tick(0.5f);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Disappearing));

            animator.Tick(0.25f);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Hidden));
        }

        [Test]
        public void PlaybackSpeed_Negative_StopsTheTransitionInsteadOfReversingIt() {
            CreateAnimatedText("<in fade dur=1>ab", out var animator);
            animator.PlaybackSpeed = -1f;

            animator.Tick(10f);

            Assert.That(animator.PlaybackSpeed, Is.Zero);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Appearing));
        }

        [Test]
        public void NewText_AssignedInTheFrameAFasterAppearanceEnds_OnlyRaisesItsOwnShown() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0>ab", out var animator);
            var shownCount = 0;
            animator.Shown += () => shownCount++;
            animator.PlaybackSpeed = 10f;
            animator.Tick(0.05f);

            text.text = "<in fade dur=1 stagger=0>cd";
            animator.Tick(0.06f);

            Assert.That(shownCount, Is.Zero);
        }

        [Test]
        public void Library_AssignedFromCode_StartsTheEffects() {
            var text = CreateText("<wave freq=1 amp=0.5 phase=0>ab</wave>");
            var animator = text.gameObject.AddComponent<TextEffectAnimator>();
            animator.AnimatesInEditMode = true;

            animator.Library = library;
            text.ForceMeshUpdate();
            animator.Tick(0.25f);

            Assert.That(animator.Library, Is.SameAs(library));
            Assert.That(text.GetParsedText(), Is.EqualTo("ab"));
            AssertDisplacement(text, CreateText("ab"), 0, 0.5f * EmSize(text));
        }

        [Test]
        public void UnsupportedGeometry_KeepsTheTextStaticAndStillRaisesTheEvents() {
            var text = CreateAnimatedText("<in fade dur=1><out fade dur=1 delay=2>ab<pause=5>", out var animator, prepare: target => target.geometrySortingOrder = VertexSortingOrder.Reverse);
            AssertEventsOfAStaticText(animator);
            Assert.That(UploadedColors(text).Take(8).Select(color => (int)color.a), Is.All.EqualTo(255));
        }

        #if UGUI_ADVANCED_TEXT
        // The generator only draws dynamic fonts
        [TestCase(AtlasPopulationMode.Dynamic, 2)]
        [TestCase(AtlasPopulationMode.Static, 0)]
        public void AdvancedTextGenerator_StillRaisesTheEvents(AtlasPopulationMode populationMode, int characterCount) {
            var text = CreateAnimatedText("<in fade dur=1><out fade dur=1 delay=2>ab<pause=5>", out var animator, prepare: target => {
                target.enableAdvancedText = true;
                target.font = CreateFont(populationMode);
            });

            Assert.That(text.textInfo.characterCount, Is.EqualTo(characterCount));
            AssertEventsOfAStaticText(animator);
        }
        #endif

        [Test]
        public void NewText_AssignedInTheFrameTheAppearanceEnds_OnlyRaisesItsOwnShown() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0>ab", out var animator);
            var shownCount = 0;
            animator.Shown += () => shownCount++;
            animator.Tick(0.9f);

            text.text = "<in fade dur=1 stagger=0>cd";
            animator.Tick(0.2f);
            Assert.That(shownCount, Is.Zero);
            text.ForceMeshUpdate();
            AssertHidden(text);

            animator.Tick(1f);
            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void NewText_AssignedInTheFrameTheExitEnds_DoesNotRaiseHidden() {
            var text = CreateAnimatedText("<out fade dur=1 stagger=0>ab", out var animator);
            var hiddenCount = 0;
            animator.Hidden += () => hiddenCount++;
            animator.Tick(0.1f);
            animator.Hide();
            animator.Tick(0.9f);

            text.text = "cd";
            animator.Tick(0.2f);

            Assert.That(hiddenCount, Is.Zero);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Appearing));
        }

        [Test]
        public void ColorChange_InTheFrameTheAppearanceEnds_DoesNotDelayShown() {
            var text = CreateAnimatedText("<in fade dur=1 stagger=0>ab", out var animator);
            var shownCount = 0;
            animator.Shown += () => shownCount++;
            animator.Tick(0.9f);

            text.color = Color.red;
            animator.Tick(0.2f);

            Assert.That(shownCount, Is.EqualTo(1));
        }

        [Test]
        public void DefinitionEdited_WithATextOnScreen_AppliesItWithoutStartingAgain() {
            var text = CreateAnimatedText("<in fade stagger=0><wave freq=1 phase=0>ab</wave>", out var animator);
            var reference = CreateText("ab");
            Edit(createdObjects.OfType<FadeTransitionDefinition>().Single(), "duration", property => property.floatValue = 1f);
            animator.Tick(0.25f);

            Edit(createdObjects.OfType<WaveEffectDefinition>().Single(), "amplitude", property => property.floatValue = 0.5f);
            Edit(createdObjects.OfType<FadeTransitionDefinition>().Single(), "duration", property => property.floatValue = 0.5f);
            animator.Tick(0f);

            AssertDisplacement(text, reference, 0, 0.5f * EmSize(text));
            Assert.That(UploadedColors(text)[0].a, Is.EqualTo(127).Within(1));

            animator.Tick(0.25f);
            Assert.That(animator.State, Is.EqualTo(TextEffectState.Visible));
        }

        [Test]
        public void LibraryEdited_WithATextOnScreen_ReadsTheTagsAgain() {
            var text = CreateAnimatedText("<wave>ab</wave>", out var animator);

            Edit(library, "definitions", property => property.arraySize = 0);
            animator.Tick(0f);
            text.ForceMeshUpdate();

            Assert.That(text.GetParsedText(), Is.EqualTo("<wave>ab</wave>"));
        }

        #region Auxiliar functions
        private TMP_Text CreateAnimatedText(string source, out TextEffectAnimator animator, Action<TMP_Text> prepare = null, bool playOnEnable = true) {
            var text = CreateInactiveText(source);
            prepare?.Invoke(text);
            animator = text.gameObject.AddComponent<TextEffectAnimator>();
            animator.AnimatesInEditMode = true;

            var serializedAnimator = new SerializedObject(animator);
            serializedAnimator.FindProperty("library").objectReferenceValue = library;
            serializedAnimator.FindProperty("playOnEnable").boolValue = playOnEnable;
            serializedAnimator.ApplyModifiedPropertiesWithoutUndo();

            return Activate(text);
        }

        private TMP_Text CreateText(string source, Action<TMP_Text> prepare = null) {
            var text = CreateInactiveText(source);
            prepare?.Invoke(text);
            return Activate(text);
        }

        private TMP_Text CreateInactiveText(string source) {
            var root = new GameObject("Canvas", typeof(Canvas));
            createdObjects.Add(root);

            var child = new GameObject("Text", typeof(RectTransform));
            child.SetActive(false);
            child.transform.SetParent(root.transform, false);

            var text = (TMP_Text)child.AddComponent(textType);
            text.rectTransform.sizeDelta = new Vector2(2000f, 500f);
            text.fontSize = FONT_SIZE;
            text.text = source;
            return text;
        }

        private static TMP_Text Activate(TMP_Text text) {
            text.gameObject.SetActive(true);
            text.ForceMeshUpdate();
            return text;
        }

        // The tests bring their own fonts and sprites, because the default ones of TextMesh Pro depend on the version of Unity
        private TMP_FontAsset CreateFont(AtlasPopulationMode populationMode) {
            var path = AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("LiberationSans t:Font")[0]);
            var font = TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>(path));
            font.TryAddCharacters("ab");
            font.atlasPopulationMode = populationMode;
            createdObjects.Add(font);
            return font;
        }

        private TMP_SpriteAsset CreateSpriteAsset() {
            const int SIZE = 16;
            var texture = new Texture2D(SIZE, SIZE);
            var material = new Material(Shader.Find("TextMeshPro/Sprite")) { mainTexture = texture };
            var spriteAsset = ScriptableObject.CreateInstance<TMP_SpriteAsset>();
            createdObjects.Add(texture);
            createdObjects.Add(material);
            createdObjects.Add(spriteAsset);

            // Without a version, TextMesh Pro takes it for an old asset and empties its tables
            Edit(spriteAsset, "m_Version", version => version.stringValue = "1.1.0");
            var glyph = new TMP_SpriteGlyph(0, new GlyphMetrics(SIZE, SIZE, 0f, SIZE, SIZE), new GlyphRect(0, 0, SIZE, SIZE), 1f, 0);
            spriteAsset.spriteGlyphTable.Add(glyph);
            spriteAsset.spriteCharacterTable.Add(new TMP_SpriteCharacter(0xFFFE, spriteAsset, glyph));
            spriteAsset.spriteSheet = texture;
            spriteAsset.material = material;
            spriteAsset.UpdateLookupTables();
            return spriteAsset;
        }

        private static void Edit(Object target, string propertyName, Action<SerializedProperty> change) {
            var serializedTarget = new SerializedObject(target);
            change(serializedTarget.FindProperty(propertyName));
            serializedTarget.ApplyModifiedProperties();
        }

        // The text starts with an exit delay of 2 seconds
        private static void AssertEventsOfAStaticText(TextEffectAnimator animator) {
            var shownCount = 0;
            var hiddenCount = 0;
            animator.Shown += () => shownCount++;
            animator.Hidden += () => hiddenCount++;

            // LateUpdate and not Tick, because it decides whether a text that cannot be animated advances
            animator.SendMessage("LateUpdate");
            Assert.That(shownCount, Is.EqualTo(1));

            animator.Tick(1.5f);
            Assert.That(hiddenCount, Is.Zero);

            animator.Tick(1f);
            Assert.That(hiddenCount, Is.EqualTo(1));
        }

        private static void SetGradient(TMP_Text text) {
            text.enableVertexGradient = true;
            text.colorGradient = new VertexGradient(new Color32(200, 40, 40, 255), new Color32(40, 200, 40, 255), new Color32(40, 40, 200, 255), new Color32(90, 90, 90, 255));
        }

        private static List<int> VisibleCharacters(TMP_Text text) {
            return Enumerable.Range(0, text.textInfo.characterCount).Where(i => text.textInfo.characterInfo[i].isVisible).ToList();
        }

        private static float EmSize(TMP_Text text) {
            return text.isOrthographic ? FONT_SIZE : FONT_SIZE * 0.1f;
        }

        // Reads the uploaded mesh and not textInfo, which is only the working copy
        private static void AssertDisplacement(TMP_Text text, TMP_Text reference, int characterIndex, float expected) {
            var actual = UploadedVertices(text, characterIndex);
            var original = UploadedVertices(reference, characterIndex);

            for (var i = 0; i < actual.Length; i++) {
                var displacement = actual[i] - original[i];
                Assert.That(displacement.x, Is.Zero.Within(TOLERANCE), $"x of character {characterIndex}");
                Assert.That(displacement.y, Is.EqualTo(expected).Within(TOLERANCE), $"y of character {characterIndex}");
            }
        }

        private static Vector3[] UploadedVertices(TMP_Text text, int characterIndex) {
            var character = text.textInfo.characterInfo[characterIndex];
            var mesh = text.textInfo.meshInfo[character.materialReferenceIndex].mesh;
            return mesh.vertices.Skip(character.vertexIndex).Take(4).ToArray();
        }

        private static Color32[] UploadedColors(TMP_Text text) {
            return text.textInfo.meshInfo[0].mesh.colors32.Take(text.textInfo.meshInfo[0].vertexCount).ToArray();
        }

        private static int[] DecorationAlphas(TMP_Text text) {
            return UploadedColors(text).Skip(VisibleCharacters(text).Count * 4).Select(color => (int)color.a).ToArray();
        }

        private static void AssertHidden(TMP_Text text) {
            Assert.That(VisibleCharacters(text), Is.Not.Empty);
            Assert.That(UploadedColors(text).Select(color => (int)color.a), Is.All.Zero);
            foreach (var i in VisibleCharacters(text))
                Assert.That(UploadedVertices(text, i).Distinct().Count(), Is.EqualTo(1));
        }
        #endregion

        // Also proves that a new effect does not need any change in the framework
        private sealed class TintEffectDefinition : TextEffectDefinition, ICharEffect {
            public override string Tag => "tint";
            public override string[] ParameterNames => Array.Empty<string>();

            public override ICharEffect Create(TagParams parameters) {
                return this;
            }

            public void Apply(ref CharState state, in CharContext context) {
                state.Color = new Color32(100, 150, 200, state.Color.a);
            }
        }

        private sealed class UpperCasePreprocessor : ITextPreprocessor {
            public string PreprocessText(string text) {
                return text.ToUpperInvariant();
            }
        }
    }
}
