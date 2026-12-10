using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] public int playerhealth;
    Rigidbody2D rb;
    [SerializeField] public TextMeshProUGUI healthText;
    [SerializeField] private string nextSceneName;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthText.text = "Health: " + playerhealth.ToString();
    }

    // Update is called once per frame
    void Update()
    {

        if (playerhealth < 0)
        {
            Die();
        }
        else if (playerhealth > 4)
        {
            SceneManager.LoadScene(nextSceneName);
        }

        healthText.text = "Health: " + playerhealth.ToString();

    }

    public void Die()
    {
        Destroy(gameObject);
    }
}

