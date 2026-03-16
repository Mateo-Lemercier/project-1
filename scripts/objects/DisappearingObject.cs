using Godot;

[Tool]
public partial class DisappearingObject : Node
{
    [Export] public Vector2I Cell;
    [Export] public Vector2I AtlasCoords;
    private bool enabled = true;

    public void Switch()
    {
        ObjectsTileMap tileMap = GetNode<ObjectsTileMap>( "../../ObjectsTileMap" );

        if ( enabled )
        {
            tileMap.EraseCell( Cell );
            enabled = false;
            return;
        }
        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords );
        enabled = true;
    }
}
