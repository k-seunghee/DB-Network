using System;
using System.Threading;

namespace ThreadProgramming_0424_2
{
    class Program
    {
        static void Main(string[] args)
        {
            #region 쓰레드 여러개 생성 및 시작
            #region [ 방법 1 ]
            //MyClass myClass1 = new MyClass(1, "MyClass ▶ 첫번째 객체", 1000);
            //MyClass myClass2 = new MyClass(2, "MyClass ▶ 두번째 객체", 100);    

            //myClass1.Start();
            //myClass2.Start();
            #endregion

            #region [ 방법 2 ] 배열 사용
            /*
            int n = 10; // main 외 추가 생성 흐름 갯수

            // Thread 배열
            MyClass[] myClasses = new MyClass[n];
            
            // Thread 배열 값 초기화 및 시작
            for(int i = 0; i < myClasses.Length; i++)
            {
                myClasses[i] = new MyClass(i + 1, "MyClass", 1000);
                myClasses[i].Start();
            }
            */
            #endregion

            //Console.WriteLine("================= Main 시작 =================");
            //for(int i = 0; i < 10; i++)
            //{
            //    Console.WriteLine("Main");
            //    Thread.Sleep(100);
            //}
            //Console.WriteLine("================= Main 종료 =================");

            // 총 흐름 갯수 : n + 1(main)
            #endregion

            // 몇개까지 동작 시킬 수 있는지는 CPU의 성능 문제임 => 쓰레드 갯수와 관련
            // 게임 서버에 따로따로 돌아가는 게임 수(유저 수) = 쓰레드 갯수
            // 서버에서 돌릴 수 있는 게임 수도 제한 됨.
            // 서버는 메모리도 많은 성능이 필요하지만, 몇개의 게임을 돌릴 수 있냐는 결국엔, 서버가 가지고 있는 CPU 성능 문제!
            // 더 많은 게임을 돌리기 위해서는 서버 CPU의 성능이 매우 좋아야 함.


            // ※ 게임서버 성능 : CPU에 크게 좌우
            // 1) 게임 서버 성능 향상 : 고성능 서버 CPU를 사용 => 서버용 CPU는 따로 있음
            // 2) 게임 서버 분산 : (1) 한국 서버, (2) 미국 서버 ... 지역 서버
            // => 쓰레드는 무조건 많이 만들 수 없음.


            // 유니티 등의 클라이언트에서 쓰레드가 필요한 경우
            // 1) 자동 저장 기능 : 게임 플레이 중간에 주기적으로 게임 데이터를 저장 => 무조건 필요한 건 아님! 
                    //while (true)
                    //{
                        // 게임 캐릭터 이동 중
                    //    Console.Write("플레이어 이동 => ");

                        // 자동 저장하기
                        //Console.WriteLine("자동 저장 시작");
                        //Thread.Sleep(1000); // 게임데이터 자동 저장 소요 시간
                        //Console.WriteLine("자동 저장 종료");
                        // 자동 저장 시작할 때, 플레이어 이동도 불가능하게 됨
                        // 따라서, 자동 저장의 경우는 따로 흐름을 만들면 좋음
                    //}
                    // 따로 흐름을 만들면, 저장이 몇초가 걸리든 캐릭터 이동을 따로 돌아가게 하고, 저장도 따로 돌아가게 하면, 저장에서 얼마나 시간이 걸리든 플레이어의 이동은 동작할 수 있게 됨.
            // 2) 
        }
    }
}
