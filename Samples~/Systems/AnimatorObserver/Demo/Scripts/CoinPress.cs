using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Framework = WealksPlayground.Systems.AnimatorObserver.Runtime;

namespace WealksPlayground.Systems.AnimatorObserver.Samples {
    /// <summary>Makes a coin each time that the animation of the press starts a loop, whatever its speed.</summary>
    public class CoinPress : MonoBehaviour {
        // Editor variables
        [SerializeField]
        private Animator press;
        [SerializeField]
        private GameObject coinPrefab;
        [SerializeField]
        private Transform mold;
        [SerializeField]
        private Transform beltEnd;
        [SerializeField]
        private float stepDistance;
        [SerializeField]
        private float beltSpeed;
        [SerializeField]
        private TMP_Text coinsText;

        // Private variables
        private readonly List<Transform> coins = new List<Transform>();
        private Framework.AnimatorObserver observer;
        private int madeCoins;
        private float pendingDistance;

        #region Unity methods
        private void Awake() {
            observer = new Framework.AnimatorObserver(press);
        }

        private void OnEnable() {
            observer.OnAnimationLoopStarted += OnPressLoop;
        }

        private void Start() {
            observer.Start();
        }

        private void Update() {
            observer.Update();
            MoveBelt();
        }

        private void OnDisable() {
            observer.OnAnimationLoopStarted -= OnPressLoop;
        }
        #endregion

        #region Public methods
        public void SetSpeed(float speed) {
            press.speed = speed;
        }
        #endregion

        #region Private methods
        // The belt only moves between two stamps, when the press is up.
        private void OnPressLoop(int layer, AnimatorStateInfo state, int loopCount) {
            coins.Add(Instantiate(coinPrefab, mold.position, mold.rotation, transform).transform);
            madeCoins++;
            pendingDistance += stepDistance;
            coinsText.text = $"COINS  {madeCoins}";
        }

        private void MoveBelt() {
            var distance = Mathf.Min(pendingDistance, beltSpeed * press.speed * Time.deltaTime);
            pendingDistance -= distance;

            for (var i = coins.Count - 1; i >= 0; i--) {
                coins[i].position += distance * mold.right;
                if (coins[i].position.x < beltEnd.position.x)
                    continue;

                Destroy(coins[i].gameObject);
                coins.RemoveAt(i);
            }
        }
        #endregion
    }
}
