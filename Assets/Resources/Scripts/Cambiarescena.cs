using UnityEngine;
using UnityEngine.SceneManagement;

public class Cambiarescena : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void GoGameplay()
    {
       SceneManager.LoadScene("gameplay");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
