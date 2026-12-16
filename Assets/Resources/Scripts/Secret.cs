using UnityEngine;

public class secret : MonoBehaviour
{
    public string url = "https://youtu.be/dQw4w9WgXcQ?si=T4cEbreQszi2d3Af";

    public void Muajajaj()
    {
        if (!string.IsNullOrEmpty(url))
        {
            Application.OpenURL(url);
        }
    }
}