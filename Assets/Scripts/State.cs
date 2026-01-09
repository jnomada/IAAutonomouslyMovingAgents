using UnityEngine;
using UnityEngine.AI;

// ----------------------
// Base State class
public abstract class State
{
    protected GameObject npc; // Obtenemos accesso al objeto npc
    protected StateMachine stateMachine; // Obtenemos acceso a la máquina de estados

    protected NPC_AI npcAI; // Acceso al script del NPC

    public State(GameObject npc, StateMachine stateMachine) // Método construct
    {
        this.npc = npc;
        this.stateMachine = stateMachine;
        this.npcAI = npc.GetComponent<NPC_AI>();
    }

    // Métodos ciclo de vida del estado
    public virtual void Enter() { } 
    public virtual void UpdateLogic() { }
    public virtual void Exit() { }

    // Helpers

    // Miramos hacia el jugador
    protected void FaceSeeker(Transform seeker)
    {
        if (seeker == null) return; // Solo si existe el jugador

        Vector3 dir = seeker.position - npc.transform.position; // Miramos hacía él
        dir.y = 0; // Eje y se queda igual
        if (dir.sqrMagnitude < 0.01f) return; 

        // Creamos la rotación
        float rotationSpeed = 200f;
        Quaternion targetRot = Quaternion.LookRotation(dir);
        npc.transform.rotation = Quaternion.RotateTowards(
            npc.transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );
    }

    // Comprobamos si la npc ve al jugador (seeker)
    protected bool CanSeeTarget(Transform seeker)
    {
        // Obtener posición del NPC
        Vector3 origin = npc.transform.position;
        // Obtener posición del seeker
        Vector3 seekerPos = seeker.position;
        // Obtener la dirección del seeker
        Vector3 direction = (seekerPos - origin).normalized;
        // Obtenemos acceso al script del NPC

        // Comprobar distancia entre NPC y seeker / visibilty check
        float distance = Vector3.Distance(origin, seekerPos);
        if (distance > npcAI.viewDistance) return false;
        
        // Comprobar ángulo de visibilidad
        float angle = Vector3.Angle(npc.transform.forward, direction);
        if (angle > npcAI.viewAngle * 0.5f) return false;

        // Comprobar si el rayo impacta en el jugador
        Debug.DrawRay(origin, direction * distance, Color.red);
        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance))
        {
            return hit.transform == seeker;
        }
        return false;
    }
}

// Estado flee (huir)
public class FleeState : State
{
    public FleeState(GameObject npc, StateMachine stateMachine) : base(npc, stateMachine) { }

    public override void Enter() { }

    public override void UpdateLogic()
    {
        // Localizamos al jugador
        if (npcAI.seeker == null) return;
        
        if (npcAI.agent == null) return;

        // Siempre cara hacia el jugador
        FaceSeeker(npcAI.seeker);

        // Predicir posición de futuro del jugador
        Rigidbody seekerRb = npcAI.seeker.GetComponent<Rigidbody>();
        Vector3 futureSeekerPos = npcAI.seeker.position;
        if (seekerRb != null)
        {
            futureSeekerPos += seekerRb.linearVelocity * npcAI.predictionTime;
        }

        // Huir de la posición predicida
        Vector3 fleeDir = (npc.transform.position - futureSeekerPos).normalized;
        Vector3 fleeTarget = npc.transform.position + fleeDir * npcAI.fleeDistance;
        npcAI.agent.SetDestination(fleeTarget);

        // Si ya no ve al jugador se esconde de nuevo
        if (!CanSeeTarget(npcAI.seeker))
        {
            stateMachine.ChangeState(new HideState(npc, stateMachine));
        }
    }
}

// Estado hide (esconderse)
public class HideState : State
{
    public HideState(GameObject npc, StateMachine stateMachine) : base(npc, stateMachine) { }

    public override void Enter()
    {
        // Escoger un escondite aleatorio
        GameObject[] hidingSpots = GameObject.FindGameObjectsWithTag("hide");
        if (hidingSpots.Length > 0)
        {
            int rand = Random.Range(0, hidingSpots.Length);
            Vector3 target = hidingSpots[rand].transform.position; // Escogemos de forma aleatoria
            NavMeshAgent agent = npc.GetComponent<NavMeshAgent>();
            if (agent != null) agent.SetDestination(target); // Ir hacia el escondite
        }
    }

    public override void UpdateLogic()
    {
        // Ubicamos al jugador
        if (npcAI.seeker != null) FaceSeeker(npcAI.seeker);

        // Si el npc lo ve huye
        if (CanSeeTarget(npcAI.seeker))
        {
            stateMachine.ChangeState(new FleeState(npc, stateMachine));
        }
    }
}

// Estado caught (pillado) 
public class CaughtState : State
{   
    // Definimos la zona donde hay que ir una vez pillado
    Transform caughtArea;

    public CaughtState(GameObject npc, StateMachine stateMachine) : base(npc, stateMachine)
    {
        caughtArea = GameObject.FindWithTag("caught")?.transform;
    }

    public override void Enter()
    {
        // Enviamos al npc a la zona
        if (npcAI.agent != null)
        {
            npcAI.agent.ResetPath();
            if (npcAI.caughtArea != null) npcAI.agent.SetDestination(caughtArea.position);
        }

        // Cambiamos el color del NPC a rojo
        Renderer rend = npc.GetComponent<Renderer>();
        if (rend != null) rend.material.color = Color.red;
    }

    public override void UpdateLogic()
    {
        
    }
}