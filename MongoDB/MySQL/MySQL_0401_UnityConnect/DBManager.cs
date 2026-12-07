using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MySql.Data;
using MySql.Data.MySqlClient;
using UnityEngine.Rendering;

public class DBManager : MonoBehaviour
{
    public static DBManager instance = null;   // 싱글톤 생성

    // 인스펙터에서 필요할 때 변경가능하도록 
    [SerializeField] string source = "localhost";
    [SerializeField] string database = "test";
    [SerializeField] string id = "root";
    [SerializeField] string pw = "0000";

    private string conString;
    private string userId = null;   // null : 아직 로그인 성공을 못해서, 유저 아이디가 지정되지 않았다

    void Awake()
    {
        instance = this;

        conString = "Data "; // 한칸 꼭 뛰어야 함.
        conString += "source=" + source + ";";
        conString += "database=" + database + ";";
        conString += "user id=" + id + ";";
        conString += "password=" + pw + ";";
    }

    void Start()
    {
        /****************************************************************************************************
        try
        {
            string conString = "Data "; // 한칸 꼭 뛰어야 함.
            conString += "source=" + source + ";";
            conString += "database=" + database + ";";
            conString += "user id=" + id + ";";
            conString += "password=" + pw + ";";

            Debug.Log("MySql Connection String : " + conString);

            //MySqlConnection con = new MySqlConnection(conString); // 방법 ①
            MySqlConnection con = new MySqlConnection();           // 방법 ②
            con.ConnectionString = conString;

            con.Open();

            Debug.Log("MySql 열기 성공");

            //string sql = "select count(*) from member;";
            string sql = "select id, name from member;";


            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader rd = cmd.ExecuteReader();

            while (rd.Read() == true)
            {
                Debug.Log("id " + rd[1]);   // 인덱스는 넘어오는 표에 따라 달라진다. *로 받아오면 0~6까지가 있고, id, name만 받아오면 0, 1만 존재하고,  *로 받았을 때는 name의 인덱스가 0이었지만 *로 받았을 때와 다르게 name은 1번 인덱스를 갖게 된다.
            }


            // sql 문장 실행... 결과 얻고 
            con.Close();

        }
        catch (MySqlException e)
        {
            Debug.Log("MySql 오류 : " + e.Message);
        }
        ****************************************************************************************************/
    }

    void Update()
    {

    }

    public string UserId { get { return userId; } }

    // 데이터베이스 활용 함수
    public bool Login(string id_, string pw_)
    {
        try
        {
            MySqlConnection con = new MySqlConnection(conString);
            con.Open();

            string sql = "select count(*) from member where id='" + id_ + "' and pass='" + pw_ + "';";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader rd = cmd.ExecuteReader();

            rd.Read();

            int count = rd.GetInt32(0);

            con.Close();

            if (count == 1)
            {
                userId = id_;   // 게임에서 사용할 로그인 아이디 저장하기
                return true;    // 로그인 성공
            }
            else
            {
                return false;   // 로그인 실패
            }
        }
        catch (MySqlException e)
        {
            Debug.Log("Login Error : " + e.Message);
        }

        return false;
    }


    public bool CheckId(string id_) // 아이디는 게임 도중에도 필요한 반면, 비밀번호는 로그인 후 필요가 없다.
    {
        try
        {
            MySqlConnection con = new MySqlConnection(conString);
            con.Open();

            string sql = "select count(*) from member where id='" + id_ + "';";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataReader rd = cmd.ExecuteReader();

            rd.Read();

            int count = rd.GetInt32(0);
            con.Close();

            if (count == 1)  // 이미 동일한 아이디가 데이터베이스에 있음.
            {
                return true;
            }
            else  // 동일한 아이디가 없음.
            {
                return false;
            }
        }
        catch (MySqlException e)
        {
            Debug.Log("중복체크 Error : " + e.Message);
        }

        return true;    // 이미 동일한 아이디가 있을 때와 동일하게, 더이상 실행하지 못하도록
    }


    public bool SignUP(string id, string pw, string name)
    {
        if (CheckId(id) != true) // 중복된 아이디가 아닌지 다시 한번 체크
        {
            try
            {
                MySqlConnection con = new MySqlConnection(conString);
                con.Open();

                string sql = "insert into member set id='" + id + "', pass='" + pw + "', name='" + name + "';";

                MySqlCommand cmd = new MySqlCommand(sql, con);

                int ret = cmd.ExecuteNonQuery();

                con.Close();

                if (ret == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (MySqlException e)
            {
                Debug.Log("회원가입 에러 : " + e.Message);
            }
        }
        return false;
    }
}