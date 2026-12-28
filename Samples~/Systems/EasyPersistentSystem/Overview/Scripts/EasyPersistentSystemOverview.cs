using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using WealksPlayground.Systems.EasyPersistentSystem.Runtime.POCOs;
using Framework = WealksPlayground.Systems.EasyPersistentSystem.Runtime;

namespace WealksPlayground.Systems.EasyPersistentSystem.Samples {
    /// <summary>Calls every operation of the system with a container that has two keys.</summary>
    public class EasyPersistentSystemOverview : MonoBehaviour {
        private const int MAX_MESSAGES = 14;
        private const string CONTAINER = "Overview";
        private const string COINS_KEY = "Coins";
        private const string CRATE_KEY = "CratePosition";

        // Editor variables
        [SerializeField]
        private GameObject[] coins;
        [SerializeField]
        private Transform crate;
        [SerializeField]
        private float crateArea;
        [SerializeField]
        private TMP_Text stateText;
        [SerializeField]
        private TMP_Text messagesText;

        // Private variables
        private readonly Queue<string> messages = new Queue<string>();
        private Vector3 crateCenter;
        private int amount = 1;

        #region Unity methods
        private void Awake() {
            crateCenter = crate.position;
        }

        private void Update() {
            for (var i = 0; i < coins.Length; i++)
                coins[i].SetActive(i < amount);

            var file = new FileInfo(SavedFiles.GetPath(CONTAINER));
            stateText.text = $"IsInitialized: {Framework.EasyPersistentSystem.IsInitialized}\nCoins: {amount}\n" +
                $"Crate: {crate.position}\nFile: {(file.Exists ? $"{file.Length} bytes" : "none")}";
        }
        #endregion

        #region Public methods
        // Without arguments it uses JSON and its own folder inside persistentDataPath.
        public void Initialize() {
            Framework.EasyPersistentSystem.Initialize(baseDirectory: SavedFiles.DirectoryPath);
            Log("Initialize()");
        }

        public void ChangeValues() {
            amount = amount % coins.Length + 1;
            crate.position = crateCenter + new Vector3(Random.Range(-crateArea, crateArea), 0f, Random.Range(-crateArea, crateArea));
        }

        public async void SaveCoins() {
            await LogResult("SaveAsync(Coins)", Framework.EasyPersistentSystem.SaveAsync(amount, COINS_KEY, CONTAINER));
        }

        // Both values are published at once: a failure keeps the two previous ones.
        public async void SaveBoth() {
            var entries = new[] { new EpsEntry(COINS_KEY, amount), new EpsEntry(CRATE_KEY, crate.position) };
            await LogResult("SaveBatchAsync(both)", Framework.EasyPersistentSystem.SaveBatchAsync(entries, CONTAINER));
        }

        // A missing key returns the default value, so it is checked first.
        public async void LoadBoth() {
            if (await Framework.EasyPersistentSystem.ExistsAsync(COINS_KEY, CONTAINER))
                amount = await Framework.EasyPersistentSystem.LoadAsync<int>(COINS_KEY, CONTAINER);
            if (await Framework.EasyPersistentSystem.ExistsAsync(CRATE_KEY, CONTAINER)) {
                var position = await Framework.EasyPersistentSystem.LoadAsync<Vector3>(CRATE_KEY, CONTAINER);
                if (crate != null)
                    crate.position = position;
            }

            Log($"LoadAsync  →  {amount} coins");
        }

        public async void CheckCoins() {
            await LogResult("ExistsAsync(Coins)", Framework.EasyPersistentSystem.ExistsAsync(COINS_KEY, CONTAINER));
        }

        public async void DeleteCoins() {
            await LogResult("DeleteAsync(Coins)", Framework.EasyPersistentSystem.DeleteAsync(COINS_KEY, CONTAINER));
        }

        // Deletes the file with all its keys. The next save creates it again.
        public async void DeleteContainer() {
            await LogResult("DeleteContainerAsync", Framework.EasyPersistentSystem.DeleteContainerAsync(CONTAINER));
        }

        public async void ListKeys() {
            var keys = await Framework.EasyPersistentSystem.GetKeysAsync(CONTAINER);
            Log($"GetKeysAsync  →  {string.Join(", ", keys)}");
        }

        public async void Compact() {
            await LogResult("CompactAsync", Framework.EasyPersistentSystem.CompactAsync(CONTAINER));
        }

        public async void CompactAll() {
            await LogResult("CompactAllAsync", Framework.EasyPersistentSystem.CompactAllAsync());
        }

        // The files of another day can also be deleted, but only after initializing the system.
        public async void DeleteSampleFiles() {
            if (!Framework.EasyPersistentSystem.IsInitialized)
                Initialize();
            await SavedFiles.DeleteAsync(CONTAINER);
            Log("Sample files deleted");
        }
        #endregion

        #region Private methods
        private async Task LogResult(string call, Task<bool> operation) {
            Log($"{call}  →  {await operation}");
        }

        private void Log(string message) {
            // The scene may have been closed while the file was being written.
            if (this == null)
                return;

            messages.Enqueue(message);
            if (messages.Count > MAX_MESSAGES)
                messages.Dequeue();
            messagesText.text = string.Join("\n", messages);
        }
        #endregion
    }
}
