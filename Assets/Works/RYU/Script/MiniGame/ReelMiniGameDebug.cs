using System.Text;
using TMPro;
using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame
{
    public class ReelMiniGameDebug : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private TextMeshProUGUI debugText;

        private readonly StringBuilder _sb = new();

        private void Update()
        {
            if (!miniGame.IsPlaying)
            {
                debugText.SetText("");
                return;
            }

            _sb.Clear();
            _sb.Append($"[{miniGame.Rod.DisplayName}] 게이지: {miniGame.Gauge:F1} / {miniGame.GaugeMax}");
            foreach (ReferencePoint r in miniGame.Board.References)
            {
                _sb.Append($"\n기준선 {r.Position:F2}:");
                foreach (ReelLane lane in miniGame.Board.Lanes)
                {
                    ReelBand band = lane.BandAt(r.Position, miniGame.Board.Loop);
                    _sb.Append($" {lane.Direction}={(band == null ? "-" : band.Color.ToString())}");
                }
            }
            debugText.SetText(_sb);
        }
    }
}
