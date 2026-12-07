using System;
using System.Net.Sockets;
using System.Threading;

namespace Server02_0522
{
    class ClientThread
    {
        Thread thread;
        TcpClient client;

        public ClientThread(TcpClient client) 
        {
            this.client = client;
        }

        public void StartThread()
        {
            thread = new Thread(Communicate);
            thread.Start();
        }

        void Communicate()
        {
            // 데이터 통신 : 반복 => 접속 수락과 동시에 반복이 실행되어야 함. => 쓰레드 ※ 쓰레드는 네트워크 통신에서 필수적으로 중요함.
            while (true)
            {
                #region 문자열 받기
                /*
                // [ 서버에서 문자열 받기 ]
                NetworkStream stream = client.GetStream();

                byte[] recvBuffer = new byte[100];

                // 네트워크 받기
                int recvLength = stream.Read(recvBuffer, 0, recvBuffer.Length);

                #region // 받은 문자열(바이트배열) 출력하기
                //Console.WriteLine("서버가 받은 문자열 ... 바이트 배열 ... {0}", recvLength);
                //for(int i = 0; i < recvLength; i++)
                //{
                //    Console.Write("{0} ", recvBuffer[i]);
                //}
                //Console.WriteLine();
                #endregion

                // UTF8의 바이트배열 ==> string(유니코드)로 변환
                // string text = Encoding.UTF8.GetString(recvBuffer);              // recvBuffer은 전체 100 사이즈지만, 실제 데이터는 recvLength만큼만 들어있다. 
                string text = Encoding.UTF8.GetString(recvBuffer, 0, recvLength);  // recvLength만큼만 변환을 하여, 데이터가 없는 곳은 변환하지 않는다.
                Console.WriteLine("클라이언트에서 받은 문자열 : " + text);
                */
                #endregion

                NetworkStream stream = client.GetStream();

                byte[] recvBuffer = new byte[100];
                int recvLength = stream.Read(recvBuffer, 0, recvBuffer.Length);

                #region Packet 클래스로 옮김
                /*
                // 처음에 4개(int는 4바이트)는 이름 길이, 다음에 length개는 이름, 다음의 4개(float은 4바이트)는 체력

                // (1) 이름 길이
                // recvBuffer에서 처음에 int를 가져옴 => 이름 길이
                int length = BitConverter.ToInt32(recvBuffer, 0);
                Console.WriteLine("이름 길이 : " + length);
                
                // (2) (1)의 이름 길이만큼 이름 가져오기
                string name = Encoding.UTF8.GetString(recvBuffer, 4, length);
                Console.WriteLine("이름 : " + name);

                // (3) 체력 가져오기
                float hp = BitConverter.ToSingle(recvBuffer, 4 + length);
                Console.WriteLine("체력 : " +  hp);
                */
                #endregion

                Packet recvPacket = new Packet();
                recvPacket.Parse(recvBuffer);

                string name = recvPacket.Name;
                float hp = recvPacket.HP;

                Console.WriteLine("===== 서버가 받은 데이터 =====");
                Console.WriteLine("이름 : " + name);
                Console.WriteLine("체력 : " + hp);

                // 서버에서 데이터 패킷 보내기
                Console.WriteLine("===== 서버가 데이터를 전송 =====");
                hp -= 10;
                
                Packet sendPacket = new Packet(name, hp);
                byte[] sendBuffer = sendPacket.GetBytes();

                stream.Write(sendBuffer, 0, sendBuffer.Length);
            }
        }
    }
}
