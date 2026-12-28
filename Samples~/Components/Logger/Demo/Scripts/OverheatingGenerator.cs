using TMPro;
using UnityEngine;
using WealksPlayground.Components.Logger.Runtime;

namespace WealksPlayground.Components.Logger.Samples {
    /// <summary>Generator that gets hotter and hotter and writes down what happens to it.</summary>
    public class OverheatingGenerator : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private LoggerComponent loggerComponent;
        [SerializeField]
        private float heatingSpeed;
        [SerializeField]
        private float roomTemperature;
        [SerializeField]
        private float warningTemperature;
        [SerializeField]
        private float maxTemperature;
        [SerializeField]
        private Transform body;
        [SerializeField]
        private Light alarmLight;
        [SerializeField]
        private TMP_Text temperatureText;

        // Private variables
        private float temperature;
        private bool isRunning;
        private bool isWarned;

        #region Unity methods
        private void Start() {
            temperature = roomTemperature;
            StartGenerator();
        }

        private void Update() {
            temperature = Mathf.MoveTowards(temperature, isRunning ? maxTemperature : roomTemperature, heatingSpeed * Time.deltaTime);
            if (isRunning)
                CheckTemperature();

            body.localRotation = Quaternion.Euler(0f, 0f, isRunning ? Mathf.Sin(Time.time * 60f) * temperature / maxTemperature : 0f);
            alarmLight.enabled = isWarned;
            temperatureText.text = isRunning ? $"{temperature:0} °C" : $"{temperature:0} °C  ·  STOPPED";
        }
        #endregion

        #region Public methods
        public void StartGenerator() {
            if (isRunning)
                return;

            isRunning = true;
            isWarned = false;
            loggerComponent.Logger.Information($"Generator started at {temperature:0} °C");
        }

        public void CoolDown() {
            if (!isRunning)
                return;

            temperature = roomTemperature;
            isWarned = false;
            loggerComponent.Logger.Information("The operator cooled the generator down");
        }
        #endregion

        #region Private methods
        private void CheckTemperature() {
            if (!isWarned && temperature >= warningTemperature) {
                isWarned = true;
                loggerComponent.Logger.Warning($"High temperature: {temperature:0} °C");
            }

            if (temperature < maxTemperature)
                return;

            isRunning = false;
            loggerComponent.Logger.Critical("Emergency stop: the generator is too hot");
        }
        #endregion
    }
}
