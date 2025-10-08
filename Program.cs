namespace leetcode_2651
{
    internal class Program
    {
        public int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
        {
            // 計算
            int time;
            time = arrivalTime + delayedTime;

            time = time % 24; //當超過 24 會從零開始算

            // 輸出
            return time;
        }
    }
}
