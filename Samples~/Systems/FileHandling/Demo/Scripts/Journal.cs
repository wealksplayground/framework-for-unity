using System.IO;
using TMPro;
using UnityEngine;
using WealksPlayground.Systems.FileHandling.Runtime;
using WealksPlayground.Systems.FileHandling.Runtime.Enums;

namespace WealksPlayground.Systems.FileHandling.Samples {
    /// <summary>Notebook of the player. Each day is a file that is still there the next time.</summary>
    public class Journal : MonoBehaviour {
        private const string SAMPLE = "Journal";

        // Editor variables
        [SerializeField]
        private FileHandlingType fileHandlingType;
        [SerializeField]
        private TMP_InputField pageField;
        [SerializeField]
        private TMP_Text dayText;
        [SerializeField]
        private TMP_Text statusText;
        [SerializeField]
        private int days;

        // Private variables
        private FileHandler fileHandler;
        private int day = 1;

        #region Unity methods
        private void Start() {
            if (FileHandlerFactory.TryCreate(fileHandlingType, out fileHandler))
                OpenDay();
        }
        #endregion

        #region Public methods
        public void GoToPreviousDay() {
            day = Mathf.Max(1, day - 1);
            OpenDay();
        }

        public void GoToNextDay() {
            day = Mathf.Min(days, day + 1);
            OpenDay();
        }

        public async void Save() {
            var isSaved = await fileHandler.WriteFileAsync(GetPath(day), pageField.text);
            if (this != null)
                statusText.text = isSaved ? "Saved" : "The page could not be saved";
        }

        public void TearPage() {
            fileHandler.DeleteFile(GetPath(day));
            OpenDay();
        }

        public void DeleteSampleFiles() {
            SavedFiles.Delete(SAMPLE);
            OpenDay();
            statusText.text = "Sample files deleted";
        }
        #endregion

        #region Private methods
        private async void OpenDay() {
            var openedDay = day;
            var path = GetPath(openedDay);
            var page = fileHandler.FileExists(path) ? await fileHandler.ReadFileAsync(path) : string.Empty;
            // Another day may have been opened while this one was being read.
            if (this == null || openedDay != day)
                return;

            pageField.text = page;
            dayText.text = $"DAY {day}";
            statusText.text = string.IsNullOrEmpty(page) ? "Blank page" : "Written page";
        }

        private static string GetPath(int day) {
            return Path.Combine(SavedFiles.GetDirectoryPath(SAMPLE), $"Day {day}");
        }
        #endregion
    }
}
