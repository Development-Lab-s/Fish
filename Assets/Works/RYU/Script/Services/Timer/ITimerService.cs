namespace Works.RYU.Script.Services.Timer
{
    public interface ITimerService
    {
        public float SetTimer(float wantTimer);
        public bool IsInTime(float deadLine);
    }
}