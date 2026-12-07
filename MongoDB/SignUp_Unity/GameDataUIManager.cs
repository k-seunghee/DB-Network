using System.Collections;
using TMPro;
using UnityEngine;

public class GameDataUIManager : MonoBehaviour
{
    [SerializeField] TMP_InputField idInputField;
    [SerializeField] GameObject error;

    string idTxt;
    
    UserDB db;  
    GameData data;
    
    // 성공적으로 연결을 했는지 확인
    bool loadData;

    private void Start()
    {
        idInputField.onEndEdit.AddListener(delegate { Setting(); });
    }

    void Setting()
    {
        db = new UserDB();
        data = new GameData();

        idTxt = idInputField.text;

        if (db.LoadData(idTxt, data)) loadData = true;  // 해당 아이디가 존재하면 loadDate를 true로 하여, 연결을 성공했음을 표시
        else
        {
            loadData = false;   // 해당 아이디가 존재하지 않으면 loadDate를 false로 하여, 연결을 실패했음을 표시

            StartCoroutine(Error()); // 해당 아이디가 존재하지 않는다는 에러 표시
        }
    }

    // 목숨수 감소 버튼을 클릭할 때 호출되는 함수
    public void HeartDecrease()
    {
        if (loadData)
        {
            data.lives--;
            if(data.lives < 0) data.lives = 0;

            db.SaveData(idTxt, data);
        }
        else
        {
            StartCoroutine(Error()); // 해당 아이디가 존재하지 않는다는 에러 표시
        }
    }

    // 체력 10% 감소 버튼을 클릭할 때 호출되는 함수
    public void HpDecrease()
    {
        if (loadData)
        {
            data.hp -= data.hp * 0.1f;
            if(data.hp < 0) data.hp = 0;

            db.SaveData(idTxt, data);
        }
        else
        {
            StartCoroutine(Error()); // 해당 아이디가 존재하지 않는다는 에러 표시
        }
    }

    // 총알수 10% 감소 버튼을 클릭할 때 호출되는 함수
    public void BulletDecrease()
    {
        if (loadData)
        {
            data.bullets -= Mathf.RoundToInt(data.bullets * 0.1f);
            if (data.bullets < 0) data.bullets = 0;
         
            db.SaveData(idTxt, data);
        }
        else
        {
            StartCoroutine(Error()); // 해당 아이디가 존재하지 않는다는 에러 표시
        }
    }

    // 폭탄수 10% 감소 버튼을 클릭할 때 호출되는 함수
    public void BombDecrease()
    {
        if (loadData)
        {
            data.bombs -= Mathf.CeilToInt(data.bombs * 0.1f);   // RoundToInt를 써도 감소시키려는 값을 0으로 인식하는 문제가 생겨서 강제로 올림 사용
            if (data.bombs < 0) data.bombs = 0;

            db.SaveData(idTxt, data);
        }
        else
        {
            StartCoroutine(Error()); // 해당 아이디가 존재하지 않는다는 에러 표시
        }
    }

    // 아이디가 존재하지 않다는 에러 메시지를 일시적으로 띄울 코루틴
    IEnumerator Error()
    {
        error.SetActive(true);
        yield return new WaitForSeconds(1.0f);
        error.SetActive(false);
    }
}
