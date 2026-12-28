using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Architecture.ServiceFactory.Runtime;

namespace WealksPlayground.Architecture.ServiceFactory.Samples {
    /// <summary>Calls every operation of the factory with two services.</summary>
    public class ServiceFactoryOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 16;

        // Editor variables
        [SerializeField]
        private LampService lampA;
        [SerializeField]
        private LampService lampB;
        [SerializeField]
        private GameObject[] coins;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();

        #region Unity methods
        private void Update() {
            var hasLamp = Framework.ServiceFactory.TryGet<ILampService>(out var lamp);
            var hasCounter = Framework.ServiceFactory.TryGet<ICounterService>(out var counter);
            for (var i = 0; i < coins.Length; i++)
                coins[i].SetActive(hasCounter && i < counter.Count);

            stateText.text = $"ILampService: {(hasLamp ? (ReferenceEquals(lamp, lampA) ? "lamp A" : "lamp B") : "not registered")}\n" +
                $"ICounterService: {(hasCounter ? $"count {counter.Count}" : "not registered")}";
        }

        private void OnDestroy() {
            Framework.ServiceFactory.Clear();
        }
        #endregion

        #region Public methods
        public void RegisterLampA() {
            Log("TryRegister(lampA)", Framework.ServiceFactory.TryRegister<ILampService>(lampA));
        }

        public void RegisterLampB() {
            Log("TryRegister(lampB)", Framework.ServiceFactory.TryRegister<ILampService>(lampB));
        }

        public void ToggleLamp() {
            var isFound = Framework.ServiceFactory.TryGet<ILampService>(out var lamp);
            if (isFound)
                lamp.Toggle();
            Log("TryGet<ILampService>(out lamp)", isFound);
        }

        // It only removes the service when lamp A is the registered one.
        public void UnregisterLampA() {
            Log("TryUnregister(lampA)", Framework.ServiceFactory.TryUnregister<ILampService>(lampA));
        }

        public void UnregisterAnyLamp() {
            Log("TryUnregister<ILampService>()", Framework.ServiceFactory.TryUnregister<ILampService>());
        }

        public void RegisterCounter() {
            Log("TryRegister(counter)", Framework.ServiceFactory.TryRegister<ICounterService>(new CounterService()));
        }

        public void AddToCounter() {
            var isFound = Framework.ServiceFactory.TryGet<ICounterService>(out var counter);
            if (isFound)
                counter.Add();
            Log("TryGet<ICounterService>(out counter)", isFound);
        }

        public void UnregisterCounter() {
            Log("TryUnregister<ICounterService>()", Framework.ServiceFactory.TryUnregister<ICounterService>());
        }

        public void ClearAll() {
            Framework.ServiceFactory.Clear();
            Log("Clear()", true);
        }
        #endregion

        #region Private methods
        private void Log(string call, bool isSuccessful) {
            messages.Enqueue($"{call}  →  {isSuccessful}");
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
