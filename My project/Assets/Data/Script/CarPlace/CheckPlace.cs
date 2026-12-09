using UnityEngine;

public class CheckPlace : MonoBehaviour
{
    [SerializeField] private Transform[] _carPlace;

    private GarbagaTruck _garbagaTruck = null;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.TryGetComponent(out GarbagaTruck truck) && _garbagaTruck == null && truck.IsHaveGarbage == true)
        {
            truck.SetCarPosition(_carPlace);
            _garbagaTruck = truck;
        }
        else if(collision.gameObject.TryGetComponent(out GarbagaTruck truck2) && _garbagaTruck == truck2)
        {
            _garbagaTruck = null;
        }
    }
}
