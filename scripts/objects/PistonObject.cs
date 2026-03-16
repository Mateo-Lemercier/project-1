using Godot;

[Tool]
public partial class PistonObject : StaticBody2D
{
    [Export] private float JumpHeight = 700.0f;
    [Export] public Vector2I Cell;
    [Export] public Vector2I AtlasCoords;
    public bool extended = false;


    public override void _Ready()
    {
        GetNode<CollisionShape2D>( "CollisionShape2D" ).Disabled = extended;
        GetNode<CollisionShape2D>( "ExtendedCollisionShape2D" ).Disabled = ( extended == false );
    }

    public void Switch()
    {
        if ( extended == false )
        {
            Extend();
            GetNode<Timer>( "Timer" ).Start();
            return;
        }
        Retract();
    }

    private void RemoveVelocity()
    {
        ConstantLinearVelocity = Vector2.Zero;
        GetNode<CollisionShape2D>( "CollisionShape2D" ).SetDeferred( "disabled", true );
        GetNode<CollisionShape2D>( "ExtendedCollisionShape2D" ).SetDeferred( "disabled", false );
    }

    private void Extend()
    {
        ObjectsTileMap tileMap = GetNode<ObjectsTileMap>( "../../ObjectsTileMap" );

        ConstantLinearVelocity = Vector2.Up * JumpHeight;
        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords + Vector2I.Up );
        extended = true;
    }

    private void Retract()
    {
        ObjectsTileMap tileMap = GetNode<ObjectsTileMap>( "../../ObjectsTileMap" );

        GetNode<CollisionShape2D>( "CollisionShape2D" ).SetDeferred( "disabled", false );
        GetNode<CollisionShape2D>( "ExtendedCollisionShape2D" ).SetDeferred( "disabled", true );
        tileMap.SetCell( Cell, (int)CustomSourceIds.ObjectsAtlas, AtlasCoords );
        extended = false;
    }
}
