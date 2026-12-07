using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    // 싱글톤 : 객체의 인스턴스를 한개만 생성되게 하는 패턴 => 오직 한개만 존재하여 하는데, 또 생길 상황을 우려하여 또 생성하려고 할 때, Destory를 함.
    // 싱글톤을 만드는 이유 : 모든 유저 또는 프로그램들이 해당 객체를 공유하며 사용할 수 있도록 함. => 클래스.instance를 통해 해당 클래스를 가져옴.
    // 그런데 UIManager은 다른 클래스를 가져오기만 할 뿐, 다른 클래스에서 이용될 일이 없으므로, 따로 싱글톤으로 만들 필요가 없음

    public Button saveBtn;

    // 회원가입 버튼 클릭
    public void OnClick_SignUp()
    {
        DBManager dbManager = DBManager.Instance;

        // 회원 등록 실습 변수
        string userId = "hong";
        string userPw = "hong1234";

        dbManager.SignUp(userId, userPw);
    }

    // 로그인 버튼 클릭
    public void OnClick_Login()
    {
        DBManager dbManager = DBManager.Instance;
        
        // 로그인 실습 변수
        string userId = "hong";
        string userPw = "hong1234";

        if (dbManager.Login(userId, userPw))
        {
            Debug.Log("로그인되었습니다.");

            saveBtn.interactable = true;
        }
        else
            Debug.Log("아이디 또는 비밀번호가 일치하지 않거나, 가입되지 않은 회원입니다.");
    }

    // 게임 데이터 저장 버튼 클릭
    public void OnClick_SaveGameData()
    {
        DBManager dbManager = DBManager.Instance;
        
        dbManager.SaveGameData();

        // 게임 저장 버튼은 비활성화 상태로 시작해야 함.
        // 로그인 성공 시에만 게임 저장 버튼을 활성화해야 함.
        // 버튼의 Interactable을 활성, 비활성화.
    }
}
