using UnityEngine;
using UnityEngine.AI;

public class MyComplexAI : MonoBehaviour
{
    [SerializeField] Transform seeker; // Player, el que busca a los NPCs
    [SerializeField] Transform caughtArea; // Cuando el NPC es "pillado" tiene que ir a esta zona
    NavMeshAgent agent;
    [SerializeField] float viewDistance = 10.0f;
    [SerializeField] float viewAngle = 90f;
    [SerializeField] float rotationSpeed = 200f;
    [SerializeField] float fleeDistance = 20f;
    [SerializeField] float predictionTime = 0.5f;
    Rigidbody seekerRb;
    bool isHidden = false;
    bool hasBeenCaught = false;
    Renderer rend;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        rend = gameObject.GetComponent<Renderer>();
        rend.material.color = Color.white;
        seekerRb = seeker.GetComponent<Rigidbody>();

        Hide();
    }

    void Update()
    {
        if (hasBeenCaught)
            return;
        
        // Siempre cara al seeker para raycast
        FaceSeeker();

        if (CanSeeTarget())
        {
            Evade(); // Si el npc ve al seeker huye
        }
        else
        {
            Hide(); // Si no le ve se esconde
        }
    }

    void GoToLocation(Vector3 location)
    {
        agent.SetDestination(location);
    }

    void Hide()
    {
        if (!isHidden)
        {
            int random = Random.Range(0,  World.Instance.GetHidingSpots().Length);
            Vector3 randomHidingSpot = World.Instance.GetHidingSpots()[random].transform.position;
            Vector3 randomHidingSpotLocation = randomHidingSpot.normalized * 10;
        
            GoToLocation(randomHidingSpotLocation);
            isHidden = true;
        }
    }

    void Evade()
    {
        // Ya no está escondido
        isHidden = false;
        // Obtenemos la velocidad del seeker
        Vector3 seekerVelocity = seekerRb.linearVelocity;
        // Calculamos la posición futura del seeker
        Vector3 futureSeekerPosition = seeker.transform.position + seekerVelocity * predictionTime;
        // Calculamos la dirección hasta la posición futura
        Vector3 fleeDir = (transform.position - futureSeekerPosition).normalized;
        // Calculamos la meta
        Vector3 fleeTarget = transform.position + fleeDir * fleeDistance;
        // Ir hacia allí
        agent.SetDestination(fleeTarget);
    }

    void Caught()
    {
        if (hasBeenCaught) return;

        hasBeenCaught = true;
        agent.SetDestination(caughtArea.transform.position);
        rend.material.color = Color.red;
    }

    bool CanSeeTarget()
    {
        // Obtener posición del NPC
        Vector3 origin = transform.position;
        // Obtener posición del seeker
        Vector3 seekerPos = seeker.transform.position;
        // Obtener la dirección del seeker
        Vector3 direction = (seekerPos - origin).normalized;

        // Comprobar distancia entre NPC y seeker / visibilty check
        float distance = Vector3.Distance(origin, seekerPos);
        if (distance > viewDistance)
            return false;

        // Comprobar ángulo de visibilidad
        float angle = Vector3.Angle(transform.forward, direction);
        if (angle > viewAngle * 0.5) 
            return false;

        // Comprobar si el rayo ve al seeker
        Debug.DrawRay(origin, direction * distance, Color.red);
        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance))
        {
            return hit.transform == seeker;
        }
        return false;
    }

    void FaceSeeker()
    {
        Vector3 direction = (seeker.transform.position - transform.position).normalized;
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, rotationSpeed * Time.deltaTime);
        }
        
    }

  void OnCollisionEnter(Collision collision)
  {
    if (collision.gameObject.CompareTag("Player"))
    {
        Caught(); // Te han pillado, ir a la zona fuera del juego
    }
    else if (collision.gameObject.CompareTag("hider"))
    {
        Hide(); // Escoger otro escondite
    }
  }

}
