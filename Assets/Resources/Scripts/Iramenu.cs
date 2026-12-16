using UnityEngine;
using UnityEngine.SceneManagement;

public class Iramenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     public void GoMenu()
    {
       SceneManager.LoadScene("menu");
    }
    public void GoGame()
    {
        SceneManager.LoadScene("gameplay");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
