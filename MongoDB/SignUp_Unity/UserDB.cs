using System.Collections.Generic;
using UnityEngine;
using MongoDB.Driver;
using System.Security.Cryptography;
using System.Text;
using System;

public class UserDB : MonoBehaviour
{
    string ip = "localhost";
    int port = 27017;
    string uri;

    MongoClient client;
    IMongoDatabase db;
    IMongoCollection<UserDTO> col;

    private void Awake()
    {
        // 데이터베이스 접속 정보
        ip = "localhost";
        port = 27017;
        uri = "mongodb://" + ip + ":" + port;

        client = new MongoClient(uri);
        db = client.GetDatabase("test");
        col = db.GetCollection<UserDTO>("사용자");
    }

    // 생성자
    public UserDB()
    {
        // 데이터베이스 접속 정보
        ip = "localhost";
        port = 27017;
        uri = "mongodb://" + ip + ":" + port;

        client = new MongoClient(uri);
        db = client.GetDatabase("test");
        col = db.GetCollection<UserDTO>("사용자");
    }

    // [0] 중복 아이디 체크 함수
    public bool IDNotExist(string userID)
    {
        List<UserDTO> lists = col.Find("{userID : '" + userID + "'}").ToList<UserDTO>();

        if (lists.Count == 0) return true;
        else return false;
    }

    // [1] 회원 가입 함수
    public void Register(string userID, string userPW, string name)
    {
        string encPw = Password(userPW);

        // 데이터베이스 데이터 전송 객체를 생성
        UserDTO dto = new UserDTO(userID, encPw, name);

        // 객체를 데이터베이스에 전송해서 ... InsertOne
        col.InsertOne(dto);
    }

    // [2] 게임 데이터 로드하기
    public bool LoadData(string userID, GameData data)
    {
        List<UserDTO> list = col.Find("{userID : '" + userID + "'}").ToList<UserDTO>();

        if (list.Count != 0) // 정상일 경우는 1
        {
            data.lives = list[0].lives;
            data.hp = list[0].hp;
            data.bullets = list[0].bullets;
            data.bombs = list[0].bombs;
            data.level = list[0].level;

            return true;
        }
        else
        {
            return false;
        }
    }

    // [3] 게임 데이터 저장하기
    public void SaveData(string userID, GameData data)
    {
        string filter = "{userID : '" + userID + "'}";
        string update = "{$set : { lives : " + data.lives + ", " +
                                     "hp : " + data.hp + ", " +
                                "bullets : " + data.bullets + ", " +
                                  "bombs : " + data.bombs + ", " +
                                  "level : " + data.level + ", " +
                                  "modDate : new Date() } } ";


        col.UpdateOne(filter, update);
    }

    // [4] 기존 비밀번호 확인하기
    public bool ExistingPW(string userID, string pw)
    {
        string encPw = Password(pw);

        var filter = Builders<UserDTO>.Filter.Eq("userID", userID);
        var user = col.Find(filter).FirstOrDefault();

        if (user != null && user.userPW == encPw)
        {
            // 사용자가 존재하고 비밀번호가 일치
            return true;
        }
        else
        {
            // 사용자가 존재하지 않거나 비밀번호가 일치하지 않음
            return false;
        }
    }

    // [5] 새로운 비밀번호 저장하기
    public void NewPwSave(string userID, string newUserPw)
    {
        string encNewPw = Password(newUserPw);
        
        string filter = "{userID : '" + userID + "'}";
        string update = "{$set : { userPW : '" + encNewPw + "', modDate : new Date() } }"; 

        col.UpdateOne(filter, update);
    }

    // 암호화 함수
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
}
