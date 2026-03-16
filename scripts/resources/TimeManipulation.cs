using Godot;

[GlobalClass]
public partial class TimeManipulation : Ability
{
    [Export] private string FreezeTimeInputAction = "action1";

    private bool frozen = false;


    public override void Ready( Player player ) {}

    public override void Process( Player player, double delta )
    {
        // if ( Input.IsActionJustPressed( player.InputAction + "-" + FreezeTimeInputAction ) )
        // {
            // Level level = player.GetParent<Level>();
            // if ( frozen )
            // {
                // level.EmitSignal( Level.SignalName.UnFreezeTime );
                // frozen = false;
            // }
            // else
            // {
                // level.EmitSignal( Level.SignalName.FreezeTime );
                // player.frozen = false;
                // frozen = true;
            // }
        // }
    }

    public override void PhysicsProcess( Player player, double delta ) {}
}
