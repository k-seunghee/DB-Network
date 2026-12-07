namespace ThreadProgramming_0508_2
{
    class Program
    {
        static void Main(string[] args)
        {
            MyWaitSync myWaitSync = new MyWaitSync();

            // 플레이어와 펫의 객체를 생성
            Player player = new Player(myWaitSync);
            Pet    pet    = new Pet(myWaitSync);

            // 플레이어와 펫의 쓰레드 시작
            player.StartThread();
            pet.StartThread();

            // 플레이어가 이동할 때까지 펫은 대기 => 플레이어와 펫은 같은 wait를 갖고 주고 받아야함.
            
        }
    }
}
