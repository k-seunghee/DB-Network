using System;
using System.Threading;

namespace ThreadProgramming_0424
{
    class Program
    {
        static void MyThread()
        {
            Console.WriteLine("Thread 동작 시작"); // 한번만 동작
            // Start쓰레드에서 이 함수에 흐름이 생겼다는 의미
            
            //while (true)  // 반복해서 동작
            for(int i = 1; i <= 10; i++)
            {
                Console.WriteLine("Thread...반복횟수 {0}", i);
                Thread.Sleep(1000);
                // 쓰레드에 반드시 Sleep이 필요한 건 아님
                // 단지, 너무 빨라서 보기 힘들기 때문에 Sleep을 썼었던 것.
            }

            Console.WriteLine("Thread 동작 종료");
            // 모든 for문 / while문을 마치고 흐름이 끊김. => while이 무한 반복이라면, 흐름이 안끊김
        }

        static void Main(string[] args)
        {
            // [1] static 함수 ... 쓰레드
            Thread myThread = new Thread(MyThread);
            myThread.Start();

            Console.WriteLine("=== Main 반복문 시작 ===");
            //while (true)
            for(int i = 1; i <= 5; i++)
            {
                //Console.WriteLine("Main...반복횟수 {0}", i);
                Thread.Sleep(1000);
            }
            Console.WriteLine("=== Main 반복문 종료 ===");

            // Main이 먼저 종료해도, Thread는 계속 진행됨.
            // 이 프로그램 안에는 흐름이 2개라는 의미

            // 전체 종료 : 모든 흐름이 끝나면...
        }
    }
}
