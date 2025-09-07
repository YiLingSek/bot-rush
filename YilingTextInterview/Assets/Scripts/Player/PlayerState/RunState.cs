using UnityEngine;

public class RunState : IPlayerState
{
    private PlayerController player;

    public void Enter(PlayerController player)
    {
        this.player = player;
        player.Animator.SetBool("isRunning", true);
    }

    public void Update() { }

    public void Exit()
    {
        player.Animator.SetBool("isRunning", false);
    }

}
