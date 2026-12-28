using System;
using System.Collections.Generic;
using UnityEngine;

namespace WealksPlayground.Systems.SerializeHandling.Samples {
    /// <summary>Data with basic types, Unity types and a list.</summary>
    [Serializable]
    public class CrateData {
        public string Name;
        public int Level;
        public Vector3 Position;
        public Quaternion Rotation;
        public Color Color;
        public List<string> Items;
    }
}
