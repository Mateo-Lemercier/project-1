using Godot;

[Tool]
public partial class SpikeObject : StaticBody2D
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
            GetNode<CollisionShape2D>( "CollisionShape2D" ).SetDeferred( "disabled", true );
            enabled = false;
            return;
        }
        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords );
        GetNode<CollisionShape2D>( "CollisionShape2D" ).SetDeferred( "disabled", false );
        enabled = true;
    }
}
