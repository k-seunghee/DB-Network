using System.Threading;

namespace ThreadProgramming_0508_3
{
    class MyTask
    {
        Thread thread;
        bool pollingFlag = false;   // false는 합 완료 안됨, true는 합이 완료 됨
        
        int sum = 0;

        public void StartThread()
        {
            thread = new Thread(SumFunc);
            thread.Start();
        }

        private void SumFunc()
        {
            /*
            for(int i = 1; i <= 1000; i++)
            {
                sum += i;
            }

            // pollingFlag가 true가 될 때까지 조사
            pollingFlag = true;
            */

            for (int i = 1; i <= 1000; i++)
            {
                sum += i;

                if (i % 100 == 0)
                {
                    pollingFlag = true;
                    Thread.Sleep(100);  // 결과값을 가져갈 시간을 줌 => 안그러면 작업 후 처리를 하다가 꼬이면서 아무것도 출력하지 않게 됨
                }
            }
        }
        
        // true인지를 주기적으로 확인해야 함
        public bool Polling
        {
            get { return pollingFlag; } 
        }

        public int Sum
        {
            get { return sum; }
        }

        public void ResetPolling()
        {
            pollingFlag = false;
        }
    }
}
