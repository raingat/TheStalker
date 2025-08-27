using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class CharacterControllerMovement : PhysicsMovement
{
    private CharacterController _characterController;

    protected override void Awake()
    {
        base.Awake();

        _characterController = GetComponent<CharacterController>();
    }

    public override void Move(Vector3 direction, float speed)
    {
        Vector3 normal = _determinationSurfaceNormal.Project(direction.normalized);

        Vector3 offset = (normal + Vector3.down * _gravityFactor) * speed * Time.fixedDeltaTime;

        _characterController.Move(offset);
    }
}
