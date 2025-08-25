using UnityEngine;
using UnityEngine.SceneManagement;

public class Win : MonoBehaviour
{
    public Timer timer;

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
            
            Debug.Log("you win");
            if(timer != null)
            {
                timer.saveTime();
                SceneManager.LoadScene("Win");
            }
        }

    }
}
