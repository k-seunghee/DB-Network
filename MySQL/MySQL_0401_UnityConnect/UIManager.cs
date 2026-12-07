using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    DBManager dbManager;

    void Start()
    {
        dbManager = DBManager.instance;
    }

    void Update()
    {
        
    }

    // 로그인 버튼 이벤트 함수
    public void OnClick_Login()
    {
        // [1] UI에서 입력된  아이디  가져오기 ... 생략
        // [2] UI에서 입력된 비밀번호 가져오기 ... 생략
        // [3] DBManager를 이용해서 로그인 처리하기

        string id = "apple";
        string pw = "9865";

        if (dbManager.Login(id, pw) == true)
        {
            // 로그인 성공 ... 게임씬 전환
            Debug.Log("로그인 성공...게임씬 전환");
        }
        else
        {
            // 로그인 실패 ... 로그인 메세지 보여줌
            Debug.Log("로그인 실패...아이디 또는 비밀번호가 잘못되었거나, 가입되지 않은 사용자입니다.");
        }
    }

    // 아이디 중복 체크 버튼 이벤트 함수
    public void OnClick_DuplicateCheck()
    {
        // [1] 회원가입에서 입력된 아이디를 가져옴 ... 생략
        // [2] DBManager로 아이디 중복 체크 ... 데이터베이스에 동일한 아이디가 있는지 체크

        string id = "appleS2";

        if(dbManager.CheckId(id) == true)
        {
            Debug.Log("중복된 아이디입니다.");
        }
        else
        {
            Debug.Log("사용 가능한 아이디입니다.");
        }
    }

    public void OnClick_SignUp()
    {
        // [1] 사용자  아이디  입력 ... 생략
        // [2] 사용자 비밀번호 입력 ... 생략
        // [3] 기타 사용자 입력 .. 이름, 별명 ... 등
        string id = "hong";
        string pw = "1234";
        string name = "홍길동";

        if(dbManager.SignUP(id, pw, name) == true)
        {
            Debug.Log("회원가입이 정상적으로 완료되었습니다.");
        }
        else
        {
            Debug.Log("회원가입을 할 수 없습니다.");
        }
    }
}

// ID : Primary Key -> 중복될 수 없는 값
// 클라이언트 : 로그인을 하고, 로그인 성공 시 게임 시작하는 것 