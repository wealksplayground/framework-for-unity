using UnityEngine;

namespace WealksPlayground.Components.TextEffects.Runtime.Rendering {
    internal readonly struct AnimatedCharacter {
        public int TextPosition { get; }
        public int MaterialIndex { get; }
        public int VertexIndex { get; }
        public Vector3 Center { get; }
        public float FontSize { get; }
        public Color32 Color { get; }

        public AnimatedCharacter(int textPosition, int materialIndex, int vertexIndex, Vector3 center, float fontSize, Color32 color) {
            TextPosition = textPosition;
            MaterialIndex = materialIndex;
            VertexIndex = vertexIndex;
            Center = center;
            FontSize = fontSize;
            Color = color;
        }
    }
}
