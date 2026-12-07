using System;
using System.Threading;

namespace ThreadProgramming_0503
{
    // 파라미터(Parameter) : 매개변수
    class Program
    {
        // 객체 지향은 클래스 안에 모든 기능을 집어넣고, 내가 필요한 모든 기능이 들어있는 클래스를 가지고 객체를 만들어서, 객체를 사용하라는 것이 객체 지향 프로그래밍 스타일임.
      
        /* 객체 지향 스타일이 아님
        static void Attack(object param)   // object는 모든 형식을 받을 수 있음
        {
            Monster monster = (Monster)param;

            while (true)
            {
                Console.WriteLine("이름 : {0}, 무기 : {1}, 공속 : {2} ", monster.name, monster.weapon, monster.delay);

                // 공속만큼 딜레이 줌 => 1초당 1000
                Thread.Sleep((int)(monster.delay * 1000));
            }
        }
        */

        static void Main(string[] args)
        {
            /**********************************************************************************************************************************
            //Thread thread = new Thread(Run);
            //thread.Start();

            ParameterizedThreadStart start = new ParameterizedThreadStart(Attack);
            Thread thread1 = new Thread(start);
            Thread thread2 = new Thread(start);
            
            thread1.Start(100);     // Start에 의해서 Attack이 동작을 실행하고,100이 Attack 함수에 들어간다. => 우리가 파라미터 값을 통해서 함수 동작에 관여할 수 있다.
            thread2.Start(1000);    // 같은 Start를 가지고 thread를 여러개 만들고, 다른 값을 집어넣어가며 재활용 할 수 있다.
            **********************************************************************************************************************************/

            Monster[] monsters = { new Monster("전사", "대검", 3.0f),
                                   new Monster("궁수", "장궁", 0.5f) };

            // [ 객체 지향 스타일 고려 X ]
            //ParameterizedThreadStart start = new ParameterizedThreadStart(Attack);
            //Thread mon1Thread = new Thread(start);
            //Thread mon2Thread = new Thread(start);

            //mon1Thread.Start(monsters[0]);
            //mon2Thread.Start(monsters[1]);

            // [ 객체 지향 스타일 고려 O ]
            for(int i = 0; i < monsters.Length; i++)
            {
                // 멀티쓰레드 ... ※유니티는 멀티 쓰레드가 아님! -> 언리얼은 멀티 쓰레드
                monsters[i].StartThread();
            }
        }
    }
}
// 예제는 예제일 뿐, 유니티에서 서버쪽 아니면 Thread를 쓸 일이 없음
