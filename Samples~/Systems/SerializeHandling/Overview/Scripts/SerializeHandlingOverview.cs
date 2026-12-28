using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WealksPlayground.Systems.SerializeHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime.Enums;

namespace WealksPlayground.Systems.SerializeHandling.Samples {
    /// <summary>Turns a crate into text and back, with the handler of the module and with a custom one.</summary>
    public class SerializeHandlingOverview : MonoBehaviour {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // Editor variables
        [SerializeField]
        private Transform crate;
        [SerializeField]
        private TMP_Text nameText;
        [SerializeField]
        private float area;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private SerializeHandler serializeHandler;
        private string handlerName;
        private string result = "none";
        private string content = string.Empty;
        private int level = 1;

        #region Unity methods
        private void Awake() {
            UseJson();
        }

        private void Update() {
            stateText.text = $"Handler: {handlerName}\nLast result: {result}";
            messagesText.text = content;
        }
        #endregion

        #region Public methods
        public void UseJson() {
            result = $"TryCreate  →  {SerializeHandlerFactory.TryCreate(SerializeHandlingType.Json, out serializeHandler)}";
            handlerName = serializeHandler.GetType().Name;
        }

        public void UseCustom() {
            serializeHandler = new UnityJsonSerializeHandler();
            handlerName = serializeHandler.GetType().Name;
        }

        public void ChangeCrate() {
            level++;
            crate.SetPositionAndRotation(new Vector3(Random.Range(-area, area), crate.position.y, Random.Range(-area, area)), Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
            Paint(Random.ColorHSV(0f, 1f, 0.5f, 0.8f, 0.8f, 1f));
            nameText.text = $"CRATE {level}";
        }

        public void Serialize() {
            var data = new CrateData {
                Name = nameText.text,
                Level = level,
                Position = crate.position,
                Rotation = crate.rotation,
                Color = GetColor(),
                Items = new List<string> { "Key", "Potion" }
            };
            result = $"TrySerialize  →  {serializeHandler.TrySerialize(data, out content)}";
        }

        public void Deserialize() {
            var isDeserialized = serializeHandler.TryDeserialize<CrateData>(content, out var data);
            result = $"TryDeserialize  →  {isDeserialized}";
            if (!isDeserialized || data == null)
                return;

            level = data.Level;
            nameText.text = data.Name;
            crate.SetPositionAndRotation(data.Position, data.Rotation);
            Paint(data.Color);
        }

        // A content that is not valid returns false and logs the reason, without an exception.
        public void DeserializeInvalidContent() {
            result = $"TryDeserialize  →  {serializeHandler.TryDeserialize<CrateData>("{ not valid", out _)}";
        }
        #endregion

        #region Private methods
        private void Paint(Color color) {
            var properties = new MaterialPropertyBlock();
            properties.SetColor(BaseColorId, color);
            crate.GetComponentInChildren<Renderer>().SetPropertyBlock(properties);
        }

        private Color GetColor() {
            var properties = new MaterialPropertyBlock();
            crate.GetComponentInChildren<Renderer>().GetPropertyBlock(properties);
            return properties.isEmpty ? Color.white : properties.GetColor(BaseColorId);
        }
        #endregion
    }
}
