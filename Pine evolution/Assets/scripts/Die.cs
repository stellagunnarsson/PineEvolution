using UnityEngine;
using UnityEngine.SceneManagement;

public class Die : PlayerHealth
{
    Collision collision;
    int damage = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int playerhealth;
    }

    // Update is called once per frame
    void Update()
    {



    }

    public void reStart()
    {
        if (collision != null)
        {


        }
        if (playerhealth < 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }


    }

}
