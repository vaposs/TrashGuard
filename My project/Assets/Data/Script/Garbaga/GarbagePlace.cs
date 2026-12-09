using UnityEngine;
using System;

public class GarbagePlace : MonoBehaviour
{
    public static event Action<Garbaga> OnThrowAway;

    public void SendToTrash(Garbaga garbage)
    {
        OnThrowAway?.Invoke(garbage);
    }
}