using System;
using System.Net.Sockets;

namespace Client01_0517
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {   // 방화벽 : 원치 않는 트래픽으로부터 네트워크를 보호하는 네트워크 보안 솔루션
                //string ip = "192.168.10.221"; //내 컴퓨터의 ip4주소 => 밖에서 나로 찾아오는 주소(외부접속) => 해킹을 막기 위한 방화벽으로 인해 접속이 안될 수도 있음
                string ip = "127.0.0.1";    //로컬 호스트주소(루프백 주소) => 내 컴퓨터가 내 컴퓨터로 바로 들어감
                int port = 5000;            // 서버 port와 맞춰야 함

                // TCP 클라이언트 객체
                TcpClient client = new TcpClient(ip, port); //객체 생성 => AcceptTcpClient()있는 쪽으로 접속을 함.

                Console.WriteLine("클라이언트가 서버에 성공적으로 접속함");

                // 서버와 클라이언트 간의 통신(게임 등에 필요한 데이터를 주고 받음)
                // 스트림(stream)을 이용한 데이터 전송 => 스트림이란 실제의 입력이나 출력이 표현된 데이터의 이상화된 흐름 => byte들의 흐름
                // short 2, int 4, float 4, double 8 => byte로 통일 시킬 수 있음

                NetworkStream stream = client.GetStream();

                #region 클라이언트에서 전송 & 수신
                /*
                // [ 클라이언트 전송 ]
                byte[] sendBuffer = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100, 110, 120, 130, 140, 150 };
                stream.Write(sendBuffer, 0, sendBuffer.Length);    // offset : 보내기 시작할 위치(0번 인덱스부터 떨어진 간격), size : 보낼 데이터 크기(개수)

                Console.WriteLine("클라이언트가 데이터를 전송했음");

                // [ 클라이언트 수신 ]
                byte[] recvBuffer = new byte[100];
                int length = stream.Read(recvBuffer, 0, recvBuffer.Length);

                Console.Write("클라이언트가 받은 데이터 : ");

                for(int i = 0; i < length; i++) 
                    Console.Write("{0} ", recvBuffer[i]);

                Console.WriteLine();

                //int sum = BitConverter.ToInt32(recvBuffer, 0);
                float sum = BitConverter.ToSingle(recvBuffer, 0);
                Console.WriteLine("수신된 합 : " + sum);
                */
                #endregion

                #region 데이터형이 다른 데이터들 클라이언트에서 전송 & 수신

                // [ 클라이언트 전송 ]

                // 전송할 변수
                float hp = 100;
                int level = 10;

                // 체력은 실시간으로 바뀌기 때문에, 반복적으로 보냄
                while (true)
                {
                    // float나 int형 변수를 byte배열로 변환
                    byte[] hpBuffer = BitConverter.GetBytes(hp);
                    byte[] levelBuffer = BitConverter.GetBytes(level);

                    // hp 바이트 배열과 level 바이트 배열을 한 곳으로 묶음
                    byte[] sendBuffer = new byte[8];                // 4바이트 + 4바이트 = 8바이트
                    Array.Copy(hpBuffer, 0, sendBuffer, 0, 4);      // 앞에 4개는 hpBuffer
                    Array.Copy(levelBuffer, 0, sendBuffer, 4, 4);   // 뒤에 4개는 levelBuffer

                    // 전송
                    stream.Write(sendBuffer, 0, sendBuffer.Length);
                }

                #endregion
            }
            catch (SocketException e)
            {
                Console.WriteLine("접속 오류 : " + e.ToString());
            }
        }
    }
}
