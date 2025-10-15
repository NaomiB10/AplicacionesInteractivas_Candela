using UnityEngine;
using UnityEngine.InputSystem;

public class Move : MonoBehaviour
{
    private Vector2 m_Movement;
    private MyActions m_Actions;
    private void Awake()
    {
        m_Actions = new MyActions();
    }
    public void OnMove(InputAction.CallbackContext context)
  {
      m_Movement = context.ReadValue<Vector2>();
  }

    private void OnEnable()
    {
        m_Actions.Player.Enable();
        m_Actions.Player.Move.performed += OnMove;
    }

    private void OnDisable()
    {
        m_Actions.Player.Disable();
        m_Actions.Player.Move.performed -= OnMove;
    }
}

   