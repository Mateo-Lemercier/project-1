using Godot;

[Tool]
public partial class TrampolineObject : Area2D
{
    [Export] private float JumpHeight = 700.0f;
    [Export] public Vector2I Cell;
    [Export] public Vector2I AtlasCoords;
    private bool extended = false;


    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered( Node2D body )
    {
        if ( body.Name.ToString().StartsWith( "Player" ) == false ) return;
        Extend();
        Player player = (Player)body;
        player.velocityOverride.Y = -JumpHeight;
        player.overrideVelocity = true;
        GetNode<Timer>( "Timer" ).Start();
    }

    private void Extend()
    {
        ObjectsTileMap tileMap = GetNode<ObjectsTileMap>( "../../ObjectsTileMap" );

        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords + Vector2I.Up );
        extended = true;
    }

    private void Retract()
    {
        ObjectsTileMap tileMap = GetNode<ObjectsTileMap>( "../../ObjectsTileMap" );

        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords );
        extended = false;
    }
}
