using UnityEngine;

public class Flipper : MonoBehaviour
{
    private bool _isFacingRight = true;

    public void Flip(float direction)
    {
        if (direction > 0 && !_isFacingRight)
            Flip180();
        else if (direction < 0 && _isFacingRight)
            Flip180();
    }

    private void Flip180()
    {
        _isFacingRight = !_isFacingRight;
        transform.Rotate(0, 180, 0);
    }
}