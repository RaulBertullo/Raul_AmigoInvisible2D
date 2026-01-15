using UnityEngine;

public class ApretarL : MonoBehaviour
{
    public GameObject imagen;
    public AudioSource audioSource;


    void Start()
    {
        
       
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {

            audioSource.Play();
            imagen.SetActive(false);

            
        }
    }
}