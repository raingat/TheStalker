using UnityEngine;

public class InputReader
{
    private const string Horizontal = nameof(Horizontal);
    private const string Vertical = nameof(Vertical);

    public float GetHorizontalMove()
    {
        return Input.GetAxis(Horizontal);
    }

    public float GetVerticalMove()
    {
        return Input.GetAxis(Vertical);
    }
}
