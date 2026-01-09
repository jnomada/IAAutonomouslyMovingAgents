using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(StateMachine))]
[RequireComponent(typeof(Collider))]
public class NPC_AI : MonoBehaviour
{
    [Header("Referencias")]
    public Transform seeker;      // Jugador
    public Transform caughtArea;  // Donde va el NPC cuando se le pilla

    [Header("Settings")]
    public float viewDistance = 10f;
    public float viewAngle = 90f;
    public float fleeDistance = 20f;
    public float rotationSpeed = 200f;
    public float predictionTime = 0.5f;

    // Components
    [HideInInspector] public NavMeshAgent agent;
    [HideInInspector] public StateMachine fsm;
    [HideInInspector] public Renderer rend;

    void Awake()
    {
        // Obtener componentes
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false; // La rotación la manejamos nostros

        fsm = GetComponent<StateMachine>();
        rend = GetComponent<Renderer>();

        // Obtener acceso al objeto jugador
        if (seeker == null)
            seeker = GameObject.FindWithTag("Player")?.transform;

        // El color por defecto del NPC
        if (rend != null) rend.material.color = Color.white;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Si el NPC toca al jugador cambiamos al estado "pillado"
        if (collision.gameObject.CompareTag("Player"))
        {
            fsm.OnCaught();
        }
    }

}

