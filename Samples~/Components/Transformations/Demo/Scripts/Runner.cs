using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace WealksPlayground.Components.Transformations.Samples {
    /// <summary>Player that crosses the course. The traps and the coins move on their own, without a line of code.</summary>
    public class Runner : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private float speed;
        [SerializeField]
        private float finishDistance;
        [SerializeField]
        private Collider[] traps;
        [SerializeField]
        private Collider[] coins;
        [SerializeField]
        private TMP_Text statusText;

        // Private variables
        private Vector3 startPosition;
        private int attempts = 1;
        private bool isFinished;

        #region Unity methods
        private void Awake() {
            startPosition = transform.position;
        }

        private void Update() {
            Move();
            isFinished = transform.position.x - startPosition.x >= finishDistance;
            statusText.text = isFinished ? "FINISH!" : $"COINS  {CountCoins()} / {coins.Length}     ATTEMPT  {attempts}";
        }

        // The player is the trigger, so the traps keep the exact collider of their model.
        private void OnTriggerEnter(Collider other) {
            if (Array.IndexOf(coins, other) >= 0)
                other.gameObject.SetActive(false);
            else if (Array.IndexOf(traps, other) >= 0)
                Restart();
        }
        #endregion

        #region Private methods
        private void Move() {
            var keyboard = Keyboard.current;
            if (keyboard == null || isFinished)
                return;

            var position = transform.position + (keyboard.dKey.value - keyboard.aKey.value) * speed * Time.deltaTime * Vector3.right;
            position.x = Mathf.Max(position.x, startPosition.x);
            transform.position = position;
        }

        private void Restart() {
            // A trap with several colliders can touch the player with more than one at the same time.
            if (transform.position == startPosition)
                return;

            transform.position = startPosition;
            attempts++;
            foreach (var coin in coins)
                coin.gameObject.SetActive(true);
        }

        private int CountCoins() {
            var count = 0;
            foreach (var coin in coins)
                if (!coin.gameObject.activeSelf)
                    count++;
            return count;
        }
        #endregion
    }
}
