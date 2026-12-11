using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.MiniGame;
using Works.RYU.Script.Stage;

namespace Works.SUH._Scripts.Dev
{
    public sealed class DevUnlock : MonoBehaviour
    {
        [SerializeField] private StageApplier applier;
        [SerializeField] private ReelMiniGame miniGame;

        private void Awake()
        {
            if (!Debug.isDebugBuild) return;

            PlayerSaveSO save = applier.Save;
            save.Load();
            save.openStage = applier.Stages.Length - 1;
            for (int i = 0; i < miniGame.Rods.Length; i++)
                if (!save.ownedRods.Contains(i))
                    save.ownedRods.Add(i);
            save.Save();
        }
    }
}
