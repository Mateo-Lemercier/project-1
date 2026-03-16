using Godot;
using EaseType = Godot.Tween.EaseType;
using TransitionType = Godot.Tween.TransitionType;

[GlobalClass]
public partial class SizeShifting : Ability
{
    [ExportGroup("Shrink")]
    [Export] private string ShrinkInputAction          = "action1";
    [Export] private float  ShrinkScaleMultiplier      = 0.5f;
    [Export] private float  ShrinkSpeedMultiplier      = 1.3f;
    [Export] private float  ShrinkJumpHeightMultiplier = 1.2f;

    [ExportGroup("Grow")]
    [Export] private string GrowInputAction          = "action2";
    [Export] private float  GrowScaleMultiplier      = 2.0f;
    [Export] private float  GrowSpeedMultiplier      = 0.8f;
    [Export] private float  GrowJumpHeightMultiplier = 0.9f;

    [ExportGroup("Animation")]
    [Export] private float          Duration   = 0.25f;
    [Export] private EaseType       Ease       = EaseType.Out;
    [Export] private TransitionType Transition = TransitionType.Bounce;

    private enum State { Default, Shrinked, Grew }
    private State state = State.Default;

    private Vector2 playerScale;


    public override void Ready( Player player ) { playerScale = player.Scale; }

    public override void Process( Player player, double delta ) {}

    public override void PhysicsProcess( Player player, double delta )
    {
        // if ( Input.IsActionJustPressed( player.InputAction + "-" + ShrinkInputAction ) )
        // {
            // if ( state == State.Shrinked ) Reset( player );
            // else                           Shrink( player );
        // }
//
        // if ( Input.IsActionJustPressed( player.InputAction + "-" + GrowInputAction ) )
        // {
            // if ( state == State.Grew ) Reset( player );
            // else                       Grow( player );
        // }
    }


    // private void Shrink( Player player )
    // {
    //     TweenScale( player, playerScale * ShrinkScaleMultiplier );
    //     player.speed      = player.Speed * ShrinkSpeedMultiplier;
    //     player.jumpHeight = player.JumpHeight * ShrinkJumpHeightMultiplier;

    //     state = State.Shrinked;
    // }

    // private void Grow( Player player )
    // {
    //     TweenScale( player, playerScale * GrowScaleMultiplier );
    //     player.speed      = player.Speed * GrowSpeedMultiplier;
    //     player.jumpHeight = player.JumpHeight * GrowJumpHeightMultiplier;

    //     state = State.Grew;
    // }

    // private void Reset( Player player )
    // {
    //     TweenScale( player, playerScale );
    //     player.speed      = player.Speed;
    //     player.jumpHeight = player.JumpHeight;

    //     state = State.Default;
    // }

    // private void TweenScale( Player player, Vector2 scale )
    // {
    //     Tween tween = player.GetTree().CreateTween()
    //         .SetProcessMode( Tween.TweenProcessMode.Physics )
    //         .SetTrans( Transition )
    //         .SetEase( Ease );
    //     tween.TweenProperty( player, "scale", scale, Duration );
    // }
}
