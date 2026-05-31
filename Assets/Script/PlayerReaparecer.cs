using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerReaparecer : MonoBehaviour
{
    public GameObject deathUI;
    public TextMeshProUGUI textoZombiesMuertos;
    private GameManager gameManager;
    private bool isDead = false;
    public GameObject hudUI;


    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        deathUI.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Die()
    {
        if (isDead) return;
        if (hudUI != null)
            hudUI.SetActive(false);

        isDead = true;
        Time.timeScale = 0f;
        deathUI.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (textoZombiesMuertos != null)
        {
            textoZombiesMuertos.text = "Zombies eliminados: " + gameManager.zombiesMuertos;
        }
    }

    public void Reaparecer()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
