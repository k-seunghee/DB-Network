using System;
using System.Collections.Generic;
using UnityEngine;

// MongoDB
using MongoDB.Bson;
using MongoDB.Driver;

// 암호화
using System.Security.Cryptography;
using System.Text;

public class DBManager : MonoBehaviour
{
    // Manager은 대부분 싱글톤 => 씬이 변경되도 제거되지 않도록 하기 위해서
    private static DBManager instance = null;   // 아직 여기에 객체가 저장이 안되었다는 의미로 null을 넣음

    [SerializeField]                    // 직렬화 => 인스펙터로 보내기 위해
    private string ip = "localhost";    // public을 해도 되지만, c#에 충실하고 싶으면 private => c#에서 변수는 기본으로 private임

    [SerializeField]
    private int port = 27017;

    // MongoDB 객체
    private MongoClient   client;
    private IMongoDatabase    db;
    private IMongoCollection<UserDTO> col;

    // 로그인된 유저 아이디
    private string USER_ID = null;  // 로그인 되기 전까지는 값이 null

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            // 씬이 바뀔 때 죽지 말라고 해놓음 => 1번씬에서 만든 DBManager가 2번씬에 가도 살아있음.
            // 다시 2번씬에서 1번씬으로 넘어갈 때, 문제 발생! => 1번씬에는 DBManager 생성 기능이 있음. 그래서 DBManager가 2개가 생성됨
        
            Connect();
        }
        else  // 첫번째 DBManager 생성 후, 중복된 DBManager을 생성하려고 하는 부분
        {
            // 따라서 이미 있는데, 2번째 DBManager를 생성하려고 할 때, 이를 삭제함.
            Destroy(gameObject);    // 코드상으로는 if문과 같은 gameObject이지만, 동작상으로는 if문에 있는 gameObject와는 다른 gameObject임 => if문에 gameObject는 첫번째로 생성된 gameObject이고, Destroy에 있는 gameObject는 두번째 생성된 gameObject임.
                                    // 다른 씬에 왔다가 다시 1번씬으로 왔을 때 생성되는 gameObject를 삭제
        }
    }

    // 싱글톤 인스턴스 겟프로퍼티
    public static DBManager Instance
    {
        get { return instance; }
        // set은 만들면 안됨 => 애는 Awake에서만 들어가야 하고, 한번 들어간 것은 바뀌면 안됨!!
        // 추가적으로 바뀌는 경우 set인데, 내가 한번 집어넣은 값이 바뀌면 안되는 것은 절대 set을 쓰면 안됨!!
    }

    // MongoDB 관련 함수들...
    private void Connect()
    {
        try
        {
            string uri = "mongodb://" + ip + ":" + port;

            client = new MongoClient(uri);
            db = client.GetDatabase("test");
            col = db.GetCollection<UserDTO>("user");
        }
        catch (Exception e)
        {
            Debug.Log("MongoDB 접속 에러 : " + e.Message);
        }
    }

    // 회원가입 함수
    public void SignUp(string userId, string userPw)
    {
        string encPw = Password(userPw);
        UserDTO dto = new UserDTO(userId, encPw);
        col.InsertOne(dto); // MongoDB에 추가
    }

    // 암호화 함수 => 밖에서 사용될 일 없으므로 private
    private string Password(string userPw)
    {
        // 객체 생성
        SHA1 sha1 = SHA1.Create();

        // 비밀번호를 byte배열로
        byte[] inBytes = Encoding.UTF8.GetBytes(userPw);

        // 암호화를 위한 byte배열
        byte[] outBytes = sha1.ComputeHash(inBytes);

        // 암호화된 문자열
        string res = Convert.ToBase64String(outBytes);

        return res;

        // 암호화 하는 이유 : MongoDB에서 db.user.find할 때의 모습을 그대로 해킹 당할 때를 대비해서
        // => 물론, 암호화 된 비밀번호를 알아내기 쉬움, 그러나 쉽게 비밀번호를 해킹하기 어려움
    }

    // 로그인 함수
    public bool Login(string userId, string userPw)
    {
        string encPw = Password(userPw);    // 회원 비밀번호 암호화

        //List<UserDTO> list = col.Find("{userId : '" + userId + "', userPw : '" + encPw + "'}").ToList<UserDTO>();
        // List로 뽑으면 UserDTO의 전체가 다 딸려옴. => 아이디, 비번, HP 등 게임 데이터가 잔뜩 따라옴.
        // 만약, 로그인할 때 게임데이터를 바로 받아올거면 상관없지만, 가입된 사람인지 안된 사람인지만 따질 때는 굳이 불필요한 많은 데이터를 가져올 필요가 없음
        // 게임 데이터를 가져올 때, 게임 데이터가 크면, 네트워크 통신에서 데이터를 잡아먹음

        List<BsonDocument> list = col.Find("{userId : '" + userId + "', userPw : '" + encPw + "'}")
                                     .Project("{_id:false, userId:true}")
                                     .ToList();

        if ( list.Count == 1)
        {
            USER_ID = userId;   // 로그인 성공한 사용자 아이디를 저장
            return true;
        }
        else
        {
            return false;
        }

        /* 아이디와 비번 확인 출력
        for(int i = 0; i < list.Count; i++)
        {
            string format = string.Format("userID : {0}, userPW : {1}", list[i].userId, list[i].userPw);

            Debug.Log(format);
        }
        */
    }

    // 게임 데이터 저장 함수
    public void SaveGameData()
    {
        if (USER_ID != null)    // 정상적인 로그인을 했을 때,
        {
            // 게임 데이터(플레이어 데이터)를 DB에 저장 => 플레이어 데이터는 게임 매니저에 있음(게임 진행에 따른 변수 속성 저장)
            GameManager gameManager = GameManager.Instance;

            // 방법 1) 각 프로퍼티로 만든 데이터 이용하기
            //float hp = gameManager.Hp;
            //float level = gameManager.Level;

            // 방법 2) 클래스로 저장된 데이터 이용하기
            // 객체를 바로 저장할 수 있으면 좋음 => 가능하지만, 나중에 할 것
            PlayerData data = gameManager.GetPlayerData();

            float hp = data.hp;
            float level = data.level;

            col.UpdateOne("{userId : '"+ USER_ID +"'}", "{$set:{hp: "+hp+"}}");
        }
        else // 아직 로그인을 안 했음
        {
            Debug.Log("로그인을 하지 않은 사용자입니다.");
            // 로그인하지 않았을 때, 로그인하지 않았다는 메시지를 보여주고 끝내면 안됨
            // 로그인을 해야만, 세이브버튼이 누를 수 있도록 해서, 로그인 하지 않은 상태에서는 저장을 못하도록 막아야 함
        }

    }
}
