using System;
using UnityEngine;

namespace Works.SUH._Scripts.Rod
{
    public sealed class RodAnimator
    {
        private const float FadeTime = 0.12f;

        private static readonly int[] PoseHashes = CreateHashes();

        private readonly Animator _animator;

        public RodAnimator(Animator animator) => _animator = animator;

        public void Play(RodPose pose) => _animator.CrossFadeInFixedTime(PoseHashes[(int)pose], FadeTime);

        private static int[] CreateHashes()
        {
            string[] names = Enum.GetNames(typeof(RodPose));
            int[] hashes = new int[names.Length];
            for (int i = 0; i < names.Length; i++)
                hashes[i] = Animator.StringToHash(names[i]);
            return hashes;
        }
    }
}
