using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Framework = WealksPlayground.Systems.EasyPersistentSystem.Runtime;

namespace WealksPlayground.Systems.EasyPersistentSystem.Samples {
    /// <summary>Small level where the save point keeps the position of the player and the collected stars.</summary>
    public class SaveManager : MonoBehaviour {
        private const string CONTAINER = "Demo";
        private const string GAME_KEY = "Game";

        // Editor variables
        [SerializeField]
        private Transform player;
        [SerializeField]
        private Transform savePoint;
        [SerializeField]
        private GameObject[] stars;
        [SerializeField]
        private float speed;
        [SerializeField]
        private float reach;
        [SerializeField]
        private Vector2 limits;
        [SerializeField]
        private TMP_Text starsText;
        [SerializeField]
        private TMP_Text statusText;

        // Private variables
        private SavedGame game = new SavedGame();
        private Vector3 initialPosition;
        private bool isLoaded;
        private bool isOnSavePoint;

        #region Unity methods
        private void Start() {
            initialPosition = player.position;
            if (!Framework.EasyPersistentSystem.IsInitialized)
                Framework.EasyPersistentSystem.Initialize(baseDirectory: SavedFiles.DirectoryPath);
            Load();
        }

        private void Update() {
            if (!isLoaded)
                return;

            MovePlayer();
            CollectStars();
            CheckSavePoint();
        }
        #endregion

        #region Public methods
        // Same as closing the game and opening it again: only what was saved comes back.
        public async void Load() {
            isLoaded = false;
            var savedGame = await Framework.EasyPersistentSystem.LoadAsync<SavedGame>(GAME_KEY, CONTAINER);
            if (this != null)
                StartGame(savedGame);
        }

        // The container only has this game, so it is deleted whole. A game with several slots would have one for each.
        public async void DeleteSavedGame() {
            var isDeleted = await Framework.EasyPersistentSystem.DeleteContainerAsync(CONTAINER);
            if (this != null)
                statusText.text = isDeleted ? "Saved game deleted" : "There is no saved game";
        }

        public async void DeleteSampleFiles() {
            await SavedFiles.DeleteAsync(CONTAINER);
            if (this != null)
                statusText.text = "Sample files deleted";
        }
        #endregion

        #region Private methods
        private void StartGame(SavedGame savedGame) {
            game = savedGame ?? new SavedGame();
            player.position = savedGame != null ? savedGame.PlayerPosition : initialPosition;
            statusText.text = savedGame != null ? "Game loaded" : "New game";
            // The player may appear on the save point, which only saves when someone steps on it.
            isOnSavePoint = IsNear(savePoint);
            isLoaded = true;
        }

        private void MovePlayer() {
            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            var direction = new Vector3(keyboard.dKey.value - keyboard.aKey.value, 0f, keyboard.wKey.value - keyboard.sKey.value);
            var position = player.position + speed * Time.deltaTime * Vector3.ClampMagnitude(direction, 1f);
            position.x = Mathf.Clamp(position.x, -limits.x, limits.x);
            position.z = Mathf.Clamp(position.z, -limits.y, limits.y);
            player.position = position;
        }

        private void CollectStars() {
            foreach (var star in stars) {
                if (!game.CollectedStars.Contains(star.name) && IsNear(star.transform))
                    game.CollectedStars.Add(star.name);
                star.SetActive(!game.CollectedStars.Contains(star.name));
            }

            starsText.text = $"STARS  {game.CollectedStars.Count} / {stars.Length}";
        }

        private void CheckSavePoint() {
            var wasOnSavePoint = isOnSavePoint;
            isOnSavePoint = IsNear(savePoint);
            if (isOnSavePoint && !wasOnSavePoint)
                Save();
        }

        private async void Save() {
            game.PlayerPosition = player.position;
            var isSaved = await Framework.EasyPersistentSystem.SaveAsync(game, GAME_KEY, CONTAINER);
            if (this != null)
                statusText.text = isSaved ? "Game saved" : "The game could not be saved";
        }

        private bool IsNear(Transform target) {
            var offset = target.position - player.position;
            offset.y = 0f;
            return offset.sqrMagnitude <= reach * reach;
        }
        #endregion
    }
}
