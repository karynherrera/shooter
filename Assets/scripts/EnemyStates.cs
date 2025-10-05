using UnityEngine;
using UnityEngine.AI;

public class EnemyStates : MonoBehaviour
{
    // --- ESTADOS DEL ENEMIGO ---
    public enum ENEMY_STATE
    {
        Idle, // Patrullando entre puntos
        Walk   // Persiguiendo al jugador
    }

    // --- VARIABLES (manteniendo tus nombres originales) ---
    [Header("Referencias")]
    public NavMeshAgent agentEnemy;      // El componente NavMeshAgent para moverse
    public Transform playerUbication;    // La posición del jugador
    public Transform[] Destinos;         // Los puntos de patrullaje

    [Header("Parámetros de IA")]
    public float rango = 10f;            // Rango para detectar al jugador
    public ENEMY_STATE currentEnemyState;// El estado actual del enemigo

    // --- VARIABLES PRIVADAS ---
    private int contador = 0; // Índice del punto de patrullaje actual


    public AudioSource sonidoObjetoCallendo;
    Vector3 direccionSonido;

    void Start()
    {
        // Busca automáticamente al jugador al iniciar
        if (playerUbication == null)
        {
            playerUbication = FindObjectOfType<Player>().transform;
        }

        // --- Estado Inicial ---
        // El enemigo siempre comenzará patrullando
        currentEnemyState = ENEMY_STATE.Idle;
        // Le decimos que se mueva al primer punto de patrulla
        agentEnemy.destination = Destinos[contador].position;
    }

    void Update()
    {
        // El corazón de la máquina de estados.
        // Llama al método correspondiente según el estado actual.
        switch (currentEnemyState)
        {
            case ENEMY_STATE.Idle:
                HandlePatrolState();
                break;
            case ENEMY_STATE.Walk:
                HandleChaseState();
                break;
        }
    }

    // --- LÓGICA DE LOS ESTADOS ---

    private void HandlePatrolState()
    {
        // --- 1. Revisar Transiciones ---
        // ¿El jugador entró en el rango de detección?
        float distanciaPlayer = Vector3.Distance(transform.position, playerUbication.position);
        if (distanciaPlayer <= rango)
        {
            // Si es así, cambiamos al estado de persecución
            currentEnemyState = ENEMY_STATE.Walk;
            return; // Salimos para procesar el nuevo estado en el siguiente frame
        }

        // --- 2. Ejecutar Lógica del Estado ---
        // Si el enemigo llegó a su destino de patrulla...
        if (!agentEnemy.pathPending && agentEnemy.remainingDistance < 0.5f)
        {
            // ...elegimos el siguiente punto de la lista.
            contador = (contador + 1) % Destinos.Length;
            agentEnemy.destination = Destinos[contador].position;
        }
    }

    private void HandleChaseState()
    {
        // --- 1. Revisar Transiciones ---
        // ¿El jugador se escapó del rango de detección?
        float distanciaPlayer = Vector3.Distance(transform.position, playerUbication.position);
        if (distanciaPlayer > rango)
        {
            // Si se escapó, volvemos a patrullar
            currentEnemyState = ENEMY_STATE.Idle;
            // Hacemos que vuelva al punto de patrulla actual
            agentEnemy.destination = Destinos[contador].position;
            return; // Salimos
        }

        // --- 2. Ejecutar Lógica del Estado ---
        // Mientras esté persiguiendo, su único objetivo es el jugador.
        agentEnemy.destination = playerUbication.position;
    }


    // Dibuja la esfera de detección en el editor para que sea fácil de visualizar
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rango);
    }

    private void OnTriggerStay(Collider other)
    {
      
        if (other.GetComponent<AudioSource>() != null)

        {
            sonidoObjetoCallendo = other.GetComponent<AudioSource>();
            if (sonidoObjetoCallendo.isPlaying)
            {
                Debug.Log("que es eso? ... un rival??? O_O");
                direccionSonido = sonidoObjetoCallendo.transform.position;
                agentEnemy.destination = direccionSonido;
            }

        }
    }
}