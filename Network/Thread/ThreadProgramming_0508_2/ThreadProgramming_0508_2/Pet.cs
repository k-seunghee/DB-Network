using System;
using System.Threading;

namespace ThreadProgramming_0508_2
{
    class Pet
    {
        Thread thread;
        MyWaitSync myWaitSync;

        public Pet(MyWaitSync myWaitSync)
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
            while (true)
            {
                // 플레이어가 이동할 때까지 기다림
                myWaitSync.Wait();

                // 펫 이동 위치
                while (myWaitSync.GetCount() > 0)
                {
                    // 위치를 꺼내옴 삭제
                    string pos = myWaitSync.GetPosition();  // 큐에서 빼면서 따라잡고

                    // 펫 이동
                    Console.WriteLine("Pet : {0}", pos);

                    Thread.Sleep(10);
                }

                // 플레이어 이동 완료 초기화
                myWaitSync.Reset();
            }
        }

    }
}
