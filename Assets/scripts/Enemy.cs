using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{

    public NavMeshAgent agentEnemy;
    public GameObject destino;

    void Update()
    {
        agentEnemy.destination = destino.transform.position;
    }
}
