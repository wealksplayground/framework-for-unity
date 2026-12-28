using System.Collections.Generic;
using TMPro;
using UnityEngine;
using WealksPlayground.Architecture.Blackboard.Runtime.POCOs;
using Framework = WealksPlayground.Architecture.Blackboard.Runtime;

namespace WealksPlayground.Architecture.Blackboard.Samples {
    /// <summary>Calls every operation of the blackboard with three keys of different types.</summary>
    public class BlackboardOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 14;

        // The key is the instance: two keys of the same type address different entries.
        private static readonly BlackboardKey<int> CoinsKey = new BlackboardKey<int>();
        private static readonly BlackboardKey<string> NoteKey = new BlackboardKey<string>();
        private static readonly BlackboardKey<Vector3> DestinationKey = new BlackboardKey<Vector3>();

        // Editor variables
        [SerializeField]
        private GameObject[] coins;
        [SerializeField]
        private TMP_Text noteText;
        [SerializeField]
        private Transform drone;
        [SerializeField]
        private Transform[] destinations;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private Vector3 dronePosition;
        private int nextDestination;

        #region Unity methods
        private void Start() {
            dronePosition = drone.position;
        }

        private void Update() {
            var hasCoins = Framework.Blackboard.TryGet(CoinsKey, out var amount);
            var hasNote = Framework.Blackboard.TryGet(NoteKey, out var note);
            var hasDestination = Framework.Blackboard.TryGet(DestinationKey, out var destination);

            for (var i = 0; i < coins.Length; i++)
                coins[i].SetActive(i < amount);
            noteText.text = note;
            drone.position = Vector3.MoveTowards(drone.position, hasDestination ? destination : dronePosition, 4f * Time.deltaTime);

            stateText.text = $"Coins: {(hasCoins ? amount : "empty")}\n" +
                $"Note: {(hasNote ? note : "empty")}\n" +
                $"Destination: {(hasDestination ? destination : "empty")}";
        }

        private void OnDestroy() {
            Framework.Blackboard.Clear();
        }
        #endregion

        #region Public methods
        public void AddCoins() {
            Log("TryAdd(CoinsKey, 1)", Framework.Blackboard.TryAdd(CoinsKey, 1));
        }

        public void SetCoins() {
            Framework.Blackboard.TryGet(CoinsKey, out var amount);
            amount = amount % coins.Length + 1;
            Log($"TrySet(CoinsKey, {amount})", Framework.Blackboard.TrySet(CoinsKey, amount));
        }

        public void GetCoins() {
            var isFound = Framework.Blackboard.TryGet(CoinsKey, out var amount);
            Log($"TryGet(CoinsKey, out {amount})", isFound);
        }

        public void RemoveCoins() {
            Log("TryRemove(CoinsKey)", Framework.Blackboard.TryRemove(CoinsKey));
        }

        public void AddNote() {
            Log("TryAdd(NoteKey, \"Hello\")", Framework.Blackboard.TryAdd(NoteKey, "Hello"));
        }

        public void SetNote() {
            Log("TrySet(NoteKey, \"Goodbye\")", Framework.Blackboard.TrySet(NoteKey, "Goodbye"));
        }

        public void GetNote() {
            var isFound = Framework.Blackboard.TryGet(NoteKey, out var note);
            Log($"TryGet(NoteKey, out {note ?? "null"})", isFound);
        }

        public void RemoveNote() {
            Log("TryRemove(NoteKey)", Framework.Blackboard.TryRemove(NoteKey));
        }

        public void AddDestination() {
            var destination = GetNextDestination();
            Log($"TryAdd(DestinationKey, {destination})", Framework.Blackboard.TryAdd(DestinationKey, destination));
        }

        public void SetDestination() {
            var destination = GetNextDestination();
            Log($"TrySet(DestinationKey, {destination})", Framework.Blackboard.TrySet(DestinationKey, destination));
        }

        public void GetDestination() {
            var isFound = Framework.Blackboard.TryGet(DestinationKey, out var destination);
            Log($"TryGet(DestinationKey, out {destination})", isFound);
        }

        public void RemoveDestination() {
            Log("TryRemove(DestinationKey)", Framework.Blackboard.TryRemove(DestinationKey));
        }

        public void ClearAll() {
            Framework.Blackboard.Clear();
            Log("Clear()", true);
        }
        #endregion

        #region Private methods
        private Vector3 GetNextDestination() {
            nextDestination = (nextDestination + 1) % destinations.Length;
            return destinations[nextDestination].position;
        }

        private void Log(string call, bool isSuccessful) {
            messages.Enqueue($"{call}  →  {isSuccessful}");
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
