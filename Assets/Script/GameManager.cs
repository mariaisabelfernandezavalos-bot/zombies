using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private int zombiesMuertosCount;
    public int zombiesMuertos { get { return zombiesMuertosCount; } }
    public void SumarZombie()
    {
        zombiesMuertosCount += 1;
        Debug.Log(zombiesMuertosCount);
    }

    // Start is called before the first frame update
    void Start()
    {
        ZombieSpawner.zombiesActivos = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
