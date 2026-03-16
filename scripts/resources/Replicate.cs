using Godot;

[GlobalClass]
public partial class Replicate : Ability
{
    [Export] private string ReplicateInputAction = "action1";
    [Export] private string SwitchInputAction    = "action2";

    private bool replicated = false;
    private bool switched   = false;

    private Player replica;


    public override void Ready( Player player ) {}

    public override void Process( Player player, double delta )
    {
        // if ( switched ) { switched = false; return; }
//
        // if ( Input.IsActionJustPressed( player.InputAction + "-" + ReplicateInputAction ) )
        // {
            // if ( replicated ) DeleteReplica( player );
            // else              CreateReplica( player );
        // }
//
        // if ( Input.IsActionJustPressed( player.InputAction + "-" + SwitchInputAction ) )
            // if ( replicated )
                // SwitchReplica( player );
    }

    public override void PhysicsProcess( Player player, double delta ) {}


    // private void CreateReplica( Player player )
    // {
    //     replica = (Player)player.Duplicate();
    //     replica.ability = null;

    //     replica.canMove = false;
    //     replica.Translate( Vector2.Up * player.Scale.Y );

    //     player.AddSibling( replica );

    //     replicated = true;
    // }

    // private void DeleteReplica( Player player )
    // {
    //     replica.QueueFree();
    //     replicated = false;
    // }

    // private void SwitchReplica( Player player )
    // {
    //     replica.canMove = true;
    //     replica.ability = player.ability;

    //     replica = player;
    //     replica.canMove = false;
    //     replica.ability = null;

    //     switched = true;
    // }
}
