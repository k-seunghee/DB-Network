using System.Collections.Generic;
using System.Threading;

namespace ThreadProgramming_0508_2
{
    // 대기 싱크(동기화)
    class MyWaitSync
    {
        private EventWaitHandle waitHandle;
        private Queue<string> queue;

        public MyWaitSync() 
        { 
            // 작업이 끝나지 않은 상태로 시작하고, 수동으로 완료 클리어를 해줌
            waitHandle = new EventWaitHandle(false, EventResetMode.ManualReset);

            queue = new Queue<string>();
        }

        // 이동 완료.. 알림 
        public void Set()
        {
            // 완료 신호(Signal)
            waitHandle.Set();
        }

        // 이동 완료.. 대기
        public void Wait()
        {
            waitHandle.WaitOne();
        }

        // 완료를 클리어
        public void Reset()
        {
            waitHandle.Reset();
        }

        // 플레이어의 이동 좌표를 큐에 저장
        public void AddPosition(string point)   // 실제 좌표로 X => 연습일 뿐이니 string으로
        {
            queue.Enqueue(point);
        }

        // 플레이어의 이동 좌표에 따라 펫이 이동하면서 큐에서 꺼내옴
        public string GetPosition()
        {
            return queue.Dequeue();
        }

        // 큐에 데이터 갯수 구하기
        public int GetCount()
        {
            return queue.Count;
        }
    }
}

// 큐를 톡해서 이동 위치를 공유
// 출력과 다르게, 플레이어가 멈춰야지만 펫이 플레이어를 따라가는 것이 아님!!!
// Wait를 이용하여 동기화
// 플레이어와 펫간의 이동 속도가 다를 경우엔, 이동에 폭도 차이가 생김 => 이동 위치를 큐를 이용해서 저장해서 넘겨라 ( 양쪽이 번갈아가면서 실행할 수 없으니깐 )
// 양쪽에 순서를 맞추는 것은 굉장히 중요함! 양쪽에 순서가 다르면 데이터를 저장하는 것 또한 매우 중요
// 유니티는 쓰레드 형식이 아님! 이것은 그냥 예제일 뿐임