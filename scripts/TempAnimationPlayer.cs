using Godot;

[Tool]
public partial class TempAnimationPlayer : AnimationPlayer
{
    [ExportToolButton( "AddTrack" )]
    private Callable Test => Callable.From( AddTrack );


    private void AddTrack()
    {
        Animation animation = GetAnimation( "dash" );
        int trackId = animation.AddTrack( Animation.TrackType.Value );
        animation.TrackSetPath( trackId, ".:script" );
    }
}
