using System;
using System.Text;

namespace Server02_0522
{
    class Packet
    {
        // 전송할 데이터
        string name;
        float hp;

        // 기본 생성자
        public Packet()
        {
            this.name = null;
            this.hp = 0;
        }

        // 생성자
        public Packet(string name, float hp)
        {
            this.name = name;
            this.hp = hp;
        }

        // 전송할 데이터를 전송을 위해 바이트 배열로 변경
        public byte[] GetBytes()
        {
            byte[] nameBytes = Encoding.UTF8.GetBytes(name);
            byte[] hpBytes = BitConverter.GetBytes(hp);

            // 이름 문자열 길이 ==> byte배열로 변환
            int length = nameBytes.Length;
            byte[] lengthBytes = BitConverter.GetBytes(length);

            // '패킷 = 이름 길이 + 이름 + 체력'으로 설정 => 입력하는 사람마다 입력한 이름 길이가 다르기 때문에 입력한 이름을 길이에 맞춰서 꺼내기 위해서 이름 길이를 전송함.
            byte[] bytes = new byte[lengthBytes.Length + nameBytes.Length + hpBytes.Length];

            Array.Copy(lengthBytes, 0, bytes, 0, lengthBytes.Length);

            // bytes 배열에 이름 바이트 배열 복사
            Array.Copy(nameBytes, 0, bytes, lengthBytes.Length, nameBytes.Length);

            // bytes 배열에 체력 바이트 배열 복사
            Array.Copy(hpBytes, 0, bytes, lengthBytes.Length + nameBytes.Length, hpBytes.Length);

            return bytes;
        }

        // 수신 바이트 파싱하기 => 전체 데이터 분석 후 원하는 데이터형 뽑아내기
        public void Parse(byte[] recvBuffer)
        {
            // (1) 이름 길이
            // recvBuffer에서 처음에 int를 가져옴 => 이름 길이
            int length = BitConverter.ToInt32(recvBuffer, 0);

            // (2) (1)의 이름 길이만큼 이름 가져오기
            this.name = Encoding.UTF8.GetString(recvBuffer, 4, length);

            // (3) 체력 가져오기
            this.hp = BitConverter.ToSingle(recvBuffer, 4 + length);
        }

        // 프로퍼티
        public string Name { get { return name; } set { name = value; } }
        public float HP { get { return hp; } set { hp = value; } }
    }
}
