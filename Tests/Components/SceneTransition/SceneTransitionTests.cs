using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using WealksPlayground.Components.SceneTransition.Runtime;
using Framework = WealksPlayground.Components.SceneTransition.Runtime;

namespace WealksPlayground.Components.SceneTransition.Tests {
    public class SceneTransitionTests {
        // Private variables
        private Framework.SceneTransition sceneTransition;
        private List<string> failedScenes;

        [SetUp]
        public void SetUp() {
            SceneManagerAPI.overrideAPI = new MissingSceneManagerAPI();
            failedScenes = new List<string>();
            sceneTransition = new Framework.SceneTransition();
            sceneTransition.OnTransitionFailed += failedScenes.Add;
        }

        [TearDown]
        public void TearDown() {
            SceneManagerAPI.overrideAPI = null;
        }

        [Test]
        public void LoadAdditiveSceneAsync_WhenItFailsDuringATransition_KeepsTheTransitionBusy() {
            var started = 0;
            sceneTransition.OnTransitionStarted += () => started++;
            sceneTransition.LoadSceneAsync("first", new PendingTransition());

            sceneTransition.LoadAdditiveSceneAsync("additive");
            sceneTransition.LoadSceneAsync("second", new PendingTransition());

            Assert.That(failedScenes, Is.EqualTo(new[] { "additive" }));
            Assert.That(started, Is.EqualTo(1));
        }

        [Test]
        public void LoadSceneAsync_AfterATransitionedLoadFails_AcceptsAnotherLoad() {
            var transition = new PendingTransition();
            sceneTransition.LoadSceneAsync("first", transition);
            transition.EndShow();
            transition.EndHide();

            sceneTransition.LoadSceneAsync("second");

            Assert.That(failedScenes, Is.EqualTo(new[] { "first", "second" }));
        }

        // Every scene is missing from the Scene List, which is when Unity returns null.
        private class MissingSceneManagerAPI : SceneManagerAPI {
            protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) => null;
        }

        private class PendingTransition : ISceneTransition {
            public Action EndShow { get; private set; }
            public Action EndHide { get; private set; }

            public void ShowTransition(Action onShowTransitionEnded) => EndShow = onShowTransitionEnded;
            public void HideTransition(Action onHideTransitionEnded) => EndHide = onHideTransitionEnded;
        }
    }
}
