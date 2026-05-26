using UnityEngine;

[RequireComponent(typeof(Animator))]
public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void PlayMove()
    {
        _animator.SetTrigger(SpeedHash);
    }

    public void PlayJump()
    {
        _animator.SetTrigger(IsGroundedHash);
    }
}