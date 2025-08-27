using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RigidbodyMovement : PhysicsMovement
{
    private Rigidbody _rigidbody;

    protected override void Awake()
    {
        base.Awake();

        _rigidbody = GetComponent<Rigidbody>();
    }

    public override void Move(Vector3 direction, float speed)
    {
        Vector3 normalAlongSurface = _determinationSurfaceNormal.Project(direction);

        Vector3 offset = (normalAlongSurface + Vector3.down * _gravityFactor) * speed * Time.fixedDeltaTime;

        _rigidbody.Move(_rigidbody.position + offset, Quaternion.identity);
    }

    public override void Stop()
    {
        _rigidbody.velocity = Vector3.zero;
    }
}
