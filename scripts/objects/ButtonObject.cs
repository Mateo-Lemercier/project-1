using Godot;

[Tool]
public partial class ButtonObject : Area2D
{
    [Export] public Vector2I Cell;
    [Export] public Vector2I AtlasCoords;
    [Export] public string Color;
    private int pressedCount = 0;


    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
        BodyExited  += OnBodyExited;
    }

    private void OnBodyEntered( Node2D body )
    {
        pressedCount += 1;
        if ( pressedCount != 1 ) return;
        if ( body.Name.ToString().StartsWith( "Player" ) == false ) return;
        GetTree().CallGroup( Color, "Switch" );
    }

    private void OnBodyExited( Node2D body )
    {
        pressedCount -= 1;
        if ( pressedCount != 0 ) return;
        if ( body.Name.ToString().StartsWith( "Player" ) == false ) return;
        GetTree().CallGroup( Color, "Switch" );
    }

    private void Switch()
    {
        ObjectsTileMap tileMap = GetNode<ObjectsTileMap>( "../../ObjectsTileMap" );

        if ( pressedCount == 0 )
        {
            tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords );
            return;
        }
        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords + Vector2I.Right );
    }
}
