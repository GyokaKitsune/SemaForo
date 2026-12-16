using UnityEngine;
using System.Collections;

public class automanager : MonoBehaviour
{
    public float Velocidad = 2.5f;
    public GameObject manualsito;
    public bool Onpregunta;
    public bool flag;
    private Coroutine Coroutinewah;

   
    

    public GameObject[] bloquescolores;

    public void manualsitocontroller()
    {
        if (Onpregunta == true)
        {
            Onpregunta = false;
            manualsito.SetActive(false);
        }

    }
    private IEnumerator CorrutinaAutomatico()
    {
        
        
            EncenderRojo();
            yield return new WaitForSeconds(2.5f);
            EncenderNaranja();
            yield return new WaitForSeconds(2.5f);
            EncenderVerde();
            yield return new WaitForSeconds(2.5f);
            hahaagain();
        
    }
    public void flagalt()
    {
        if (flag == false)
        {
            flag = true;
        }
       

    }

    public void SubirVel()
    {
        Velocidad = Velocidad - 0.5f;
    }
    public void BajarVel()
    {
        Velocidad = Velocidad + 0.5f;
    }

    public void hahaagain()
    {
        StartCoroutine(CorrutinaAutomatico());
    }

    public void Automatico()
    {
        if (flag == false)
        {
            
            flagalt();
            Coroutinewah = StartCoroutine(CorrutinaAutomatico()); 
        }
    }

    public void EncenderRojo()
    {
        bloquescolores[0].SetActive(true);
        bloquescolores[1].SetActive(false);
        bloquescolores[2].SetActive(false);
    }
    public void EncenderNaranja()
    {
        bloquescolores[0].SetActive(false);
        bloquescolores[1].SetActive(true);
        bloquescolores[2].SetActive(false);
    }
    public void EncenderVerde()
    {
        bloquescolores[0].SetActive(false);
        bloquescolores[1].SetActive(false);
        bloquescolores[2].SetActive(true);
    }
    public void StopCorrutine()
    {
        StopAllCoroutines();
        Coroutinewah = null;
    }
}