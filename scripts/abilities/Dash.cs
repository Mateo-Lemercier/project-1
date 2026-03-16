using Godot;

[GlobalClass]
public partial class Dash : Ability
{
    [Export] private float Speed    = 930.0f;
    [Export] private float Duration = 0.2f;
    [Export] private float Cooldown = 0.6f;

    private float duration = 0.0f;
    private float cooldown = 0.0f;

    private bool dashing = false;


    public override void Ready( Player player )
    {
        Animation animation = player.GetNode<AnimationPlayer>( "AnimationPlayer" ).GetAnimation( "dash" );

        int track  = animation.FindTrack( "Sprite2D:scale:y", Animation.TrackType.Value );
        int midKey = animation.TrackFindKey( track, animation.Length * 0.5f );
        int endKey = animation.TrackFindKey( track, animation.Length );

        animation.Length = Duration;

        animation.TrackSetKeyTime( track, midKey, animation.Length * 0.5f );
        animation.TrackSetKeyTime( track, endKey, animation.Length );
    }

    public override void Process( Player player, double delta ) {}

    public override void PhysicsProcess( Player player, double delta )
    {
        if ( cooldown != 0.0f )
        {
            cooldown -= (float)delta;
            if ( cooldown > 0.0f ) return;
            cooldown = 0.0f;
        }

        if ( Input.IsActionPressed( player.InputAction + "-dash" ) )
        {
            if ( dashing == false )
            {
                dashing = true;
                player.canMove = false;
                player.GetNode<AnimationPlayer>( "AnimationPlayer" ).Play( "dash" );
            }
            else duration += (float)delta;

            player.velocity.X = player.facingDirection * Speed;
            player.velocity.Y = 0.0f;

        }

        bool stopDashing = false;
        stopDashing |= dashing && Input.IsActionJustReleased( player.InputAction + "-dash" );
        stopDashing |= duration >= Duration;

        if ( stopDashing == false ) return;

        player.velocity.X = 0.0f;
        player.canMove = true;

        dashing  = false;
        duration = 0.0f;
        cooldown = Cooldown;

        player.GetNode<AnimationPlayer>( "AnimationPlayer" ).Stop();
    }
}
