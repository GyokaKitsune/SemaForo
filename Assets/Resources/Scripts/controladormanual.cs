using UnityEngine;

public class manualcontrolgod : MonoBehaviour
{
    public GameObject manualsito;
    public bool Onpregunta;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        manualsito.SetActive(true);
    }

    public void manualsitocontroller()
    {
        if(Onpregunta == false)
        {
            Onpregunta = true;
            manualsito.SetActive(true);
        }
       
    }
}   

