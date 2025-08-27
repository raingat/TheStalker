using UnityEngine;

[RequireComponent(typeof(DeterminationSurfaceNormal))]
public abstract class PhysicsMovement : MonoBehaviour
{
    [SerializeField] protected float _gravityFactor;

    protected DeterminationSurfaceNormal _determinationSurfaceNormal;

    protected virtual void Awake()
    {
        _determinationSurfaceNormal = GetComponent<DeterminationSurfaceNormal>();
    }

    public abstract void Move(Vector3 direction, float speed);

    public virtual void Stop()
    {
    }
}
