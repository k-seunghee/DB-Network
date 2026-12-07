using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class NewPwUIManager : MonoBehaviour
{
    [Header("필드")]
    [SerializeField] TMP_InputField idInputField;      // ID 입력 필드
    [SerializeField] TMP_InputField pwInputField;      // 기존 PW 입력 필드
    [SerializeField] TMP_InputField newPwInputField;   // 새로운 PW 입력 필드
    [SerializeField] TMP_InputField reNewPwInputField; // 새로운 PW 재입력 필드

    [Header("경고 메시지")]
    [SerializeField] TextMeshProUGUI idErrotTxt;
    [SerializeField] TextMeshProUGUI pwErrotTxt;
    [SerializeField] TextMeshProUGUI newPwErrotTxt;
    [SerializeField] TextMeshProUGUI reNewPwErrorTxt;

    string idTxt;
    string pwTxt;
    string newPwTxt;
    string reNewPwTxt;

    string previousIdTxt = "";
    string previousNewPwTxt = "";
    string previousReNewPwTxt = "";

    bool isHaveID;  // 아이디가 존재하는지 여부
    bool pwCheck;   // 기존의 비밀번호가 맞았으면
    bool noErrorPw = false;  // 새로운 비밀번호에 문제가 있는지 플래그
    bool pwSame = false;     // 새로운 비밀번호와 재입력 비밀번호가 같은지 플래그

    UserDB db;

    private void Start()
    {
        db = new UserDB();

        idInputField.onEndEdit.AddListener(delegate { InputId(); });
        pwInputField.onEndEdit.AddListener(delegate { InputPw(); });
        newPwInputField.onEndEdit.AddListener(delegate { InputNewPw(); });
        reNewPwInputField.onEndEdit.AddListener(delegate { InputReNewPw(); });
    }

    void InputId()
    {
        idTxt = idInputField.text;

        if (idTxt != previousIdTxt)
        {
            if (pwCheck) pwCheck = false;    // 원래 비밀번호가 맞았었으나, 아이디를 바꾸면 비밀번호도 틀렸다고 표시
            previousIdTxt = idTxt;
            if(isHaveID) isHaveID = false;
        }

        if (!db.IDNotExist(idTxt))
        {
            isHaveID = true;
        }
        else
        {
            isHaveID = false;
            StartCoroutine(ErrorText(idErrotTxt, "해당 아이디가 존재하지 않습니다.")); //에러 메시지 활성화
        }
    }

    void InputPw()
    {
        pwTxt = pwInputField.text;

        if (!string.IsNullOrEmpty(pwTxt))
        {
            if (!isHaveID)
            {
                StartCoroutine(ErrorText(pwErrotTxt, "아이디를 먼저 입력해주세요."));
                pwInputField.text = ""; // 입력된 값 초기화
            }
            else
            {
                if (!db.ExistingPW(idTxt, pwTxt))
                {
                    StartCoroutine(ErrorText(pwErrotTxt, "비밀번호가 틀렸습니다."));
                }
                else
                {
                    pwCheck = true;
                }
            }
        }
    }

    void InputNewPw()
    {
        newPwTxt = newPwInputField.text;

        // 비밀번호가 변경되었는지 검사하고 변경된 경우 에러가 없는지 체크 초기화
        if (newPwTxt != previousNewPwTxt)
        {
            noErrorPw = false;

            // 변경된 비밀번호를 previousPwTxt에 저장
            previousNewPwTxt = newPwTxt;
        }

        if (!string.IsNullOrEmpty(newPwTxt))
        {
            if (!string.IsNullOrEmpty(pwTxt))
            {
                if (pwCheck)
                {
                    if (newPwTxt.Length < 8 || newPwTxt.Length > 12)
                    {
                        StartCoroutine(ErrorText(newPwErrotTxt, "비밀번호는 8~12글자 사이여야 합니다."));
                    }
                    else if (!Regex.IsMatch(newPwTxt, "^[A-Za-z0-9!@#$%^&]*$"))
                    {
                        StartCoroutine(ErrorText(newPwErrotTxt, "비밀번호는 알파벳, 숫자, 특수문자(!@#$%^&)만 포함할 수 있습니다."));
                    }
                    else if(pwTxt == newPwTxt)
                    {
                        StartCoroutine(ErrorText(newPwErrotTxt, "현재 비밀번호와 일치하는 비밀번호는 사용할 수 없습니다."));
                    }
                    else
                    {
                        noErrorPw = true;
                    }
                }
                else
                {
                    StartCoroutine(ErrorText(newPwErrotTxt, "기존의 비밀번호가 틀렸습니다."));
                }
            }
            else
            {
                StartCoroutine(ErrorText(newPwErrotTxt, "기존의 비밀번호를 입력해주세요."));
                newPwInputField.text = "";
            }
        }
    }

    void InputReNewPw()
    {
        reNewPwTxt = reNewPwInputField.text;

        // 비밀번호가 변경되었는지 검사하고 변경된 경우 에러가 없는지 체크 초기화
        if (reNewPwTxt != previousReNewPwTxt)
        {
            pwSame = false;

            // 변경된 비밀번호를 previousPwTxt에 저장
            previousReNewPwTxt = reNewPwTxt;
        }

        // 비밀번호가 비어있거나 비밀번호에 에러가 있는 경우 재입력 비밀번호를 입력하려고 할 때,
        if (!string.IsNullOrEmpty(reNewPwTxt))
        {
            if (string.IsNullOrEmpty(newPwTxt) || !noErrorPw)
            {
                StartCoroutine(ErrorText(reNewPwErrorTxt, "새로운 비밀번호를 먼저 입력해주세요."));
                reNewPwInputField.text = "";   // 입력된 값 초기화
            }
            // 원래 비밀번호와 일치하는지 검사
            else if (newPwTxt != reNewPwTxt)
            {
                StartCoroutine(ErrorText(reNewPwErrorTxt, "새로운 비밀번호와 일치하지 않습니다."));
            }
            else
            {
                pwSame = true;
            }
        }
    }

    // 변경하기 버튼에 들어갈 함수
    public void ChangePw()
    {
        if (isHaveID && pwSame) // 2개의 비밀번호가 같으면
        {
            db.NewPwSave(idTxt, newPwTxt);
            Reset();
        }
    }

    IEnumerator ErrorText(TextMeshProUGUI text, string message)
    {
        text.gameObject.SetActive(true);
        text.text = message;
        yield return new WaitForSeconds(2);
        text.gameObject.SetActive(false);
    }

    private void Reset()
    {
        idInputField.text = "";
        pwInputField.text = "";
        newPwInputField.text = "";
        reNewPwInputField.text = "";

        isHaveID = false;
        pwCheck = false;
        noErrorPw = false;
        pwSame = false;
    }
}
