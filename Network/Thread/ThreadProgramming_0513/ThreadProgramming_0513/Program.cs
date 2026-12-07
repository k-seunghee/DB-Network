using System;
using System.Threading;

namespace ThreadProgramming_0513
{
    class Program
    {
        // Thread Lock : 2개 이상의 쓰레드가 동작할 때.. 한쪽 쓰레드가 다른쪽 쓰레드와 동시 동작하지 않도록 실행을 잠금
        // 서로서로가 동작 중일 때, 다른 쓰레드가 끼어드는 것을 방지하기 위해서 Lock을 사용
        // Thread의 wait는 객체를 이용함, Lock도 객체를 이용하여 자물쇠 역할을 하도록 함.
        // Lock을 하는 객체는 따로 정해져 있지 않음. => 원하는 객체를 아무거나 넣어서 잠금하면 되는데, 모든 변수 형의 부모인 object를 사용하면 편함.
        // <=> wait는 객체가 정해져 있음

        // lockObj는 Thread Lock을 위한 임의의 객체
        static object lockObj = null;

        // 힐러와 딜러가 번갈아가며 스킬을 사용하는 게임이 있다고 친다.
        // 힐러는 1초 동안 힐을 하고, 힐이 끝나면 딜러가 0.5초 동안 공격을 한다. 공격 중에는 힐러가 힐을 줄 수 없다.

        static void Healing()
        {
            //lock(lockObj) // lock을 while문 밖으로 빼면, 치료쪽에서만 반복되기 때문에, 딜러쪽에서 잠금을 할 기회가 없어짐 => 공격을 할 기회가 없어짐
            //{             //잠그는 거랑 잠금 해제를 위치를 잘 따져야 함 !
            while (true)
            {
                lock (lockObj)  // 잠금
                {
                    Console.WriteLine("-----치료 반복 시작-----");
                    Thread.Sleep(1000);
                    Console.WriteLine("-----치료 반복 종료-----");
                }   
            }   // 잠금 해제
            //}
        }

        static void Dealing() 
        {
            while (true)
            {
                lock (lockObj)  // 잠금
                {
                    Console.WriteLine("-----공격 반복 시작-----");
                    Thread.Sleep(500);
                    Console.WriteLine("-----공격 반복 종료-----");
                }
            }   // 잠금 해제
        }

        static void Main(string[] args)
        {
            lockObj = new object(); // Lock 객체 생성하기

            Thread heal = new Thread(Healing);
            Thread deal = new Thread(Dealing);
            
            heal.Start();
            deal.Start();

            
        }
    }
}