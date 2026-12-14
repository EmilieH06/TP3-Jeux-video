using UnityEngine;

public interface IDestination
{
    public Vector3 Position { get; }
    public bool IsAvailable { get; }
}
