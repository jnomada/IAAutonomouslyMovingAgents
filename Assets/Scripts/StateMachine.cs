using UnityEngine;

// State Machine
public class StateMachine : MonoBehaviour
{
    private State currentState;

    void Start()
    {
        // Entramos en el primer estado 
        currentState = new HideState(gameObject, this); 
        currentState.Enter();
    }

    void Update()
    {
        currentState?.UpdateLogic();
    }

    public void ChangeState(State newState)
    {
        // Cambiamos de estado
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    // Llamado desde collisión
    public void OnCaught()
    {
        ChangeState(new CaughtState(gameObject, this));
    }
}
