using UnityEngine;
using UnityEngine.SceneManagement;

public class targetCounter : MonoBehaviour
{
    public Transform contenedorTargets;
    private int currentTargets;
    public Timer timer;

    void Update()
    {
        if (contenedorTargets != null)
        {
            currentTargets = contenedorTargets.childCount;
            Debug.Log("Targets restantes: " + currentTargets);

            if (currentTargets == 0)
            {
                Debug.Log("Ganaste");
                //this.enabled = false;
                if (timer != null)
                {
                    timer.saveTime();
                    SceneManager.LoadScene("Win");
                }
            }
        }

    }
    public int cantidadTargets()
    {
        return currentTargets;
    }
}
