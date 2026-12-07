using System;
using System.Net;
using System.Net.Sockets;

namespace Server03_0529
{
    class Program
    {
        static void Main(string[] args)
        {
            // UDP(User Datagram Protocol) 서버
            int port = 6000;
            UdpClient udpServer = new UdpClient(port);

            Console.WriteLine("UDP 서버가 시작되었습니다");

            #region Accept와 Stream을 가져오는 것 없이 바로 데이터를 수신
            // UDP는 경로가 없기 때문에 Accept를 안함.
            // Stream은 한줄로 줄줄줄 보내는 것. 이 또한 미리 지정된 경로가 없기 때문에 할 필요가 없음
            #endregion

            while (true)
            {
                Console.WriteLine("데이터 수신 시작");

                // 서버... 데이터 수신하기
                IPAddress ip = IPAddress.Any;
                // 서버 기준 리모트 - 클라이언트
                IPEndPoint remoteEP = new IPEndPoint(ip, 0);    // 0이라는 건 아무나 6000번으로 들어와라

                byte[] recvBuffer = udpServer.Receive(ref remoteEP);    // byte[] JcpClient.Receive(ref 클라이언트 IP+포토) => byte는 데이터를 받는 배열

                // 수신된 데이터 출력
                Console.WriteLine("리모트 클라이언트 주소 : " + remoteEP.ToString());
                Console.WriteLine("클라이언트가 보낸 데이터 길이 : " + recvBuffer.Length);

                for (int i = 0; i < recvBuffer.Length; i++)
                {
                    Console.Write($"{recvBuffer[i]} ");
                }
                Console.WriteLine();

                Console.WriteLine("데이터 송신하기");
                udpServer.Send(recvBuffer, recvBuffer.Length, remoteEP);

                Console.WriteLine();
            }
        }
    }
}
