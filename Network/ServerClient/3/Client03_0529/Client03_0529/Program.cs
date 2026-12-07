using System;
using System.Net;
using System.Net.Sockets;

namespace Client03_0529
{
    class Program
    {
        static void Main(string[] args)
        {
            string ip = "127.0.0.1";    // 서버 IP 주소
            int port = 6000;            // 서버 프로그램 포트

            while (true)
            {
                // 데이터 전송
                Console.WriteLine("UDP 클라이언트가 데이터를 전송함");
                UdpClient udpClient = new UdpClient();

                byte[] sendBuffer = { 10, 20, 30, 40 };
                udpClient.Send(sendBuffer, sendBuffer.Length, ip, port);
            
                // 데이터 수신
                // 클라이언트 기준 리모트 = 서버
                IPEndPoint remote = new IPEndPoint(IPAddress.Any, port);
                byte[] recvBuffer = udpClient.Receive(ref remote);

                // 수신된 데이터 출력
                Console.WriteLine("리모트 서버 주소 : " + remote.ToString());
                Console.WriteLine("서버가 보낸 데이터 길이 : " + recvBuffer.Length);

                for (int i = 0; i < recvBuffer.Length; i++)
                {
                    Console.Write($"{recvBuffer[i]} ");
                }
                Console.WriteLine();

                // 엔터로 전송 일시 중지
                Console.ReadLine();
            }
        }
    }
}

// TCP는 여러 개의 클라이언트를 제대로 전송&수신하지 못했음.
// TCP는 Connect를 이용하여 연결선을 만듦
// 그러나 UDP는 연결되는 선 Connect가 없어서, 여러 개의 클라이언트와의 전송&수신 자유로움.

// TCP든 UDP는 byte로 통일해서 보냄
// UDP도 float, int, string를 byte로 변환해서 보내야 햄!
// 패킷은 TCP때 했으니깐 생략 => 스스로 해보기