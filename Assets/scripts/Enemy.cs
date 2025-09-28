using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{

    public NavMeshAgent agentEnemy;
    public GameObject destino;
    public GameObject destino2;
    public Transform[] Destinos;
    Transform destiny;
    
    public Transform playerUbication;
    public float rango;

    void Start()
    {
        agentEnemy.destination = destino.transform.position;
        playerUbication = FindAnyObjectByType<Player>().transform;
    }

    void Update()
    {
        float distanciaDestinos = Vector3.Distance(transform.position, destino.transform.position);
        float distanciaPlayer = Vector3.Distance(transform.position, playerUbication.position);

        if (distanciaDestinos < 2)
        {
             agentEnemy.destination = destino2.transform.position;
            
        }

        if (distanciaPlayer < rango)
        {
            agentEnemy.destination = playerUbication.position;

        }
        else if (distanciaPlayer > rango + 3)
        {
            agentEnemy.destination = destino2.transform.position;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(agentEnemy.transform.position, rango);
    }
}
