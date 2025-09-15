using UnityEngine;

public class Player_JumpState : Player_AiredState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.SetVelocity(rb.linearVelocity.x, player.jumpForce);
    }

    public override void Update()
    {
        base.Update();

        // Make sure we are not in Jump Attack State when we change to Fall State
        if (rb.linearVelocity.y < 0 && stateMachine.currentState != player.jumpAttackState) 
            stateMachine.ChangeState(player.fallState);
    }
}
