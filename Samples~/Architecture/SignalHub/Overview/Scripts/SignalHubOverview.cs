using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WealksPlayground.Architecture.SignalHub.Runtime.Entities;
using Framework = WealksPlayground.Architecture.SignalHub.Runtime;

namespace WealksPlayground.Architecture.SignalHub.Samples {
    /// <summary>Calls every operation of the hub with a normal signal and with one that notifies new subscribers at once.</summary>
    public class SignalHubOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 18;

        private static readonly Signal[] Signals = {
            new Signal(typeof(SignalHubOverview), "DoorOpened", false),
            new Signal(typeof(SignalHubOverview), "PowerOn", true)
        };

        // Editor variables
        [SerializeField]
        private SignalLamp lampA;
        [SerializeField]
        private SignalLamp lampB;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private int flashesA;
        private int flashesB;

        #region Unity methods
        private void Start() {
            RefreshState();
        }

        private void OnDestroy() {
            Framework.SignalHub.Clear();
        }
        #endregion

        #region Public methods
        public void Register(int signal) {
            Log($"TryRegister({Signals[signal].Event})", Framework.SignalHub.TryRegister(Signals[signal]));
        }

        public void Unregister(int signal) {
            Log($"TryUnregister({Signals[signal].Event})", Framework.SignalHub.TryUnregister(Signals[signal]));
        }

        public void SubscribeLampA(int signal) {
            Subscribe(signal, FlashLampA, "A");
        }

        public void SubscribeLampB(int signal) {
            Subscribe(signal, FlashLampB, "B");
        }

        public void UnsubscribeLampA(int signal) {
            Unsubscribe(signal, FlashLampA, "A");
        }

        public void UnsubscribeLampB(int signal) {
            Unsubscribe(signal, FlashLampB, "B");
        }

        public void Notify(int signal) {
            Log($"TryNotify({Signals[signal].Event})", Framework.SignalHub.TryNotify(Signals[signal]));
        }

        public void ClearAll() {
            Framework.SignalHub.Clear();
            Log("Clear()");
        }
        #endregion

        #region Private methods
        private void Subscribe(int signal, Action callback, string lampName) {
            Log($"TrySubscribe({Signals[signal].Event}, {lampName})", Framework.SignalHub.TrySubscribe(Signals[signal], callback));
        }

        private void Unsubscribe(int signal, Action callback, string lampName) {
            Log($"TryUnsubscribe({Signals[signal].Event}, {lampName})", Framework.SignalHub.TryUnsubscribe(Signals[signal], callback));
        }

        private void FlashLampA() {
            flashesA++;
            lampA.Flash();
            RefreshState();
        }

        private void FlashLampB() {
            flashesB++;
            lampB.Flash();
            RefreshState();
        }

        private void RefreshState() {
            stateText.text = $"Lamp A notified: {flashesA}\nLamp B notified: {flashesB}";
        }

        private void Log(string call, bool isSuccessful) {
            Log($"{call}  →  {isSuccessful}");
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
