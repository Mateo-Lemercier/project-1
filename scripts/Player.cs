using Godot;

public partial class Player : CharacterBody2D
{
    [Export] public string InputAction = "";

    [ExportGroup( "God Mode" )]
    [Export] private bool  godMode  = false;
    [Export] private float GodSpeed = 600.0f;

    [ExportGroup( "Movement" )]
    [Export] public float GravityScale { get; private set; } = 1.0f;
    public  float   gravityScale;
    public  Vector2 velocity;
    public  Vector2 velocityOverride = Vector2.Zero;
    public  bool    overrideVelocity = false;
    private float   direction = 0.0f;
    public  bool    frozen  = false;
    public  bool    canMove = true;

    [ExportSubgroup( "Walk" )]
    [Export] public float MaxSpeed     { get; private set; } = 300.0f;
    [Export] public float Acceleration { get; private set; } = 50.0f;
    [Export] public float Deceleration { get; private set; } = 50.0f;
    public float maxSpeed;
    public float acceleration;
    public float deceleration;
    public bool  canWalk = true;

    [ExportSubgroup( "Jump" )]
    [Export] public float JumpHeight   { get; private set; } = 500.0f;
    public float jumpHeight;
    public bool  canJump = false;

    [ExportGroup( "Sprite" )]
    [Export] public int skinId = 0;
    private AtlasTexture textureAtlas;
    public float facingDirection { get; private set; } = 0.0f;

    [ExportGroup( "" )]
    [Export] public Ability[] abilities;


    public override void _Ready()
    {
        maxSpeed     = MaxSpeed;
        acceleration = Acceleration;
        deceleration = Deceleration;

        jumpHeight   = JumpHeight;

        textureAtlas = (AtlasTexture)GetNode<Sprite2D>( "Sprite2D" ).Texture;
        textureAtlas.Region = new Rect2( 186, 186 * skinId, 186, 186 );

        foreach ( Ability ability in abilities )
            ability.Ready( this );
    }

    public override void _Process( double delta )
    {
        if ( frozen ) return;

        foreach ( Ability ability in abilities )
            ability.Process( this, delta );
    }

    public override void _PhysicsProcess( double delta )
    {
        if ( frozen ) return;

        velocity = Velocity;

        if ( Input.IsActionJustPressed( InputAction + "-godMode" ) )
            SwitchGodMode();

        if ( godMode == false )
            foreach ( Ability ability in abilities )
                ability.PhysicsProcess( this, delta );

        HandleDirectionChange();
        if ( godMode ) HandleGodMovement( delta );
        else           HandleMovement( delta );

        Velocity = velocity;
        MoveAndSlide();

        HandleCollisions();
    }


    private void SwitchGodMode()
    {
        godMode       ^= true;
        CollisionMask ^= (uint)CustomCollisionLayers.Platforms;
        CollisionMask ^= (uint)CustomCollisionLayers.Objects;
    }

    private void HandleDirectionChange()
    {
        direction = 0.0f;
        if ( Input.IsActionPressed( InputAction + "-left" ) )  direction -= 1.0f;
        if ( Input.IsActionPressed( InputAction + "-right" ) ) direction += 1.0f;

        if ( direction != 0.0f )
        {
            facingDirection = direction;
            textureAtlas.Region = new Rect2( 186 * ( facingDirection + 1 ), 186 * skinId, 186, 186 );
        }
    }

    private void HandleGodMovement( double delta )
    {
        Vector2 direction = Vector2.Zero;
        if ( Input.IsActionPressed( InputAction + "-up" ) )    direction += Vector2.Up;
        if ( Input.IsActionPressed( InputAction + "-left" ) )  direction += Vector2.Left;
        if ( Input.IsActionPressed( InputAction + "-down" ) )  direction += Vector2.Down;
        if ( Input.IsActionPressed( InputAction + "-right" ) ) direction += Vector2.Right;
        velocity = direction * GodSpeed;
    }

    private void HandleMovement( double delta )
    {
        HandleGravity( delta );
        if ( canMove == false ) return;
        HandleJump();
        HandleWalk();

        if ( overrideVelocity )
        {
            velocity = velocityOverride;
            overrideVelocity = false;
        }
    }

    private void HandleGravity( double delta )
    {
        if ( godMode ) return;
        if ( IsOnFloor() ) return;
        velocity.Y += GetGravity().Length() * (float)delta;
    }

    private void HandleJump()
    {
        if ( IsOnFloor() ) canJump = true;
        if ( canJump == false ) return;
        if ( Input.IsActionPressed( InputAction + "-jump" ) == false ) return;
        velocity.Y = -jumpHeight;
        canJump = false;
    }

    private void HandleWalk()
    {
        if ( canWalk == false ) direction = 0.0f;

        float maxDelta = ( direction != 0.0f ) ? acceleration : deceleration;
        velocity.X = Mathf.MoveToward( velocity.X, direction * maxSpeed, maxDelta );
    }

    private void HandleCollisions()
    {
        for ( int i = 0; i < GetSlideCollisionCount(); i++ )
        {
            KinematicCollision2D collision = GetSlideCollision( i );
            Node collider = (Node)collision.GetCollider();
            if ( collider.IsInGroup( "Damages" ) == false ) continue;
            GetNode<Main>( "../.." ).RestartLevel();
            break;
        }
    }


    public void Freeze()   { frozen = true; }
    public void UnFreeze() { frozen = false; }
}
