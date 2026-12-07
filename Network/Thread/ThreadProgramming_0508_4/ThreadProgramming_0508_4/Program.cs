using System;
using System.Threading;

namespace ThreadProgramming_0508_4
{
    class Program
    {
        // 쓰레드 함수
        static void Run()
        {
            Console.WriteLine("====== 쓰레드 시작 ======");
            // 무한 루프
            while (true)
            {
                Console.Write(".");
                Thread.Sleep(10);
            }
        
            Console.WriteLine("====== 쓰레드 종료 ======");
        }

        static void Main(string[] args)
        {
            Thread thread = new Thread(Run);
            thread.Start();

            Console.WriteLine("쓰레드를 종료하라면 엔터를 입력해야 함");

            // 키보드 엔터 입력 대기
            Console.ReadLine();

            // 쓰레드 강제 중단
            thread.Abort();

            Console.WriteLine("쓰레드 강제 중단됨... Main도 종료");
        
            // 쓰레드는 while부터 시작해서 while에서 나오면서 종료되는 것이 정상임
            // 그러나 강제 종료를 해도 while 뒤에 '쓰레드 종료' 문구가 나오지 않음
        
            // 강제 종료 = 시작을 해서 쓰레드가 돌고 있는 중간에 중단하는 거임 -> 따라서 while뒤에 코드들이 실행되지 않음
            // 컴퓨터로 따지면 컴퓨터 종료 절차대로 시스템 종료를 하는 것이 아니라, 본체의 전원 버튼을 끄는 것과 마찬가지
            
            // 강제 종료는 강제가 붙은 것 만큼 좋은게 아님! => 정상적인 절차가 아님!
        }
    }
}

// 컴퓨터로 게임을 하면서 동영상을 보면 동작이 늦어지는 경우가 있음
// 쓰레드도 어느 한 쪽이 너무 열심히 돌아가다 보면 다른 한 쪽에 지장이 생길 수 있음
// => 강사님의 경우 엔터를 3번정도 쳐야지 엔터가 들어감 => Sleep을 하여 쉬는 틈을 주고, 쉬는 틈에 엔터를 침