using System;
using System.Net;
using System.Net.Sockets;


namespace ServerProgramming_0517
{
    class Program
    {
        static void Main(string[] args)
        {
            #region 복습
            /*
            try
            {
                // DNS : ip주소 ==> 도메인네임
                IPAddress ip = IPAddress.Parse("172.217.161.255");  // 각 숫자는 0~255 사이의 숫자여야 한다. ( 172.217.161.227 : 구글 )
                IPHostEntry entry = Dns.GetHostEntry(ip);           // host는 나만 의미하는 것이 아니라 전체적으로 전반적인 인터넷에 있는 컴퓨터를 의미함=> 구체적인 나를 의미하고 싶을 때는 localHost

                Console.WriteLine("호스트(도메인 네임) : " + entry.HostName);   // host이름을 가져옴
            }
            catch(SocketException e) 
            {
                Console.WriteLine("네트워크 에러 : " + e.Message);
            }
            */
            #endregion

            #region 포트번호란?
            // 게임서버(컴퓨터)
            // ① DB   ② 채팅   ③ 게임
            // IP는 컴퓨터를 찾아들어가는 것
            // IP : 225.1.1.127(가상)
            // 서버에 접속하는 사람들은 같은 컴퓨터지만, 같은 컴퓨터를 내가 찾아가더라도, DB, 채팅, 게임 이런식으로 나눠야 함.
            // 포트번호는 안에 있는 것을 나누기 위한 번호.
            // 예를 들어, DB는 5000번, 채팅은 5001번, 게임은 6000번
            // 방법 )
            // ① IP(255.1.1.127)을 가지고 컴퓨터를 찾음.
            // ② 이 컴퓨터에서 DB를 이용하고 싶으면 5000번으로 들어가면 됨.

            // 예)
            // Google(서버)
            // 웹 : 80
            // www.google.co.kr:80  => 이 처럼 '주소 : 포트번호' 해서 포트 번호에 접속할 수 있음.

            // 같은 컴퓨터 안에도 포트번호가 다르다.
            // MySQL => 3036
            // MongoDB => 27017 
            #endregion

            #region 종단점(EndPoint) ... 'IP + Port'
            IPAddress ip = IPAddress.Parse("127.0.0.1");    // 127.0.0.1 : localHost의 ip주소
            int port = 5000;

            IPEndPoint ep = new IPEndPoint(ip, port);
            Console.WriteLine("EndPoint : " + ep.ToString());
            #endregion

            #region 접속과 전송
            // A 컴퓨터    B 컴퓨터
            //         접속 
            //   ㅁ   ------>  ㅁ            
            //
            //         전송 
            //   ㅁ   ------>  ㅁ


            // 접속 : Connect
            // - IP(인터넷 주소) + 포트번호
            // - IP : Internet Protocol


            // 전송 : Transmission
            // TCP : Transmission Control Protocol
            //     -> TCP와 IP가 합쳐져서 'TCP/IP (Transmission Control Protocol / Internet Protocol)' 라고 함 = 접속해 들어가서 데이터 전송이라는 의미
            //     -> 인터넷 => 네트워크 프로그래밍 => 접속과 전송 = TCP/IP
            //     -> 컴퓨터 사이의 통신 표준 및 네트워크의 라우팅 및 상호연결에 대한 자세한 규칙을 지정하는 프로토콜 스위트이다.
            //     -> 여기서 Protocol은 규약이라는 의미로, 정해진 규칙(절차)를 나타낸다.
            // UDP -> UDP가 TCP보다 빠르다. UDP는 사용자가 데이터 재전송을 허용하거나 수신을 승인할 필요가 없기 때문에 속도면에서 이점이 있다.
            //     -> UDP는 연결을 더 빠르게 설정하고 데이터를 더 빠르게 전송할 수 있다.
            #endregion
        }
    }
}
