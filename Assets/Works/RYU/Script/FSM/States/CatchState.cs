using DevLib.ServiceLocator;
using UnityEngine;
using Works.BK._00_Script.SO;
using Works.RYU.Script.EventChannel.SO;
using Works.RYU.Script.Services.GoldService;
using Works.RYU.Script.Services.Timer;

namespace Works.RYU.Script.FSM.States
{
    // 잡은 물고기 화면을 띄우고, 확인 버튼이 눌리면 Idle로 (임시: 판매/도감은 나중에)
    public class CatchState : AbstractGameState
    {
        private static readonly long[] CatchPattern = { 40, 40, 40, 40, 160 };   // 두두-둥
        private readonly long[] _flapPattern = new long[5];                       // 물고기 퍼덕임 (매번 랜덤)

        private ITimerService _timer;
        private float _enterTime;
        private float _nextFlap;
        private FishDataSO _data;
        private CaughtFish _fish;

        public CatchState(StateMachine stateMachine, FishingController owner) : base(stateMachine, owner)
        {
        }

        public override void Enter()
        {
            _timer ??= ServiceLocator.Get<ITimerService>();
            _enterTime = Time.time;
            _nextFlap = _timer.SetTimer(Random.Range(0.35f, 0.6f));

            Owner.ConfirmEvent.OnEventRaised += HandleConfirm;
            Owner.SellEvent.OnEventRaised += HandleSell;
            Vibration.VibratePattern(CatchPattern);
            Owner.PlaySfx(Owner.Sounds.Catch);
            Owner.CatchEvent.Raise();

            _data = Owner.Stage.Current.spawnTable.Pick();
            _fish = _data.Catch();
            CaughtFish best = Owner.Stage.Save.BestOf(_data.id);
            bool isNew = best == null;
            bool isRecord = !isNew && _fish.size > best.size;
            Owner.Stage.Save.AddCatch(_fish);
            Owner.FishCaughtEvent.Raise(new CatchResult(_data, _fish, isNew, isRecord));
        }

        private void HandleConfirm() => StateMachine.ChangeState(State.Idle);

        private void HandleSell()
        {
            PlayerSaveSO save = Owner.Stage.Save;
            int price = _data.PriceOf(_fish.size);
            save.caughtFish.Remove(_fish);
            ServiceLocator.Get<IGoldService>().AddGold(price);
            save.sellMoney += price;
            save.Save();
            UIManager.Instance.SetnoticeText(string.Format(UIManager.Instance.Config.soldFormat, price));
            StateMachine.ChangeState(State.Idle);
        }

        public override void UpdateState()
        {
            if (_timer.IsInTime(_nextFlap)) return;

            _flapPattern[0] = Random.Range(15, 41);
            _flapPattern[1] = Random.Range(25, 61);
            _flapPattern[2] = Random.Range(10, 36);
            _flapPattern[3] = Random.Range(30, 71);
            _flapPattern[4] = Random.Range(8, 26);
            Vibration.VibratePattern(_flapPattern);

            // 처음 4초는 자주 퍼덕이고, 그 뒤엔 가끔
            bool fresh = Time.time - _enterTime < 4f;
            _nextFlap = _timer.SetTimer(fresh ? Random.Range(0.35f, 0.6f) : Random.Range(2.2f, 3.2f));
        }

        public override void Exit()
        {
            Owner.ConfirmEvent.OnEventRaised -= HandleConfirm;
            Owner.SellEvent.OnEventRaised -= HandleSell;
        }
    }
}
