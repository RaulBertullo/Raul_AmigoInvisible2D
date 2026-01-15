using UnityEngine;

public class SpawnerTrigger : MonoBehaviour
{
    public SpawnerController spawnerController;
    public int spawnerIndex;   
    public TimerController timerController;
    public int bonusTiempo = 20;
    private bool usado = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (usado) return; 
        if (!other.CompareTag("Player")) return;

       
        spawnerController.SetSpawnerActual(spawnerIndex);

        
        if (timerController != null)
            timerController.AddTiempo(bonusTiempo);

        usado = true;


    }
}