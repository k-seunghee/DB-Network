using System;
using System.Threading;

namespace ThreadProgramming_0508_2
{
    class Player
    {
        Thread thread;
        MyWaitSync myWaitSync;

        public Player(MyWaitSync myWaitSync)
        {
            this.myWaitSync = myWaitSync;
        }

        public void StartThread()
        {
            thread = new Thread(Update);
            thread.Start();
        }

        private void Update()
        {
            int i = 0;

            while (true)
            {
                string pos = "A";

                // 플레이어 이동
                Console.WriteLine("Player : {0}", i);

                // 이동 위치 저장
                myWaitSync.AddPosition("A" + i);    // 큐에 집어 넣음

                // 이동 알림
                myWaitSync.Set();

                if(i % 1 == 0)
                {
                    Thread.Sleep(1000);   // 플레이어의 이동 속도를 강제로 낮춤
                }

                i++;

            }
        }

    }
}
