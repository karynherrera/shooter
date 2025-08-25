using UnityEngine;

public class PanelZoneTrigger : MonoBehaviour
{
    public GameObject panelZone;

    public void OnTriggerEnter(Collider collision)
    {
        if (collision.CompareTag("Player"))
        {
           
            if (panelZone != null)
            {
                panelZone.SetActive(true);
                Destroy(panelZone,1.5f);
            }
        }

    }
}
