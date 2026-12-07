using System;
using System.Threading;

// ★ 멀티 스레드를 통한 병렬 처리는 게임 서버의 성능과 안정성을 향상시키는 핵심 요소임
namespace ThreadProgramming_0422
{
    // Thread : 프로그램의 동작 흐름 => 쓰레드는 한국어로 '실타래'라는 의미를 갖고 있음.
    // 싱글 스레드 프로그래밍 : 하나의 프로세스에서 오직 하나의 스레드로만 실행
    // 멀티 스레드 프로그래밍 : CPU의 최대 활용을 위해 프로그램의 둘 이상을 동시에 실행하는 기술

    class Program
    {
        static void MyFunc()
        {
            while (true)
            {
                Console.Write("*");
                Thread.Sleep(1000); // MyFunc의 흐름을 0.1초 쉬게 함.
            }
        }

        static void MyFunc2()
        {
            while (true)
            {
                Console.Write("#");
                Thread.Sleep(1000);
            }
        }

        static void Main(string[] args)
        {
            //MyFunc();   // .은 나오지 않고, 별만 나옴

            #region 쓰레드(Thread) 만들기
            #region 개별 쓰레드로 쓰레드 여러개 만들기
            /*
            // 방법 1 ( 정석 )
            //ThreadStart startFunc = new ThreadStart(MyFunc);    // 동시에 돌아갈 함수를 넣어줌
            //Thread thread = new Thread(startFunc);

            // 방법 2
            //Thread thread = new Thread(new ThreadStart(MyFunc));

            // 방법 3
            Thread thread = new Thread(MyFunc);     // 흐름 1 생성
            Thread thread2 = new Thread(MyFunc2);   // 흐름 2 생성

            // 흐름 시작하기 => 이를 주석 처리하면, 흐름을 위해 위에서 준비를 해도 흐름이 시작이 안됨.
            thread.Start();
            thread2.Start();
            */
            #endregion

            #region 쓰레드 배열로 쓰레드 여러개 만들기
            Thread[] threads = { new Thread(MyFunc), new Thread(MyFunc2) };
            
            // 방법 1
            //for(int i = 0; i < threads.Length; i++)
            //{
            //    threads[i].Start();
            //}

            // 방법 2
            foreach (Thread t in threads)
            {
                t.Start();
            }

            #endregion
            #endregion

            while (true)
            {
                Console.Write(".");
                Thread.Sleep(1000); // Main의 흐름을 1초 쉬게 함.
            }
        }

        // MyFunc, MyFunc2, Main이 똑같이 쉬니깐 차례대로 번갈아 나와야 할 것 같지만, 그렇지 않다.
        // => Thread가 자기 멋대로 돌아가기 때무에, 우리가 예상하는 거와 다르게 동작할 수 있다는 의미
        // 각각의 흐름이 컴퓨터에 있는 내부 상황에 따라서 흐름이 제각각임. => 쓰레드가 여러개 일때는, 내부 상황에 따라 바뀜

        // ※ 멀티 쓰레드에서 각 쓰레드 간에 동작 순서/시간을 우리가 정확하게 예측할 수 없음. => 대충 예상은 가능하나, 정확한 예측은 불가능함. 
        //   => 따라서 프로그램의 난이도 ↑ 
        //   -> 예를 들어, 점프 공격에 순서( 점프(1회) => 찌르기(1회) )가 존재하는 점프 공격을 만든다고 할 때,
        //      점프 쓰레드, 공격 쓰레드로 만들었을 때, 이 순서를 100% 보장할 수 없음. (물론, 이렇게 만들진 않지만, 예를 들어 설명하는 것)
        //      이 순서를 보장하려면, 다른 프로그램이 들어가야 하고, 순서 맞추는 것도 일임.
        //      멀티 쓰레드 프로그래밍은 순서가 100%가 아니기 때문에, 순서를 맞추기 위해서는 엄청 힘듦. => 게임이랑 안 맞는 것 같은데 어디에 쓰는지? => 게임 서버에 사용됨.
        
        // 서버는 여러 게임(여러 사람)이 동시에 돌아갈 수 있어야 함(멀티) => 쓰레드가 이점을 가짐
        
        // 유니티는 클라이언트임
        // 유니티를 통해서 서버에 접속해야 함
        // 유니티는 멀티쓰레드가 아님! => 물론, 서버 기능으로 만들 수 있지만, 기본적으로 서버가 아님.
        // 멀티라는 것은 서버쪽에 맞는 것이니깐, 유니티는 멀티쓰레드가 아님 
        // 유니티는 싱글쓰레드 => 물론, 멀티쓰레드로 기능을 추가할 순 있지만, 기본적인 유니티는 멀티가 아님

        // 멀티 : 제각각 여러 군데에서 알아서 돌아가는 것
        // 싱글 : 하나의 프로그램에서 돌아가는 것
        
        // 유니티에 멀티스레드, 싱글스레드

    }

    // Main으로 들어와서 Thread라는 별도의 흐름을 만듦
    // 별도로 돌린 함수를 start에 집어넣고, startFunc로 쓰레드를 만들고, 동작을 위해서 Start를 해줌 (정석 방법 사용했을 때)
    // thread.Start()를 통해 흐름을 하나 더 만들어서 해당 함수를 동작하는 흐름을 만듦. => 얜 얘대로 알아서 돌아가는 것
    // Main의 while은 얘대로 알아서 돌아감
    // Main은 Main대로, MyFunc은 MyFunc대로 돌아가는 것 => 개별 흐름이 생긴다.
    // 1개 프로그램(Task) 안에 흐름(Thread)이 3개(Main, MyFunc, MyFunc2) => Multi-Thread


    // CPU에 있는 Thread ≠ 소프트웨어에서의 Thread
    // 내부적으로는 연관이 있지만, 직접적으로는 연관이 없음
}
