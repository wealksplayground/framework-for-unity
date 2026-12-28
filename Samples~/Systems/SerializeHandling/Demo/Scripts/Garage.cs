using TMPro;
using UnityEngine;
using WealksPlayground.Systems.SerializeHandling.Runtime;
using WealksPlayground.Systems.SerializeHandling.Runtime.Enums;

namespace WealksPlayground.Systems.SerializeHandling.Samples {
    /// <summary>Garage where a car is designed and shared as a text that any player can paste.</summary>
    public class Garage : MonoBehaviour {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        // Editor variables
        [SerializeField]
        private Transform car;
        [SerializeField]
        private Renderer bodyRenderer;
        [SerializeField]
        private TMP_Text numberText;
        [SerializeField]
        private Color[] paints;
        [SerializeField]
        private Vector3[] sizes;
        [SerializeField]
        private TMP_InputField codeField;
        [SerializeField]
        private TMP_Text statusText;

        // Private variables
        private SerializeHandler serializeHandler;
        private CarDesign design = new CarDesign();
        private int paintIndex;
        private int sizeIndex;

        #region Unity methods
        private void Awake() {
            SerializeHandlerFactory.TryCreate(SerializeHandlingType.Json, out serializeHandler);
        }

        private void Start() {
            ShowDesign();
        }

        private void Update() {
            car.Rotate(0f, 15f * Time.deltaTime, 0f);
        }
        #endregion

        #region Public methods
        public void ChangePaint() {
            paintIndex = (paintIndex + 1) % paints.Length;
            design.Paint = paints[paintIndex];
            ShowDesign();
        }

        public void ChangeSize() {
            sizeIndex = (sizeIndex + 1) % sizes.Length;
            design.Size = sizes[sizeIndex];
            ShowDesign();
        }

        public void ChangeNumber() {
            design.Number = design.Number % 99 + 1;
            ShowDesign();
        }

        // The text comes from another player, so it may not be valid.
        public void LoadCode() {
            if (!serializeHandler.TryDeserialize<CarDesign>(codeField.text, out var sharedDesign) || sharedDesign == null) {
                statusText.text = "This code is not valid";
                return;
            }

            design = sharedDesign;
            ShowDesign();
            statusText.text = "Design loaded";
        }
        #endregion

        #region Private methods
        private void ShowDesign() {
            var properties = new MaterialPropertyBlock();
            properties.SetColor(BaseColorId, design.Paint);
            bodyRenderer.SetPropertyBlock(properties, 0);
            car.localScale = design.Size;
            numberText.text = design.Number.ToString("00");

            if (serializeHandler.TrySerialize(design, out var code))
                codeField.text = code;
            statusText.text = "Share this code";
        }
        #endregion
    }
}
