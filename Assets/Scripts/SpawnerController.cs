using UnityEngine;

public class SpawnerController : MonoBehaviour
{
    public GameObject[] spawners; 
    private int actual = 0; 

    void Start()
    {
        // Guardamos los hijos
        spawners = new GameObject[transform.childCount];
        for (int i = 0; i < spawners.Length; i++)
        {
            spawners[i] = transform.GetChild(i).gameObject;
        }
    }

    
    public Vector2 GetCurrentSpawnPosition()
    {
        return spawners[actual].transform.position;
    }

   
    public void SetSpawnerActual(int index)
    {
        if (index < 0 || index >= spawners.Length) return;

        actual = index; 
    }
}
