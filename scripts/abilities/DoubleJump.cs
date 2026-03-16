using Godot;

[GlobalClass]
public partial class DoubleJump : Ability
{
    [Export] private bool  AutoDoubleJump         = true;
    [Export] private float AutoDoubleJumpCooldown = 0.5f;

    private bool  canDoubleJump = false;
    private float cooldown;


    public override void Ready( Player player ) { cooldown = AutoDoubleJumpCooldown; }

    public override void Process( Player player, double delta ) {}

    public override void PhysicsProcess( Player player, double delta )
    {
        if ( player.IsOnFloor() ) canDoubleJump = true;
        if ( player.canJump || canDoubleJump == false ) return;

        cooldown -= (float)delta;

        bool doubleJump = false;
        doubleJump |= Input.IsActionJustPressed( player.InputAction + "-jump" );
        doubleJump |= AutoDoubleJump && ( cooldown <= 0.0f );

        if ( doubleJump )
        {
            player.canJump = true;
            canDoubleJump  = false;
            cooldown       = AutoDoubleJumpCooldown;
        }
    }
}
