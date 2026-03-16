using Godot;

public partial class Level : Node
{
    [Signal] public delegate void FreezeTimeEventHandler();
    [Signal] public delegate void UnFreezeTimeEventHandler();
    [Signal] public delegate void LevelCompletedEventHandler();

    [Export] public int Index { get; private set; } = 1;

    [Export] private Ability[] Player1Abilities = new Ability[0];
    [Export] private Ability[] Player2Abilities = new Ability[0];

    private PackedScene PlayerScene;


    public override void _Ready()
    {
        PlayerScene = GD.Load<PackedScene>( "res://scenes/player.tscn" );
    }

    public void SpawnPlayers()
    {
        Player player1 = PlayerScene.Instantiate<Player>();
        player1.frozen      = true;
        player1.Name        = "Player1";
        player1.InputAction = "p1";
        player1.abilities   = Player1Abilities;
        player1.skinId      = 0;

        Player player2 = PlayerScene.Instantiate<Player>();
        player2.frozen      = true;
        player2.Name        = "Player2";
        player2.InputAction = "p2";
        player2.abilities   = Player2Abilities;
        player2.skinId      = 1;

        FreezeTime   += player1.Freeze;
        FreezeTime   += player2.Freeze;
        UnFreezeTime += player1.UnFreeze;
        UnFreezeTime += player2.UnFreeze;

        player1.SetPosition( GetNode<Marker2D>( "Player1Spawn" ).Position );
        player2.SetPosition( GetNode<Marker2D>( "Player2Spawn" ).Position );
        AddChild( player1 );
        AddChild( player2 );
    }

    public void OnSpawnTimeout() { EmitSignal( SignalName.UnFreezeTime ); }

    public void OnExitEntered( Node2D body )
    {
        if ( body.Name != "Player1" && body.Name != "Player2" ) return;
        EmitSignal( SignalName.LevelCompleted );
    }
}
