using Godot;

[GlobalClass]
public partial class GravityManipulation : Ability
{
    [ExportGroup("Low Gravity")]
    [Export] private string LowGravityInputAction = "action1";
    [Export] private float  LowGravityMultiplier  = 0.05f;

    [ExportGroup("High Gravity")]
    [Export] private float  HighGravityMultiplier  = 64.0f;

    private enum State { Default, LowGravity }
    private State state = State.Default;


    public override void Ready( Player player ) {}

    public override void Process( Player player, double delta ) {}

    public override void PhysicsProcess( Player player, double delta )
    {
        // if ( Input.IsActionJustPressed( player.InputAction + "-" + LowGravityInputAction ) )
        // {
            // if ( state == State.LowGravity ) Reset( player );
            // else                             DecreaseGravity( player );
        // }
//
        // if ( Input.IsActionPressed( player.InputAction + "-down" ) )
            // player.velocity.Y += HighGravityMultiplier;
    }


    // private void DecreaseGravity( Player player )
    // {
    //     player.canMove          = false;
    //     player.gravity          = player.Gravity * LowGravityMultiplier;
    //     player.airResistance    = 0.0f;
    //     player.groundResistance = 0.0f;

    //     state = State.LowGravity;
    // }

    // private void Reset( Player player )
    // {
    //     player.canMove          = true;
    //     player.gravity          = player.Gravity;
    //     player.airResistance    = player.AirResistance;
    //     player.groundResistance = player.GroundResistance;

    //     state = State.Default;
    // }
}
