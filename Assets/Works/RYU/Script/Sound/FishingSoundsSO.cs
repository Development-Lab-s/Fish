using DevLib.SoundSystem.Runtime;
using UnityEngine;

namespace Works.RYU.Script.Sound
{
    [CreateAssetMenu(fileName = "FishingSounds", menuName = "SO/Sound/FishingSounds")]
    public class FishingSoundsSO : ScriptableObject
    {
        [field: SerializeField] public SoundClipSO Ready { get; private set; }     
        [field: SerializeField] public SoundClipSO Cast { get; private set; }       
        [field: SerializeField] public SoundClipSO Land { get; private set; }       
        [field: SerializeField] public SoundClipSO Bite { get; private set; }      
        [field: SerializeField] public SoundClipSO Early { get; private set; }     
        [field: SerializeField] public SoundClipSO Hook { get; private set; }      
        [field: SerializeField] public SoundClipSO Yank { get; private set; }       
        [field: SerializeField] public SoundClipSO Catch { get; private set; }      
        [field: SerializeField] public SoundClipSO Lost { get; private set; }       
        [field: SerializeField] public SoundClipSO ReelGreen { get; private set; } 
        [field: SerializeField] public SoundClipSO ReelRed { get; private set; }   
        [field: SerializeField] public SoundClipSO Drag { get; private set; }      
        [field: SerializeField] public SoundClipSO Water { get; private set; }    
        [SerializeField] private SoundClipSO[] birds;

        public SoundClipSO RandomBird => birds[Random.Range(0, birds.Length)];
    }
}
