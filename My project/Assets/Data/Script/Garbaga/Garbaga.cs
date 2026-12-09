using UnityEngine;
using DG.Tweening;
using UnityEngine.InputSystem;

public class Garbaga : MonoBehaviour
{
    private bool _isHeld = false;
    private Vector3 _startPosition;
    private int _price;

    public int Price => _price;

    private void Awake()
    {
        _price = ProjectSetting.PriceGarbage;
    }

    public void Jump(Vector3 target)
    {
        transform.DOLocalJump(target, 1f, 2, 1f).SetEase(Ease.Linear);
    }

public void PickUp()
    {
        _isHeld = true;
        
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = true;
        }

        transform.DOKill(); 
    }

    public void Drop()
    {
        _isHeld = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.isKinematic = false;
        }
    }

    private void Update()
    {
        if (_isHeld)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            transform.position = mousePos;
        }
    }
}