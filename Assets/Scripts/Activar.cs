using UnityEngine;

public class Activar : MonoBehaviour
{
    public GameObject plataforma;
    void Start()
    {
        plataforma.SetActive(false);  
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            plataforma.SetActive(true);
        }
    }
}
