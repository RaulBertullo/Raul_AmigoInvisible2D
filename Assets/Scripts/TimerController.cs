using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class TimerController : MonoBehaviour
{
    public int tiempoTotal = 120;
    public bool tiempoCorre = true;
    public TextMeshProUGUI timerText;

    private float contador;
    private Color colorNormal = Color.white;
    private Color colorBonus = Color.green;
    private Color colorWarning = Color.red;

    void Start()
    {
        ActualizarTexto();
    }

    void Update()
    {
        if (!tiempoCorre) return;

        contador += Time.deltaTime;

        if (contador >= 1f)
        {
            contador = 0f;
            tiempoTotal--;

            if (tiempoTotal <= 0)
            {
                tiempoTotal = 0;
                tiempoCorre = false;
                GameOver();
            }

            
            if (tiempoTotal <= 20)
            {
                timerText.color = colorWarning;
            }

            ActualizarTexto();
        }
    }

    public void AddTiempo(int extraTime)
    {
        tiempoTotal += extraTime;

        
        StartCoroutine(FlashBonus());
        ActualizarTexto();
    }

    IEnumerator FlashBonus()
    {
        timerText.color = colorBonus;
        yield return new WaitForSeconds(1f); 
       
        if (tiempoTotal > 20)
            timerText.color = colorNormal;
        else
            timerText.color = colorWarning;
    }

    void ActualizarTexto()
    {
        timerText.text = tiempoTotal.ToString("000");
    }

    void GameOver()
    {
        
        tiempoCorre = false;
        Time.timeScale = 0f; 

        
        SceneManager.LoadScene("Derrota");
    }
}