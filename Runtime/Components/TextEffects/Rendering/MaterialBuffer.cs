using System;
using TMPro;
using UnityEngine;

namespace WealksPlayground.Components.TextEffects.Runtime.Rendering {
    internal sealed class MaterialBuffer {
        public Vector3[] OriginalVertices { get; private set; } = Array.Empty<Vector3>();
        public Color32[] OriginalColors { get; private set; } = Array.Empty<Color32>();
        // Arrays of TextMeshPro, which it uploads to the mesh
        public Vector3[] MeshVertices { get; private set; }
        public Color32[] MeshColors { get; private set; }
        public int VertexCount { get; private set; }
        // The vertices from here on are underlines, strikethroughs and marks
        public int CharactersEnd { get; set; }

        #region Public methods
        public void Capture(in TMP_MeshInfo meshInfo) {
            MeshVertices = meshInfo.vertices;
            MeshColors = meshInfo.colors32;
            VertexCount = meshInfo.vertexCount;
            CharactersEnd = 0;

            if (OriginalVertices.Length < MeshVertices.Length) {
                OriginalVertices = new Vector3[MeshVertices.Length];
                OriginalColors = new Color32[MeshVertices.Length];
            }

            Array.Copy(MeshVertices, OriginalVertices, MeshVertices.Length);
            Array.Copy(MeshColors, OriginalColors, MeshColors.Length);
        }

        public bool IsInSync(in TMP_MeshInfo meshInfo) {
            return ReferenceEquals(MeshVertices, meshInfo.vertices) && ReferenceEquals(MeshColors, meshInfo.colors32);
        }
        #endregion
    }
}
