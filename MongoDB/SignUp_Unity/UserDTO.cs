using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class UserDTO
{
    // DTO (Data Transform Object) : 사용자 정보 데이터를 전달하는 객체
    [BsonRepresentation(BsonType.ObjectId)]
    public string id;
    public string userID { get; set; }
    public string userPW { get; set; }
    public string name { get; set; }
    public int lives { get; set; }
    public float hp { get; set; }
    public int bullets { get; set; }
    public int bombs { get; set; }
    public int level { get; set; }
    public DateTime modDate { get; set; }
    public DateTime regDate { get; set; }

    public UserDTO(string userID, string userPW, string name)
    {
        this.userID = userID;
        this.userPW = userPW;
        this.name = name;

        this.lives = 3;
        this.hp = 100.0f;
        this.bullets = 200;
        this.bombs = 5;
        this.level = 1;
        this.modDate = DateTime.Now;
        this.regDate = DateTime.Now;
    }
}