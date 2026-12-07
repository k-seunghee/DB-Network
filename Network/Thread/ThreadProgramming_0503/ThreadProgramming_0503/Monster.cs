using System;
using System.Threading;

namespace ThreadProgramming_0503
{
    class Monster
    {
        public string name { get; }    // 몬스터 이름
        public string weapon { get; }  // 무기 이름
        public float delay { get; }    // 공격 재사용 시간

        Thread thread;

        public Monster(string name, string weapon, float delay)
        {
            this.name = name;
            this.weapon = weapon;
            this.delay = delay;
        }

        // 클래스 안에서는 굳이 파라미터를 넘기거나 변환하거나 할 일이 없음 => 객체 지향 스타일
        public void StartThread()
        {
            thread = new Thread(Run);
            thread.Start();
        }

        private void Run()
        {
            Start();    // 유니티의 Start 함수와 비슷하게 실행...

            while (true)
            {
                Update();   // 유니티의 Update 함수를 멀티 쓰레드로 비슷하게 실행... => 유니티는 멀티 쓰레드가 아님
            }
        }

        private void Start()
        {
            Console.WriteLine("===== Start =====");
            Console.WriteLine("이름 : " + name);
        }

        private void Update()
        {
            Console.WriteLine("===== Update =====");
            Console.WriteLine("이름 : {0}, 무기 : {1}, 공속 : {2}", name, weapon, delay);
            Thread.Sleep((int)(delay * 1000));
        }
    }
}
