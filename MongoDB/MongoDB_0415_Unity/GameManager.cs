using UnityEngine;

public class GameManager : MonoBehaviour
{
    // GameManager는 UIManager에서 갖다 쓸 수 있도록 싱글톤이 되어야 함.
    private static GameManager instance;

    private float hp = 50;
    private int level;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);  // 씬 전환에서도 유지
        }
        else  
        {
            // 이미 있는데 또 생성하려고 할 때 중복 방지를 위해서 생성 못하도록
            Destroy(gameObject);    
        }
    }

    #region Property
    // 싱글톤 인스턴스 반환 프로퍼티
    public static GameManager Instance { get { return instance; } }


    // 방법 1) 각 게임 데이터마다 프로퍼티 만들기
    public float Hp { get { return hp; } set {  hp = value; } }
    public int Level { get { return level; } set {  level = value; } }


     // 방법 2) 게임 데이터를 한번에 클래스에 저장해서 get,set만들기
    public PlayerData GetPlayerData()
    {
        PlayerData data = new PlayerData(hp, level);
        return data;
    }
    public void SetPlayerData(PlayerData data)
    {
        this.hp = data.hp;
        this.level = data.level;
    }
    #endregion
}
