using System.Threading;

namespace ThreadProgramming_0508
{
    class MyTask2
    {
        private Thread thread;
        private int sum = 0;

        // 대기 동기화 ... 객체
        private EventWaitHandle waitHandle;

        public MyTask2()
        {
            waitHandle = new EventWaitHandle(false, EventResetMode.AutoReset);

            // true  : 작업 완료 상태로 시작 -> 작업이 완료가 된 상태에서 시작하기 때문에, 기다리자마자 작업 완료가 됨 = 결과가 제대로 나오지 않음
            // false : 작업 완료가 아닌 상태로 시작 -> 작업이 아직 완료되지 않은 상태로 시작하기 때문에 Wait에서 작업이 끝날 때까지 기다림

            // AutoReset   : 자동 리셋
            // ManualReset : 수동 리셋
        }

        public void StartThread()
        {
            thread = new Thread(SumFunc);
            thread.Start();
        }

        // 첫번째 순서
        private void SumFunc()
        {
            /* 1에서 100까지 출력
            for (int i = 1; i <= 100; i++)
            {
                // 1에서 100까지만 출력할 때
                sum += i;
            }
            waitHandle.Set();   
            // 기다리는 거 끝 => 필요 동작이 완료되었음을 알려주는 기능
            // Set을 해주지 않으면 작업이 끝난지 모르고 계속 커서가 껌뻑이면서 동작을 함 => 아무것도 출력하진 않음
            // => Wait를 했기 때문에 기다리는 중
            */

            for(int j = 1; j <= 10000; j++)
            {
                sum += j;

                // i는 1에서 1000까지 합을 구하는데, 100단위마다 끝났다고 알려줌
                if (j % 100 == 0)
                {
                    waitHandle.Set();     // 필요 동작이 완료되었음을 알려주는 기능 = 대기 풀림
                    Thread.Sleep(1000);   // 작업이 완료되었을 때 약간의 시간을 줌 => 작업 완료 후 할 일이 있기 때문에
                                          // 작업 완료 후 처리를 위한 시간 할당 ... 여분의 시간을 안주면 작업 완료 후에 처리할 일을 수행하다가 뒤섞이면서 다음의 일을 못하는 경우가 생김
                }
            }
        }


        // 대기(동기화) 함수
        public void Wait()
        {
            // 대기 동기화 객체로... 대기하기
            waitHandle.WaitOne();   // 한 차례 기다림 
                                    // 완료가 될 때까지 대기 => waitHandle이 Set될 때까지(for문이 끝나서 합이 끝날 때까지)
        
            // 대기 완료 클리어 => 다시 대기
            //waitHandle.Reset();   => 수동일 때 사용, 자동일 때는 알아서 Wait 함
        }


        // 두번째 순서
        public int Sum { get { return sum; } }
    }
}
