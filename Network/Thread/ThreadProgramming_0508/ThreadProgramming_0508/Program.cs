using System;

namespace ThreadProgramming_0508
{
    class Program
    {
        static void Main(string[] args)
        {
            #region 종료 대기 : Join
            /*
            MyTask myTask = new MyTask();
            myTask.StartThread();

            // 작업 완료 대기
            myTask.Join();

            // 작업 결과 출력
            Console.WriteLine("1부터 200까지의 합 : {0}", myTask.Sum);
            */
            #endregion

            #region 순서 대기 : WaitOne, Set, Reset
            // 순서를 맞춘다 = 순서를 기다리는 것 = 동기를 맞춘다 = 첫번째가 동작 중이면 두번째는 동작이 끝날 때까지 대기, 첫번째가 동작 완료가 되면 두번째가 동작을 하고 첫번째는 동작 대기...
            MyTask2 myTask2 = new MyTask2();
            myTask2.StartThread();

            /* 1에서 100까지의 합
            // 작업이 완료될 때 끼지 대기
            myTask2.Wait(); // 대기를 안하면 합이 0으로 나옴

            // 작업 결과 출력
            Console.WriteLine("1에서 100까지의 합 : {0}", myTask2.Sum);
            */

            //* 1에서 1000까지 100단위로 결과 출력
            while (true)
            {
                // 작업이 완료될 때 끼지 대기
                myTask2.Wait(); // 대기를 안하면 합이 0으로 나옴

                // 작업 결과 출력
                Console.WriteLine("합 : {0}", myTask2.Sum);
            }
            //*/
            #endregion
        
            // Wait는 중간 완료도 꺼낼 수 있지만, Join은 중간 완료를 못함
        }
    }
}
