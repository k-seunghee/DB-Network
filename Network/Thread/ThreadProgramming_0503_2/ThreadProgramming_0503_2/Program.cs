using System;
using System.Threading;

namespace ThreadProgramming_0503_2
{
    class Program
    {
        static void Run()
        {
            while (true)
            {
                Console.Write(". ");
                Thread.Sleep(1000);
            }
        }

        static void Main(string[] args)
        {
            // 백그라운드 프로세스(background process) : 사용자 간섭 없이 (화면에) 보이지 않는 뒷편에서 실행 중인 컴퓨터 프로세스
            
            // 기본 쓰레드 동작
            Thread thread = new Thread(Run);

            thread.IsBackground = true; // Main이 종료되면서 쓰레드도 종료
            // IsBackground = Main 뒤에 BackGround가 있음. Main이 죽을 때, 뒤에 있는 것도 죽게.

            thread.Start();

            Console.WriteLine("===== 끝 =====");
        }
    }
}
