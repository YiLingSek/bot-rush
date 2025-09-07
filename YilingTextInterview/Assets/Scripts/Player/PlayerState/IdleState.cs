using UnityEngine;

public class IdleState : IPlayerState
{
    private PlayerController player;

    public void Enter(PlayerController player)
    {
        this.player = player;
        player.Animator.SetBool("isRunning", false);
    }

    public void Update() { }

    public void Exit() { }

}
