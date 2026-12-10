using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Works.RYU.Script.FSM.States
{
    public class IdleState : AbstractGameState
    {
        public IdleState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        private bool _waitRelease;
        private readonly List<RaycastResult> _hits = new();

        public override void Enter()
        {
            _waitRelease = Owner.PlayerInput.IsTouching;
            Owner.Tabs.gameObject.SetActive(true);
        }

        public override void UpdateState()
        {
            Owner.TryPlayBird();

            if (_waitRelease)
            {
                if (!Owner.PlayerInput.IsTouching)
                    _waitRelease = false;
                return;
            }

            if (Owner.PlayerInput.IsTouching)
            {
                if (IsOverUI())
                {
                    _waitRelease = true;
                    return;
                }

                UIManager.Instance.SetnoticeText("");
                StateMachine.ChangeState(State.Aiming);
                
            }
        }

        public override void Exit()
        {
            Owner.Tabs.Open(0);
            Owner.Tabs.gameObject.SetActive(false);
        }

        private bool IsOverUI()
        {
            var pointer = new PointerEventData(EventSystem.current) { position = Pointer.current.position.ReadValue() };
            EventSystem.current.RaycastAll(pointer, _hits);
            return _hits.Count > 0;
        }
    }
}
