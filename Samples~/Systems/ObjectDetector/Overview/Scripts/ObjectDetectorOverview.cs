using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using WealksPlayground.Systems.ObjectDetector.Runtime.Interfaces;
using WealksPlayground.Systems.ObjectDetector.Runtime.Strategies;
using Framework = WealksPlayground.Systems.ObjectDetector.Runtime;

namespace WealksPlayground.Systems.ObjectDetector.Samples {
    /// <summary>Detects the objects of the floor with the four strategies of the module.</summary>
    public class ObjectDetectorOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 15;

        // Editor variables
        [SerializeField]
        private DetectableObject[] detectables;
        [SerializeField]
        private LayerMask detectMask;
        [SerializeField]
        private Camera viewCamera;
        [SerializeField]
        private Transform observer;
        [SerializeField]
        private GameObject observerZone;
        [SerializeField]
        private GameObject crosshair;
        [SerializeField]
        private float radius;
        [SerializeField]
        private float fieldOfView;
        [SerializeField]
        private float maxHeightDifference;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;
        [SerializeField]
        private Button cameraButton;
        [SerializeField]
        private Button cursorButton;
        [SerializeField]
        private Button orientationButton;
        [SerializeField]
        private Button positionButton;
        [SerializeField]
        private Button singleHitButton;
        [SerializeField]
        private Color labelColor;
        [SerializeField]
        private Color selectedLabelColor;
        [SerializeField]
        private Color disabledLabelColor;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private Framework.ObjectDetector<DetectableObject> detector;
        private Quaternion cameraRotation;
        private string strategyName;
        private bool isSingleHit = true;
        private bool isUpdating = true;

        #region Unity methods
        private void OnEnable() {
            foreach (var detectable in detectables)
                detectable.Notified += Log;
        }

        private void Start() {
            cameraRotation = viewCamera.transform.rotation;
            UseCamera();
        }

        private void Update() {
            TurnObserver();
            if (isUpdating)
                detector.UpdateDetection();

            stateText.text = $"Strategy: {strategyName}\nSingle hit: {isSingleHit}\nUpdating: {isUpdating}\nDetected objects: {detector.DetectedObjects.Count}";
        }

        private void OnDisable() {
            foreach (var detectable in detectables)
                detectable.Notified -= Log;
        }
        #endregion

        #region Public methods
        public void UseCamera() {
            SetStrategy(new CameraStrategy(viewCamera, detectMask, singleHit: isSingleHit), nameof(CameraStrategy));
        }

        public void UseCursor() {
            SetStrategy(new CursorStrategy(new MouseCursor(), viewCamera, detectMask, isSingleHit), nameof(CursorStrategy));
        }

        public void UseOrientation() {
            SetStrategy(new ObjectOrientationStrategy(observer, detectMask, radius, fieldOfView, radius, maxHeightDifference), nameof(ObjectOrientationStrategy));
        }

        public void UsePosition() {
            SetStrategy(new ObjectPositionStrategy(observer, detectMask, radius, radius, maxHeightDifference), nameof(ObjectPositionStrategy));
        }

        // Only the strategies that cast a ray have this option.
        public void ToggleSingleHit() {
            isSingleHit = !isSingleHit;
            if (strategyName == nameof(CameraStrategy))
                UseCamera();
            else if (strategyName == nameof(CursorStrategy))
                UseCursor();
        }

        public void ToggleHalfOfTheObjects() {
            for (var i = 0; i < detectables.Length; i += 2)
                detectables[i].CanBeDetected = !detectables[i].CanBeDetected;
            Log($"CanBeDetected of half of them  →  {detectables[0].CanBeDetected}");
        }

        public void ToggleUpdate() {
            isUpdating = !isUpdating;
        }

        public void ForceAll() {
            isUpdating = false;
            detector.SetDetectedObjects(detectables);
        }

        public void ClearDetection() {
            isUpdating = false;
            detector.ClearDetection();
        }
        #endregion

        #region Private methods
        private void SetStrategy(IDetectionStrategy strategy, string newStrategyName) {
            detector?.ClearDetection();
            detector = new Framework.ObjectDetector<DetectableObject>(strategy);
            strategyName = newStrategyName;
            isUpdating = true;
            crosshair.SetActive(newStrategyName == nameof(CameraStrategy));
            observerZone.SetActive(newStrategyName == nameof(ObjectOrientationStrategy) || newStrategyName == nameof(ObjectPositionStrategy));
            ShowButtons();
        }

        private void ShowButtons() {
            // The strategy buttons have the red sprite as the disabled one, so the active strategy is red.
            SetButton(cameraButton, strategyName != nameof(CameraStrategy), selectedLabelColor);
            SetButton(cursorButton, strategyName != nameof(CursorStrategy), selectedLabelColor);
            SetButton(orientationButton, strategyName != nameof(ObjectOrientationStrategy), selectedLabelColor);
            SetButton(positionButton, strategyName != nameof(ObjectPositionStrategy), selectedLabelColor);
            SetButton(singleHitButton, strategyName == nameof(CameraStrategy) || strategyName == nameof(CursorStrategy), disabledLabelColor);
        }

        private void SetButton(Button button, bool isInteractable, Color notInteractableColor) {
            button.interactable = isInteractable;
            button.GetComponentInChildren<TMP_Text>().color = isInteractable ? labelColor : notInteractableColor;
        }

        // A and D turn the camera with its strategy and the turret with the others.
        private void TurnObserver() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var turn = keyboard.dKey.value - keyboard.aKey.value;
            if (strategyName != nameof(CameraStrategy)) {
                viewCamera.transform.rotation = cameraRotation;
                observer.Rotate(0f, turn * 90f * Time.deltaTime, 0f);
                return;
            }

            viewCamera.transform.Rotate(0f, turn * 10f * Time.deltaTime, 0f, Space.World);
        }

        private void Log(string message) {
            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
