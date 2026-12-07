using System;
using System.Threading;

namespace ThreadProgramming_0508
{
    class MyTask
    {
        private Thread thread;
        private Thread thread2;
        private int sum = 0;
        private int sum2 = 0;

        // 쓰레드 시작 함수
        public void StartThread()
        {
            thread = new Thread(SumFunc);
            thread2 = new Thread(SumFunc2);
            thread.Start();
            thread2.Start();
        }

        // 쓰레드 함수
        public void SumFunc()
        {
            Console.WriteLine("쓰레드로 작업을 시작");

            for (int i = 1; i <= 100; i++)
            {
                sum += i;
                Console.Write(".");

                Thread.Sleep(100);
            }

            Console.WriteLine();
            Console.WriteLine("쓰레드가 종료됨");
        }

        // 쓰레드 함수2
        public void SumFunc2()
        {
            Console.WriteLine("쓰레드로 작업을 시작");

            for (int i = 101; i <= 200; i++)
            {
                sum2 += i;
                Console.Write("☆");

                Thread.Sleep(100);
            }

            Console.WriteLine();
            Console.WriteLine("쓰레드가 종료됨");
        }

        // 쓰레드 종료 대기 
        public void Join()
        {   // 쓰레드가 바로 끝나면 올바른 Sum을 출력하지 못함
            thread.Join();
            thread2.Join();
        }

        public int Sum { get { return sum + sum2; } }
    }
}
