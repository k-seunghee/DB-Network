using System;
using System.Net.Sockets;

namespace Client02_0522
{
    class Program
    {
        static void Main(string[] args)
        {
            string ip = "127.0.0.1";    // 로컬컴퓨터 .. 루프백 주소
            int port = 5000;

            TcpClient tcpClient = new TcpClient(ip, port);

            Console.WriteLine("클라이언트가 서버에 접속함");

            while (true)
            {
                #region 문자열 전송
                /*
                // 클라이언트가 서버로 문자열 전송하기
                Console.Write("전송할 문자열 입력 : ");
                string text = Console.ReadLine(); 

                // [ 클라이언트에서 문자열 전송 ] 
                NetworkStream stream = tcpClient.GetStream();

                // 인코딩 : 특정 형식으로 변환, 디코딩 : 변환된 값을 풀어내는 것
                // string ==> UTF8의 바이트 배열로 변환
                byte[] sendBuffer = Encoding.UTF8.GetBytes(text);

                // 네트워크 전송
                stream.Write(sendBuffer, 0, sendBuffer.Length);
                Console.WriteLine("클라이언트가 문자열 전송");
                */
                #endregion

                // [ 서버로 데이터 전송하기 ]
                Console.Write("캐릭터 이름 입력 : ");
                string name = Console.ReadLine();   // (1) 캐릭터 이름

                Console.Write("캐릭터 체력 입력 : ");
                float hp = float.Parse(Console.ReadLine()); // (2) 캐릭터 체력

                // 전송 패킷 만들기 => 패킷 : 네트워크가 전달하는 데이터의 형식화된 블록
                Packet sendPacket = new Packet(name, hp);

                NetworkStream stream = tcpClient.GetStream();

                // 패킷에서 전송 바이트 배열 구하기
                byte[] sendBuffer = sendPacket.GetBytes();

                // 네트워크 전송
                stream.Write(sendBuffer, 0, sendBuffer.Length);

                Console.WriteLine("네트워크 데이터 패킷을 전송함");



                // [ 서버의 데이터를 수신하기 ]
                byte[] recvBuffer = new byte[100];
                int recvLength = stream.Read(recvBuffer, 0, recvBuffer.Length);

                Packet recvPacket = new Packet();
                recvPacket.Parse(recvBuffer);

                Console.WriteLine("===== 클라이언트가 받은 데이터 =====");
                Console.WriteLine("이름 : " +  recvPacket.Name);
                Console.WriteLine("변경된 체력 : " +  recvPacket.HP);
            }
        }
    }
}

// TCP와 UDP을 이용하여 주고 받는 기능이 소켓
// TCP와 UDP의 특징과 차이
