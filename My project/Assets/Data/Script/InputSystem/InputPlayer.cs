using UnityEngine;
using UnityEngine.InputSystem;

public class InputPlayer : MonoBehaviour
{
    [SerializeField] private LayerMask _trashLayer;
    [SerializeField] private LayerMask _trashZoneLayer;
    private Input _inputActions;
    private Garbaga _heldGarbage = null; 

    private void Awake()
    {
        _inputActions = new Input();
        _inputActions.Enable();
    }
    private void OnEnable()
    {
        _inputActions.InputSystem.LeftMouseButton.performed += LeftClick;
        _inputActions.InputSystem.RightMouseButton.performed += RightClick;

    }

    private void OnDisable()
    {
        _inputActions.InputSystem.LeftMouseButton.performed -= LeftClick;
        _inputActions.InputSystem.RightMouseButton.performed -= RightClick;
    }

private void LeftClick(InputAction.CallbackContext callbackContext)
    {
        if (_heldGarbage != null) return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Collider2D hitCollider = Physics2D.OverlapPoint(mousePos, _trashLayer);

        if (hitCollider != null)
        {

            Debug.Log("Кликнули по: " + hitCollider.name); // <--- ВОТ ЭТО ГЛАВНОЕ

            if (hitCollider.TryGetComponent(out Garbaga garbaga))
            {
                _heldGarbage = garbaga;
                _heldGarbage.PickUp();
            }
        }
    }

private void RightClick(InputAction.CallbackContext callbackContext)
{
    if (_heldGarbage == null) return;

    Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

    Collider2D hitCollider = Physics2D.OverlapPoint(mousePos,_trashZoneLayer);

    if (hitCollider != null)
    {
        if (hitCollider.TryGetComponent(out GarbagePlace place))
        {
            place.SendToTrash(_heldGarbage);
            Debug.Log("+==");
            _heldGarbage = null; 
            return;
        }
    }

    _heldGarbage.Drop();
    _heldGarbage = null;
}
}
