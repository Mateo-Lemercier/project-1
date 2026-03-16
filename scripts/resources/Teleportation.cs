using Godot;
using EaseType = Godot.Tween.EaseType;
using TransitionType = Godot.Tween.TransitionType;

[GlobalClass]
public partial class Teleportation : Ability
{
    [Export] private string InputAction = "action1";
    [Export] private float  Distance    = 192.0f;
    [Export] private float  Cooldown    = 0.4f;

    private float elapsed = 0.0f;


    public override void Ready( Player player ) {}

    public override void Process( Player player, double delta ) {}

    public override void PhysicsProcess( Player player, double delta )
    {
        // if ( elapsed > 0.0f )
        // {
            // elapsed -= (float)delta;
            // return;
        // }
//
        // if ( Input.IsActionPressed( player.InputAction + "-" + InputAction ) == false ) return;
//
        // Animation animation = player.GetNode<AnimationPlayer>( "AnimationPlayer" ).GetAnimation( "dash" );
        // int trackId = animation.FindTrack( ".:position", Animation.TrackType.Value );
//
        // int keyId = animation.TrackFindKey( trackId, 0.0f );
        // animation.TrackSetKeyValue( trackId, keyId, player.Position );
//
        // keyId = animation.TrackFindKey( trackId, 0.5f );
        // animation.TrackSetKeyValue( trackId, keyId, player.Position + player.direction * Distance );
//
        // player.GetNode<AnimationPlayer>( "AnimationPlayer" ).Play( "dash" );


        // Tween tween = player.GetTree().CreateTween()
            // .SetProcessMode( Tween.TweenProcessMode.Physics )
            // .SetTrans( Transition )
            // .SetEase( Ease );

        // tween.TweenProperty( player, "position", player.Position + player.direction * Distance * 0.5f, HalfDuration );
        // tween.SetParallel( true );
        // tween.TweenProperty( player, "scale", player.Scale * ScaleMultiplier, HalfDuration );

        // tween.SetParallel( false );

        // tween.TweenProperty( player, "position", player.Position + player.direction * Distance, HalfDuration );
        // tween.SetParallel( true );
        // tween.TweenProperty( player, "scale", player.Scale, HalfDuration );

        // elapsed = Cooldown;
    }
}
