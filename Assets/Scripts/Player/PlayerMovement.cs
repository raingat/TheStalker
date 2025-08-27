using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CharacterControllerMovement))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _speed;

    private CharacterControllerMovement _movement;

    private InputReader _inputReader = new();

    private void Awake()
    {
        _movement = GetComponent<CharacterControllerMovement>();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void Move()
    {
        float horizontalMove = _inputReader.GetHorizontalMove();
        float verticalMove = _inputReader.GetVerticalMove();
        float UpDownMove = 0.0f;

        Vector3 direction = new Vector3(-horizontalMove, UpDownMove, -verticalMove);

        if (direction != Vector3.zero)
            transform.forward = direction;

        _movement.Move(direction, _speed);
    }
}
