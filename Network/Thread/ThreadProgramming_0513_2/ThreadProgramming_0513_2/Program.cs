using System;
using System.Threading;

namespace ThreadProgramming_0513_2
{
    // BeingInvoke = Invoke를 쓰레드처럼 돌리는 것

    class MyTask
    {
        public MyTask() { }
        
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Run");
                Thread.Sleep(1000);
            }
        }
    }

    class Program
    {
        delegate void RunFunc();

        static void Main(string[] args)
        {
            MyTask task = new MyTask();
            RunFunc runFunc = new RunFunc(task.Run);

            // 델리게이트에 있는 함수를 직접 호출 → 쓰레드가 아님
            //runFunc();

            // 델리게이트에 있는 함수를 인보크로 호출 = 위와 같음 → 쓰레드가 아님
            //runFunc.Invoke();

            // Main함수에서의 반복은 출력되지 않음 => 델리게이트는 쓰레드가 아니라, 함수 대신에 실행시키는 것.

            //-------------------------------------------------------------------------------------------------

            // 델리게이트에 있는 함수를 쓰레드처럼 이용함
            runFunc.BeginInvoke(null, null);

            // Run반복과 Main반복이 둘 다 반복함. => 쓰레드처럼 동시에 돌아가게 하는 인보크임

            //-------------------------------------------------------------------------------------------------


            while (true)
            {
                Console.WriteLine("Main");
                Thread.Sleep(1000);
            }
        }
    }
}
