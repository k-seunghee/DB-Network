using System;
using System.Net;
using System.Net.Sockets;

namespace Server02_0522
{
    class Program
    {
        static void Main(string[] args)
        {
            IPAddress ip = IPAddress.Any;
            int port = 5000;

            TcpListener listener = new TcpListener(ip, port);
            listener.Start();

            Console.WriteLine("===== TCP 서버를 시작함 =====");

            while (true)
            {
                // 접속 수락 : 반복 => 데이터 통신과 동시에 반복이 실행되어야 함. => 쓰레드 ※ 쓰레드는 네트워크 통신에서 필수적으로 중요함.
                TcpClient client = listener.AcceptTcpClient();         // 서버에서 받아서 안쪽에 생성
                Console.WriteLine("===== 클라이언트가 접속함 =====");    // 접속은 한번만 함.
            
                // 클라이언트 객체를 쓰레드로 동작
                ClientThread clientThread = new ClientThread(client);
                clientThread.StartThread();
            }
        }
    }
}
