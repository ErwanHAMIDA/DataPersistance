using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class S_UserLogin : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public string m_text;
    public void Login(string username)
    {
        m_text = username;
        DontDestroyOnLoad(this);
        SceneManager.LoadScene("SampleScene");
    }

    
}
