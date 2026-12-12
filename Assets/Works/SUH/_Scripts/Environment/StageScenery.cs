using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Works.BK._00_Script.SO;
using Works.RYU.Script.Stage;

namespace Works.SUH._Scripts.Environment
{
    public sealed class StageScenery : MonoBehaviour
    {
        [SerializeField] private StageApplier applier;
        [SerializeField] private string[] maps;

        private readonly HashSet<string> _loading = new();

        private StageDataSO _shown;
        private string _map;

        private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;

        private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void LateUpdate()
        {
            StageDataSO current = applier.Current;
            if (current == _shown) return;
            _shown = current;
            _map = maps[Array.IndexOf(applier.Stages, current)];
            Show();
        }

        private void Show()
        {
            foreach (string map in maps)
            {
                Scene scene = SceneManager.GetSceneByName(map);
                if (map != _map && scene.isLoaded)
                    SceneManager.UnloadSceneAsync(scene);
            }

            if (SceneManager.GetSceneByName(_map).isLoaded || !_loading.Add(_map)) return;
            SceneManager.LoadSceneAsync(_map, LoadSceneMode.Additive);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _loading.Remove(scene.name);
            if (scene.name != _map && Array.IndexOf(maps, scene.name) >= 0)
                SceneManager.UnloadSceneAsync(scene);
        }
    }
}
