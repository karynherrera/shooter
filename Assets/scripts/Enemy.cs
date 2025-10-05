using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{

    public NavMeshAgent agentEnemy; //migo
    public Transform[] Destinos; //patrolAreas
    public Transform playerUbication; // playerFound
    public float rango; //detection
    public int contador = 0; //patrols
    public float distanciaDestinos; //distanceDestiny

    public AudioSource sonidoObjetoCallendo;
    Vector3 direccionSonido;

    void Start()
    {
        
        playerUbication = FindAnyObjectByType<Player>().transform;
        distanciaDestinos = Vector3.Distance(transform.position, Destinos[contador].position);
        agentEnemy.destination = Destinos[contador].position;
    }

    void Update()
    {
        
        float distanciaPlayer = Vector3.Distance(transform.position, playerUbication.position); //playerDistance

        if (distanciaDestinos < 2)
        {
            agentEnemy.destination = Destinos[contador].position;
           
        }

        if (distanciaPlayer <= rango)
        {
            agentEnemy.destination = playerUbication.position;
           

        }
        else if (distanciaPlayer > rango + 3)
        {

            if (!agentEnemy.pathPending && agentEnemy.remainingDistance < 0.5f)
            {
                contador = (contador + 1) % Destinos.Length;
                agentEnemy.destination = Destinos[contador].position;

            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(agentEnemy.transform.position, rango);
    }

    private void OnTriggerStay(Collider other)
    {
        Debug.Log(other.gameObject.name);
        if (other.GetComponent<AudioSource>()!=null)

        {
            sonidoObjetoCallendo = other.GetComponent<AudioSource>();
            if (sonidoObjetoCallendo.isPlaying)
            {
                Debug.Log("que es eso? ... un rival??? O_O");
                direccionSonido = sonidoObjetoCallendo.transform.position;
            }
            
        }
    }
}
