using UnityEngine;

[RequireComponent(typeof(RigidbodyMovement))]
public class StalkerMovement : MonoBehaviour
{
    [SerializeField] private Player _target;

    [SerializeField] private float _speed;

    [SerializeField] private float _minDistance;

    private RigidbodyMovement _physicsMovement;

    private Rigidbody _rigidbody;

    private bool _isGrounded;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _physicsMovement = GetComponent<RigidbodyMovement>();
    }

    private void FixedUpdate()
    {
        TryFollow();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.TryGetComponent(out Ground _))
            _isGrounded = true;
    }

    private void TryFollow()
    {
        if (_isGrounded)
        {
            if (CheckDistance() > _minDistance)
            {
                Vector3 direction = (_target.transform.position - _rigidbody.position).normalized;

                _physicsMovement.Move(direction, _speed);
            }
            else
            {
                _physicsMovement.Stop();
            }
        }
    }

    private float CheckDistance()
    {
        return Vector3.Distance(_target.transform.position, _rigidbody.position);
    }
}
