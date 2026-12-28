using System;
using TMPro;
using UnityEngine;
using WealksPlayground.Components.TextEffects.Runtime.Structs;

namespace WealksPlayground.Components.TextEffects.Runtime.Rendering {
    // Copy of the vertices that TextMeshPro generated. Every frame starts from it, so the effects never accumulate
    internal sealed class TextMeshBuffer {
        private const int VERTICES_PER_CHARACTER = 4;
        private static readonly byte[] LINEAR_CHANNELS = CreateLinearChannels();

        public int CharacterCount { get; private set; }
        public Vector3 TextCenter => (minimum + maximum) * 0.5f;
        public ReadOnlySpan<int> TextPositions => new ReadOnlySpan<int>(textPositions, 0, CharacterCount);

        // Private variables
        private AnimatedCharacter[] characters = Array.Empty<AnimatedCharacter>();
        private int[] textPositions = Array.Empty<int>();
        private MaterialBuffer[] materials = Array.Empty<MaterialBuffer>();
        private int materialCount;
        private Vector3 minimum;
        private Vector3 maximum;
        private bool usesLinearColors;
        private TMP_VertexDataUpdateFlags changes;

        #region Public methods
        public void Capture(TMP_TextInfo textInfo, float unitsPerPoint, bool convertsColorsToLinear) {
            usesLinearColors = convertsColorsToLinear;
            CaptureMaterials(textInfo);
            CaptureCharacters(textInfo, unitsPerPoint);
        }

        public void Clear() {
            CharacterCount = 0;
            materialCount = 0;
        }

        // Measuring another text can make TextMeshPro replace its arrays without generating the mesh again
        public bool IsInSync(TMP_TextInfo textInfo) {
            var isInSync = textInfo.materialCount == materialCount;

            for (var i = 0; isInSync && i < materialCount; i++)
                isInSync = materials[i].IsInSync(textInfo.meshInfo[i]);

            return isInSync;
        }

        // Returns which data has really changed since the last call, to upload only that
        public TMP_VertexDataUpdateFlags TakeChanges() {
            var taken = changes;
            changes = TMP_VertexDataUpdateFlags.None;
            return taken;
        }

        public ref readonly AnimatedCharacter GetCharacter(int index) {
            return ref characters[index];
        }

        public void Write(int index, in CharState state) {
            WriteVertices(characters[index], state);
            WriteColors(characters[index], state.Color);
        }

        public void WriteDecorations(bool areVisible) {
            for (var i = 0; i < materialCount; i++) {
                var material = materials[i];

                for (var vertex = material.CharactersEnd; vertex < material.VertexCount; vertex++) {
                    var color = material.OriginalColors[vertex];
                    if (!areVisible) color.a = 0;
                    SetColor(ref material.MeshColors[vertex], color);
                }
            }
        }
        #endregion

        #region Private methods
        private void CaptureMaterials(TMP_TextInfo textInfo) {
            materialCount = textInfo.materialCount;

            if (materials.Length < materialCount) {
                var previousLength = materials.Length;
                Array.Resize(ref materials, materialCount);
                for (var i = previousLength; i < materialCount; i++)
                    materials[i] = new MaterialBuffer();
            }

            for (var i = 0; i < materialCount; i++)
                materials[i].Capture(textInfo.meshInfo[i]);
        }

        private void CaptureCharacters(TMP_TextInfo textInfo, float unitsPerPoint) {
            CharacterCount = 0;
            minimum = Vector3.positiveInfinity;
            maximum = Vector3.negativeInfinity;

            if (characters.Length < textInfo.characterCount) {
                characters = new AnimatedCharacter[Mathf.NextPowerOfTwo(textInfo.characterCount)];
                textPositions = new int[characters.Length];
            }

            for (var i = 0; i < textInfo.characterCount; i++)
                if (textInfo.characterInfo[i].isVisible) CaptureCharacter(textInfo.characterInfo[i], unitsPerPoint);
        }

        private void CaptureCharacter(in TMP_CharacterInfo info, float unitsPerPoint) {
            var material = materials[info.materialReferenceIndex];
            var bottomLeft = material.OriginalVertices[info.vertexIndex];
            var topRight = material.OriginalVertices[info.vertexIndex + 2];
            var center = (bottomLeft + topRight) * 0.5f;

            minimum = Vector3.Min(minimum, bottomLeft);
            maximum = Vector3.Max(maximum, topRight);
            material.CharactersEnd = Math.Max(material.CharactersEnd, info.vertexIndex + VERTICES_PER_CHARACTER);
            textPositions[CharacterCount] = info.index;
            characters[CharacterCount] = new AnimatedCharacter(info.index, info.materialReferenceIndex, info.vertexIndex, center, info.pointSize * unitsPerPoint, info.vertex_BL.color);
            CharacterCount++;
        }

        private void WriteVertices(in AnimatedCharacter character, in CharState state) {
            var material = materials[character.MaterialIndex];
            var angle = state.Rotation * Mathf.Deg2Rad;
            var cosine = Mathf.Cos(angle) * state.Scale;
            var sine = Mathf.Sin(angle) * state.Scale;
            var origin = character.Center + state.Offset;

            for (var i = character.VertexIndex; i < character.VertexIndex + VERTICES_PER_CHARACTER; i++) {
                var arm = material.OriginalVertices[i] - character.Center;
                SetVertex(ref material.MeshVertices[i], origin + new Vector3(arm.x * cosine - arm.y * sine, arm.x * sine + arm.y * cosine, arm.z));
            }
        }

        // A gradient gives each vertex its own colour. It is kept unless an effect replaces the tone
        private void WriteColors(in AnimatedCharacter character, Color32 color) {
            var material = materials[character.MaterialIndex];
            var original = character.Color;
            var isTinted = color.r != original.r || color.g != original.g || color.b != original.b;
            var opacity = original.a > 0 ? color.a / (float)original.a : 0f;
            var tint = usesLinearColors ? ToLinear(color) : color;

            for (var i = character.VertexIndex; i < character.VertexIndex + VERTICES_PER_CHARACTER; i++) {
                var vertexColor = isTinted ? tint : material.OriginalColors[i];
                vertexColor.a = (byte)Mathf.Min(255f, material.OriginalColors[i].a * opacity + 0.5f);
                SetColor(ref material.MeshColors[i], vertexColor);
            }
        }

        private void SetVertex(ref Vector3 target, Vector3 value) {
            if (!target.Equals(value)) {
                target = value;
                changes |= TMP_VertexDataUpdateFlags.Vertices;
            }
        }

        private void SetColor(ref Color32 target, Color32 value) {
            if (target.r != value.r || target.g != value.g || target.b != value.b || target.a != value.a) {
                target = value;
                changes |= TMP_VertexDataUpdateFlags.Colors32;
            }
        }
        #endregion

        #region Auxiliar functions
        private static Color32 ToLinear(Color32 color) {
            return new Color32(LINEAR_CHANNELS[color.r], LINEAR_CHANNELS[color.g], LINEAR_CHANNELS[color.b], color.a);
        }

        // Same rounding as TextMeshPro, whose conversion is internal
        private static byte[] CreateLinearChannels() {
            var channels = new byte[256];

            for (var i = 0; i < channels.Length; i++) {
                var value = i / 255f;
                channels[i] = (byte)((value <= 0.04045f ? value / 12.92f : Mathf.Pow((value + 0.055f) / 1.055f, 2.4f)) * 255f);
            }

            channels[255] = 255;
            return channels;
        }
        #endregion
    }
}
