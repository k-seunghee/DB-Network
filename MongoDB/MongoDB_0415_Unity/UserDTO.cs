using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

// using UnityEngine가 필요없음
// 게임 오브젝트에 붙힐 거 아니면 MonoBehaviour를 받을 필요가 없음
// MonoBehaviour를 상속받지 않으면, Start(), Update()가 동작하지 않음
public class UserDTO 
{
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; }
    public string userId { get; set; }
    public string userPw {  get; set; }
    public float hp { get; set; }

    public UserDTO(string id, string pw, float hp = 100.0f)
    {
        this.userId = id;
        this.userPw = pw;
        this.hp = hp;
    }

}
