using System;
using System.Threading;

namespace ThreadProgramming_0424_2
{
    class MyClass
    {
        // 쓰레드도 객체를 활용하는 게 낫다.

        int num;
        string message;
        int sleepTime;

        Thread thread;

        public MyClass(int num, string message, int sleepTime)
        {
            this.num = num;
            this.message = message;
            this.sleepTime = sleepTime;
        }

        // 안에서 모든 것을 해결하기 때문에, 깔끔하게 사용할 수 있다.
        private void MyThread()
        {
            while (true)
            {
                Console.WriteLine($"num : {num} ... message : {message}");
                Thread.Sleep(sleepTime);
            }
        }

        public void Start()
        {
            thread = new Thread(MyThread);
            thread.Start();
        }
    }
}
