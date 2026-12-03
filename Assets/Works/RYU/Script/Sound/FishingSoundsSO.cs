using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace Works.RYU.Script.Sound
{
    // 낚시 효과음 모음 (프로토타입 합성음을 WAV로 뽑은 것: Tools/gen_proto_sfx.py)
    [CreateAssetMenu(fileName = "FishingSounds", menuName = "SO/Sound/FishingSounds")]
    public class FishingSoundsSO : ScriptableObject
    {
        [field: SerializeField] public SoundClipSO Ready { get; private set; }      // 차징: 던져도 됨
        [field: SerializeField] public SoundClipSO Cast { get; private set; }       // 휙 + 줄 풀림
        [field: SerializeField] public SoundClipSO Land { get; private set; }       // 풍덩
        [field: SerializeField] public SoundClipSO Bite { get; private set; }       // 입질 쿵
        [field: SerializeField] public SoundClipSO Early { get; private set; }      // 너무 일찍 챔 (빈 바늘)
        [field: SerializeField] public SoundClipSO Hook { get; private set; }       // 챔질 성공 끼익
        [field: SerializeField] public SoundClipSO Yank { get; private set; }       // 끌어올리기 신호
        [field: SerializeField] public SoundClipSO Catch { get; private set; }      // 첨벙 + 띠리링
        [field: SerializeField] public SoundClipSO Lost { get; private set; }       // 놓침
        [field: SerializeField] public SoundClipSO ReelGreen { get; private set; }  // 릴 딱
        [field: SerializeField] public SoundClipSO ReelRed { get; private set; }    // 릴 드득
        [field: SerializeField] public SoundClipSO Drag { get; private set; }       // 빨강으로 감을 때 지이익 (반복)
        [field: SerializeField] public SoundClipSO Water { get; private set; }      // 물소리 (반복)
        [SerializeField] private SoundClipSO[] birds;

        public SoundClipSO RandomBird => birds[Random.Range(0, birds.Length)];
    }
}
