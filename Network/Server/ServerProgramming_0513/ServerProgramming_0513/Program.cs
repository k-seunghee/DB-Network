using System;
using System.Net;           // 네트워크 관련 네임스페이스
using System.Net.Sockets;   // 네트워크 상의 연결 관련 네임스페이스 => 서버로 접속해서 들어가는 연결 네임스페이스

// IP 주소와 호스트
namespace ServerProgramming_0513
{
    class Program
    {
        static void Main(string[] args)
        {
            #region [1] IP 주소 객체(IPAddress) 생성하기
            /*
            IPAddress ip1 = new IPAddress(new byte[] { 192, 168, 10, 221 });
            IPAddress ip2 = IPAddress.Parse("192.168.10.221");

            Console.WriteLine("ip1 : " + ip1.ToString());
            Console.WriteLine("ip2 : " + ip2.ToString());

            byte[] ips = ip2.GetAddressBytes();

            for(int i = 0; i < ips.Length; i++) 
                Console.WriteLine(ips[i]);
            */
            #endregion

            #region [2] DNS(Domain Name Service) 사용하기
            /*
            try
            {
                string domainName = "www.google.co.kr";
                IPHostEntry hostEntry = Dns.GetHostEntry(domainName);
                IPAddress[] address = hostEntry.AddressList;

                Console.WriteLine("host name : " + hostEntry.HostName);

                Console.WriteLine("====== host ip address ======");
                for(int i = 0; i < address.Length; i++)
                {
                    Console.WriteLine("ip : " + address[i]);
                    // domainName(이름으로 된 주소) 말고도, 출력되는 ip 주소를 통해서도 해당 사이트에 접속할 수 있음.
                }
            }
            catch(SocketException ex)
            {
                Console.WriteLine("도메인 이름으로 IP주소를 가져올 수 없습니다.");
                Console.WriteLine("오류 메시지 : " + ex.Message);
            }
            */
            #endregion

            #region [3] IP4 <=> IP6
            /*
            IPAddress ip4 = IPAddress.Parse("127.0.0.1");   // 127.0.0.1 : 가상으로 인터넷망에 연결되어 있는 것처럼 할당하는 인터넷 주소 = 루프백 로컬 호스트 주소(테스트용 주소)
            IPAddress ip6 = ip4.MapToIPv6();

            Console.WriteLine("===== IP4 =====");
            Console.WriteLine("Address Family : " + ip4.AddressFamily);
            Console.WriteLine("IP Address : " + ip4.ToString());

            Console.WriteLine("\n===== IP6 =====");
            Console.WriteLine("Address Family : " + ip6.AddressFamily);
            Console.WriteLine("IP Address : " + ip6.ToString());

            Console.WriteLine("\n===== IP4 <=> IP6 =====");
            Console.WriteLine("ip4 ==> ip6 : " + ip6);
            Console.WriteLine("ip6 ==> ip4 : " + ip6.MapToIPv4());
            */
            #endregion
        }
    }
}

// 리니지 라이크(가챠(도박))가 하락세, 기타 게임(모바일, 콘솔(PS))이 상승세