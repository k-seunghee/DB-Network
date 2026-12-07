using TMPro;
using UnityEngine;

public class LoginUIManager : MonoBehaviour
{
    [SerializeField] TMP_InputField idInputField;
    [SerializeField] TMP_InputField pwInputField;
    [SerializeField] GameObject errorTxt;

    public void Login()
    {
        UserDB db = new UserDB();

        string idTxt = idInputField.text;
        string pwTxt = pwInputField.text;

        if (!db.IDNotExist(idTxt) && db.ExistingPW(idTxt, pwTxt))
        {
            Debug.Log("성공적으로 로그인 했습니다");
            Reset();
        }
        else
        {
            errorTxt.SetActive(true);
        }
    }

    private void Reset()
    {
        idInputField.text = "";
        pwInputField.text = "";
        errorTxt.SetActive(false);
    }
}
