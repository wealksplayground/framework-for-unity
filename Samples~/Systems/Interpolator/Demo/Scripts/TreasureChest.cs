using UnityEngine;
using UnityEngine.EventSystems;
using WealksPlayground.Systems.Interpolator.Runtime.Configurations;
using WealksPlayground.Systems.Interpolator.Runtime.Enums;
using Framework = WealksPlayground.Systems.Interpolator.Runtime;

namespace WealksPlayground.Systems.Interpolator.Samples {
    /// <summary>Chest that opens with a bounce and shows its treasure. Another click closes it.</summary>
    public class TreasureChest : MonoBehaviour, IPointerClickHandler {
        private const string LID_KEY = "Lid";
        private const string TREASURE_KEY = "Treasure";
        private const string LIGHT_KEY = "Light";

        // Editor variables
        [SerializeField]
        private Transform lid;
        [SerializeField]
        private float openAngle;
        [SerializeField]
        private float duration;
        [SerializeField]
        private AnimationCurve lidCurve;
        [SerializeField]
        private AnimationCurve treasureCurve;
        [SerializeField]
        private Transform treasure;
        [SerializeField]
        private Vector3 shownTreasurePosition;
        [SerializeField]
        private Light glow;
        [SerializeField]
        private float glowIntensity;

        // Private variables
        private readonly Framework.Interpolator interpolator = new Framework.Interpolator();
        private Vector3 hiddenTreasurePosition;
        private float lidAngle;
        private bool isOpen;
        private bool isMoving;

        #region Unity methods
        private void Awake() {
            hiddenTreasurePosition = treasure.localPosition;
        }

        private void Update() {
            interpolator.Update(Time.deltaTime);
            treasure.Rotate(0f, 60f * Time.deltaTime, 0f);
        }
        #endregion

        #region Public methods
        public void OnPointerClick(PointerEventData eventData) {
            if (isMoving)
                return;

            isMoving = true;
            isOpen = !isOpen;

            interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, lidAngle, isOpen ? openAngle : 0f,
                new InterpolationConfiguration<float> { Key = LID_KEY, OnInterpolation = SetLidAngle, OnComplete = () => isMoving = false },
                new TimeInterpolationConfiguration { Duration = duration, Curve = lidCurve, ClampCurveResult = !isOpen });

            interpolator.TryAddLerp(InterpolationTimeType.DeltaTime, treasure.localPosition, isOpen ? shownTreasurePosition : hiddenTreasurePosition,
                new InterpolationConfiguration<Vector3> { Key = TREASURE_KEY, OnInterpolation = position => treasure.localPosition = position },
                new TimeInterpolationConfiguration { Duration = isOpen ? duration : duration * 0.5f, Curve = treasureCurve });

            interpolator.TryAddMoveTowards(InterpolationTimeType.DeltaTime, glow.intensity, isOpen ? glowIntensity : 0f,
                new InterpolationConfiguration<float> { Key = LIGHT_KEY, OnInterpolation = intensity => glow.intensity = intensity },
                new SpeedInterpolationConfiguration { Speed = 2f * glowIntensity / duration });
        }
        #endregion

        #region Private methods
        private void SetLidAngle(float angle) {
            lidAngle = angle;
            lid.localRotation = Quaternion.Euler(angle, 0f, 0f);
        }
        #endregion
    }
}
