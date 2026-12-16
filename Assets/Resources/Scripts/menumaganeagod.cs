using UnityEngine;

public class menumaganeagod : MonoBehaviour
{
    public GameObject menusito;
    public bool Onquestionmark;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        menusito.SetActive(false);
    }

    public void Menusitocontroller()
    {
        if(Onquestionmark == false)
        {
            Onquestionmark = true;
            menusito.SetActive(true);
        }
        else
        {
            Onquestionmark = false;
            menusito.SetActive(false);
        }
    }
}   

    

