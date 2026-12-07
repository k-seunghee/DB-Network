using System;
using System.Threading;

// * [ EventWaitHandle와 다른 점 ]
//  폴링은  우리가 원하는 답이 나올 때까지 반복할 것인가? 
// 이벤트는 우리가 원하는 답이 나올 때까지 기다릴 것인가?
// Event > Polling : Event가 훨씬 좋음
// Polling은 답이 나올 때까지 반복해야 하기 때문에 시간이 많이 소비됨
// Event 방식은 우리가 직접 반복을 할 필요가 없지만, 추가적인 기능(WaitOne, Set, Reset 등)을 공부해야 함

namespace ThreadProgramming_0508_3
{
    class Program
    {
        static void Main(string[] args)
        {
            // 폴링   : 내가 직접 조사하는 방식 => 내가 주기적으로 반복해서 조사를 해야 함
            // 이벤트 : 남이 내게 알려주는 방식

            MyTask myTask = new MyTask();
            myTask.StartThread();

            /*
             while (!myTask.Polling)
                {
                    // 폴링 = 우리가 원하는 답이 나올 때까지 반복해서 조사(체크)
                }
                Console.WriteLine("합 : {0}", myTask.Sum);
             */

            while (true)
            {
                /*                
                while (!myTask.Polling) { }
                Console.WriteLine("합 : {0}", myTask.Sum);
                myTask.ResetPolling();
                */

                while (true)
                {
                    if (myTask.Polling)
                    {
                        Console.WriteLine("합 : {0}", myTask.Sum);
                        myTask.ResetPolling();
                    }
                    else
                    {
                        Thread.Sleep(1);
                    }
                }
            }
        }
    }
}
