using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

public class SignUpUIManager : MonoBehaviour
{
    [Header("필드")]
    [SerializeField] TMP_InputField idInputField;   // ID 입력 필드
    [SerializeField] TMP_InputField pwInputField;   // PW 입력 필드
    [SerializeField] TMP_InputField rePwInputField; // PW 재입력 필드
    [SerializeField] TMP_InputField nameInputField; // 이름 입력 필드
    
    [SerializeField] TextMeshProUGUI errorTxt;

    // 입력 문자열
    string idTxt;
    string pwTxt;
    string rePwTxt;
    string nameTxt;

    // 이전에 입력된 문자열 저장하는 변수
    string previousIdTxt = "";
    string previousPwTxt = "";
    string previousRePwTxt = "";
    string previousNameTxt = "";

    // 에러, 중복, 비밀번호가 같은지 확인
    bool duplicateCheck = false;
    bool pwSame = false;
    bool noErrorId = false;
    bool noErrorPw = false;
    bool noErrorName = false;
    
    private void Start()
    {
        // 입력필드에 함수 추가
        idInputField.onEndEdit.AddListener(delegate { InputId(); });
        pwInputField.onEndEdit.AddListener(delegate { InputPw(); });
        rePwInputField.onEndEdit.AddListener(delegate { InputRePw(); });
        nameInputField.onEndEdit.AddListener(delegate { InputName(); });
    }

    // 아이디 입력받기
    void InputId()
    {
        idTxt = idInputField.text;  // idTxt를 입력받은 문자열로

        // 아이디가 변경되었는지 검사하고 변경된 경우 중복 체크 플래그를 초기화
        if (idTxt != previousIdTxt)
        {
            duplicateCheck = false; // 중복 체크 초기화
            noErrorId = false;  // 에러 플래그 초기화

            // 변경된 아이디를 previousIdTxt에 저장
            previousIdTxt = idTxt;
        }

        // 아이디 길이 확인
        if (idTxt.Length < 8 || idTxt.Length > 12)
        {
            StartCoroutine(ErrorText("ID는 8~12글자 사이여야 합니다.", Color.red));   // 경고 메시지를 빨간색으로 띄움
        }
        else if (!Regex.IsMatch(idTxt, "^[a-zA-Z0-9]*$"))  // ID 구성 확인 (알파벳과 숫자만 포함하도록)
        {
            StartCoroutine(ErrorText("ID는 알파벳과 숫자만 포함할 수 있습니다.", Color.red));   // 경고 메시지를 빨간색으로 띄움

        }
        else if (char.IsDigit(idTxt[0]))  // 첫 글자가 숫자인지 확인
        {
            StartCoroutine(ErrorText("ID의 첫 글자는 숫자일 수 없습니다.", Color.red));  // 경고 메시지를 빨간색으로 띄움
        }
        else
        {
            noErrorId = true;   // 문제사항이 없다고 표시
        }

        //Regex regUserID = new Regex(@"^[a-z|A-Z][a-z|A-Z|0-9]{7,11}$");

        //if (regUserID.IsMatch(idTxt))
        //{
        //    noErrorId = true;
        //}
        //else
        //{
        //    StartCoroutine(ErrorText("잘못된 아이디 입력입니다.\r\n아이디는 소문자 알파벳, 대문자 알파벳, 숫자를 이용해서 8 ~ 12자로 입력해야 합니다. \r\n맨 첫글자는 숫자가 올 수 없습니다.", Color.red));
        //}
    }

    // 비밀번호 입력받기
    void InputPw()
    {
        pwTxt = pwInputField.text;  // pwTxt를 입력받은 문자열로

        // 비밀번호가 변경되었는지 확인하고, 변경된 경우 에러 플래그 초기화
        if (pwTxt != previousPwTxt)
        {
            if (pwSame) pwSame = false; // 만약 변경 전에 2개의 비번이 같았다면, 지금은 변경했기 때문에, 같지 않다고 표시
            noErrorPw = false;          // 에러 플래그 초기화

            // 변경된 비밀번호를 previousPwTxt에 저장
            previousPwTxt = pwTxt;
        }
        // 비밀번호 길이 확인
        if (pwTxt.Length < 8 || pwTxt.Length > 12)
        {
            StartCoroutine(ErrorText("비밀번호는 8~12글자 사이여야 합니다.", Color.red)); // 경고 메시지를 빨간색으로 띄움
        }
        // 비밀번호 구성 확인 ( 숫자 + 알파벳 + !@#$%^& )
        else if (!Regex.IsMatch(pwTxt, "^[A-Za-z0-9!@#$%^&]*$"))
        {
            StartCoroutine(ErrorText("비밀번호는 알파벳, 숫자, 특수문자(!@#$%^&)만 포함할 수 있습니다.", Color.red));  // 경고 메시지를 빨간색으로 띄움
        }
        else
        {
            noErrorPw = true;   // 문제사항 없다고 표시
        }

        // 변경 후
        //Regex reg = new Regex("^[a-z|A-Z|0-9|!|@|#|$|%|^|&]{8,12}$");

        //if (reg.IsMatch(pwTxt))
        //{
        //    noErrorPw = true;
        //}
        //else
        //{
        //   StartCoroutine(ErrorText("비밀번호는 알파벳 소문자, 대문자와 숫자, !@#$%^&를 조합하여 8~12글자 이내로 입력하셔야 합니다.", Color.red));
        //}
    }

    // 비밀번호 재입력받기
    void InputRePw()
    {
        rePwTxt = rePwInputField.text;  // rePwTxt를 입력받은 문자열로

        // 비밀번호가 변경되었는지 확인
        if (rePwTxt != previousRePwTxt)
        {
            if(pwSame) pwSame = false;  // 변경 전에 만약 두 비밀번호가 같았다면 변경했기 때문에 지금은 같지 않다고 표시

            // 변경된 비밀번호를 previousRePwTxt에 저장
            previousRePwTxt = rePwTxt;
        }

        // 비밀번호가 비어있거나 비밀번호에 에러가 있는데도, 재입력 비밀번호를 입력하려고 할 때의 함수
        if (!string.IsNullOrEmpty(rePwTxt))
        {
            if (string.IsNullOrEmpty(pwTxt) || !noErrorPw)  // 만약 비밀번호가 비어있거나 에러가 있는데도 입력하려고 하면,
            {
                StartCoroutine(ErrorText("비밀번호를 먼저 입력해주세요.", Color.red));  // 경고 메시지를 빨간색으로 띄움
                rePwInputField.text = "";   // 입력된 값 초기화
            }
            else if (pwTxt != rePwTxt)  // 사용할 비밀번호와 일치하는지 검사
            {
                StartCoroutine(ErrorText("비밀번호가 일치하지 않습니다.", Color.red));  // 경고 메시지를 빨간색으로 띄움
            }
            else
            {
                pwSame = true;  // 둘이 같다고 표시
            } 
        }
    }

    // 이름 입력받기
    void InputName()
    {
        nameTxt = nameInputField.text;  // nameTxt를 입력받은 문자열로

        // 이름이 변경되었는지 확인하고, 변경된 경우 에러 플래그 초기화
        if (nameTxt != previousNameTxt)
        {
            noErrorName = false;        // 에러 플래그 초기화
            previousNameTxt = nameTxt;  // 변경된 이름을 previousNameTxt에 저장
        }
        // 이름 길이 확인
        if (nameTxt.Length < 2 || nameTxt.Length > 10)
        {
            StartCoroutine(ErrorText("이름은 2~10글자 사이여야 합니다.", Color.red)); // 경고 메시지를 빨간색으로 띄움
        }
        else
        {
            noErrorName = true; // 문제사항이 없음을 표시
        }

        // 정규식
        //Regex reg = new Regex("^[a-z|A-Z|0-9|가-힣]{2,10}$");  // 한글 범위 : 가-힣 => 만약 자음만 또는 모음만도 받게 하고 싶으면 [ㄱ-ㅎ|ㅏ-ㅣ|가-힣]

        //if (reg.IsMatch(nameTxt))
        //{
        //    noErrorName = true; // 문제사항이 없음을 표시
        //}
        //else
        //{
        //    StartCoroutine(ErrorText("잘못된 이름입니다.", Color.red));
        //}
    }

    // 중복 체크
    public void DuplicateCheck()
    {
        UserDB db = new UserDB();

        if (noErrorId)  // 아이디에 문제사항이 없을 때,
        {
            if (db.IDNotExist(idTxt))   // 동일 아이디가 존재하지 않으면
            {
                StartCoroutine(ErrorText("사용 가능한 아이디입니다.", Color.gray));    // 회색으로 사용 가능한 아이디라고 알려줌

                duplicateCheck = true;  // 중복 확인 했다고 표시
            }
            else  // 아이디가 이미 존재하면
            {
                StartCoroutine(ErrorText("이미 존재하는 아이디입니다.", Color.red));    // 경고 메시지를 빨간색으로 띄움

                duplicateCheck = false;  // 중복 확인 안되었다고 표시
            }
        }
    }

    // 가입하기 => 버튼에 들어갈 함수
    public void SignUpBtn()
    {
        UserDB db = new UserDB();

        // 중복 확인 여부, 비밀번호 일치 여부, 이름에 오류 없는지 여부를 확인 후 회원가입을 할 수 있음.
        if (!duplicateCheck) StartCoroutine(ErrorText("아이디 중복확인을 해주세요.", Color.black)); 
        else if (!pwSame) StartCoroutine(ErrorText("비밀번호가 일치하지 않습니다.", Color.black));   
        else if (!noErrorName) StartCoroutine(ErrorText("이름을 다시 입력해주세요", Color.black));   
        else  // 모든 조건을 만족하면    
        {
            db.Register(idTxt, pwTxt, nameTxt); // 가입
            Reset();                            // 입력값들 초기화
        }
    }

    // 경고 메시지 일정 시간 띄우는 함수
    IEnumerator ErrorText(string message, Color color)
    {
        errorTxt.gameObject.SetActive(true);    // 경고 메시지 오브젝트를 활성화
        errorTxt.text = message;
        errorTxt.color = color;
        yield return new WaitForSeconds(2.0f);  // time만큼 시간이 지난 후
        errorTxt.gameObject.SetActive(false);   // 경고 메시지 오브젝트를 비활성화
    }

    // 초기화 함수
    private void Reset() 
    {
        idInputField.text = "";   
        pwInputField.text = "";  
        rePwInputField.text = ""; 
        nameInputField.text = ""; 

        noErrorId = false;
        noErrorPw = false;
        noErrorName = false;
        duplicateCheck = false;         
        pwSame = false;

        errorTxt.gameObject.SetActive(false);
    }
}
