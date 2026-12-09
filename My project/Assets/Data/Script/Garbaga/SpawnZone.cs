using UnityEngine;

public class SpawnZone : MonoBehaviour
{
    [SerializeField] private BoxCollider2D _boxCollider2D;

    public BoxCollider2D TakeZone()
    {
        return _boxCollider2D;
    }
}
