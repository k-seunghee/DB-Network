using System;
using System.Net;
using System.Net.Sockets;
using System.Collections.Generic;

// TCP 서버 : 접속을 통해서 데이터를 주고받기
namespace Server01_0517
{
    class Program
    {
        static void Main(string[] args)
        {
            // 서버에 접속한 클라이언트 리스트
            List<TcpClient> clientList = new List<TcpClient>();


            // TCP 서버 
            IPAddress ip = IPAddress.Any;   // 나한테 들어오는 것이 무엇이든지 받겠다.
            int port = 5000;                // 클라이언트 port와 동일해야 함.


            // TCP 서버 객체
            TcpListener listener = new TcpListener(ip, port);   // 객체 생성
            listener.Start();   // 서버 시작

            while (true)
            {

                // 서버의 접속 대기
                Console.WriteLine("서버 시작 ... 접속 대기");
                TcpClient client = listener.AcceptTcpClient();  // 클라이언트의 접속을 허락하겠다는 함수


                // 접속 성공
                Console.WriteLine("클라이언트 접속을 Accept함");


                // 서버에 접속한 클라이언트 정보
                Socket socket = client.Client;  // 클라이언트 연결 ... 내부에 있는 socket
                EndPoint endPoint = socket.RemoteEndPoint;  // Remote 클라이언트 종단점
                Console.WriteLine("클라이언트 접속 IP : " + endPoint.ToString());  // 클라이언트의 port가 자동으로 설정됨을 알 수 있음


                // 서버에 접속한 클라이언트 저장
                clientList.Add(client);
                Console.WriteLine("서버에 접속한 클라이언트 개수 : " + clientList.Count);


                // 서버와 클라이언트 간의 통신(게임 등에 필요한 데이터를 주고 받음)
                NetworkStream stream = client.GetStream();

                #region 서버에서 수신 & 송신
                /*
                // [ 서버에서 수신 ]
                byte[] recvBuffer = new byte[100];    // 넉넉히 100 크기를 줌
                int length = stream.Read(recvBuffer, 0, recvBuffer.Length);  // offset : 넘겨받은 데이터에서 0번 인덱스부터 떨어진 간격

                Console.Write("서버에서 받은 데이터 : ");

                for (int i = 0; i < length; i++)    
                    Console.Write("{0} ", recvBuffer[i]);

                Console.WriteLine("\n서버에서 받은 데이터 개수 : " + length);

                // [ 서버가 합을 구해서... 송신하기 ]
                //int sum = 0;    // 4바이트 
                float sum = 0;

                for (int i = 0; i < length; i++)    
                    sum += recvBuffer[i];

                // 바이트 배열로 변환
                byte[] sendBuffer = BitConverter.GetBytes(sum); // 인터넷을 통해서 전송을 할 때는 byte로 통일해야 함 => 스트림 : 바이트 배열의 데이터를 주고 받는 흐름

                stream.Write(sendBuffer, 0, sendBuffer.Length);
                Console.WriteLine("서버가 데이터를 전송했음");
                */
                #endregion

                #region 데이터형이 다른 데이터들 서버에서 수신 & 송신

                // 클라이언트에서 반복적으로 보내기 때문에, 반복적으로 받아줘야 함
                while (true)
                {
                    byte[] recvBuffer = new byte[100];
                    int length = stream.Read(recvBuffer, 0, recvBuffer.Length);

                    Console.WriteLine("서버에서 받은 데이터 개수 : " + length);

                    Console.Write("서버에서 받은 데이터 : ");
                    for (int i = 0; i < length; i++)
                        Console.Write("{0} ", recvBuffer[i]);
                    Console.WriteLine();

                    float hp = BitConverter.ToSingle(recvBuffer, 0);    // 0번부터 시작 => float은 자동으로 4바이트
                    int level = BitConverter.ToInt32(recvBuffer, 4);    // 4번째부터 시작

                    Console.WriteLine("서버에서 수신된 체력 : {0}", hp);
                    Console.WriteLine("서버에서 수신된 레벨 : {0}", level);
                }

                #endregion
            }
        }
    }
}

// 컴퓨터의 네트워크 = 인터넷 (유선이든 무선이든)
// 게임에서만 사용하는 내용이 아님!
// 인터넷을 이용하는 모든 통신 프로그램이 이런식임
