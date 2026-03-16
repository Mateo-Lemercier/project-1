using Godot;

public partial class MovingPlatform : Node2D
{
    [Export] private Vector2 offset   = Vector2.Up * 64.0f;
    [Export] private float   duration = 1.0f;
    // [Export] private float   speed    = 64.0f;
    // [Export] private bool    useSpeed = false;

    private Tween tween;


    public override void _Ready()
    {
        GetParent<Level>().FreezeTime   += Freeze;
        GetParent<Level>().UnFreezeTime += UnFreeze;

        // if ( useSpeed ) duration = offset.Length() / speed;
        tween = GetTree().CreateTween()
            .SetProcessMode( Tween.TweenProcessMode.Physics )
            .SetLoops()
            .SetParallel( false );
        tween.TweenProperty( GetNode<AnimatableBody2D>( "Platform" ), "position", offset, duration );
        tween.TweenProperty( GetNode<AnimatableBody2D>( "Platform" ), "position", Vector2.Zero, duration );
    }

    private void Freeze()   { tween.Pause(); }
    private void UnFreeze() { tween.Play(); }
}
