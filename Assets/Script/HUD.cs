using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    private GameManager gameManager;
    public TextMeshProUGUI zombies;
    public TextMeshProUGUI zombiesActivosText;
    public TextMeshProUGUI velocidadZombiesText;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        zombies.text = "Zombies Muertos: " + gameManager.zombiesMuertos.ToString();
        zombiesActivosText.text = "Zombies Activos: " + ZombieSpawner.zombiesActivos + "/100";
        float velocidadBase = 1f + gameManager.zombiesMuertos * 0.02f;
        velocidadZombiesText.text = "Velocidad Zombie x" + velocidadBase.ToString("F2");
    }
}
