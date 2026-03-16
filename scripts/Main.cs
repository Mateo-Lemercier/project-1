using Godot;

public partial class Main : Node
{
    private Control MainMenu;
    private Control LevelsMenu;
    private Control SettingsMenu;
    private Control PauseMenu;

    private Level level;


    public override void _Ready()
    {
        MainMenu     = GetNode<Control>( "MainMenu" );
        LevelsMenu   = GetNode<Control>( "LevelsMenu" );
        SettingsMenu = GetNode<Control>( "SettingsMenu" );
        PauseMenu    = GetNode<Control>( "PauseMenu" );

        // Main Buttons
        {
            ButtonMenu levels   = MainMenu.GetNode<ButtonMenu>( "Levels" );
            ButtonMenu settings = MainMenu.GetNode<ButtonMenu>( "Settings" );

            levels.Menu     = LevelsMenu;
            levels.BackMenu = MainMenu;

            settings.Menu     = SettingsMenu;
            settings.BackMenu = MainMenu;

            MainMenu.GetNode<Button>( "Quit" ).Pressed += QuitGame;
        }

        // Levels Button
        {
            LevelsMenu.GetNode<Button>( "Level1" ).Pressed += StartLevel1;
            LevelsMenu.GetNode<Button>( "Level2" ).Pressed += StartLevel2;
            LevelsMenu.GetNode<Button>( "Level3" ).Pressed += StartLevel3;
            // LevelsMenu.GetNode<Button>( "Level4" ).Pressed += StartLevel4;
        }

        // Pause Buttons
        {
            Button     restart  = PauseMenu.GetNode<Button>( "Restart" );
            ButtonMenu settings = PauseMenu.GetNode<ButtonMenu>( "Settings" );
            ButtonMenu mainMenu = PauseMenu.GetNode<ButtonMenu>( "Main Menu" );

            restart.Pressed += RestartLevel;
            restart.Pressed += ResumeGame;

            settings.Menu     = SettingsMenu;
            settings.BackMenu = PauseMenu;

            mainMenu.Menu = MainMenu;
            mainMenu.Pressed += DeleteLevel;
            mainMenu.Pressed += ResumeGame;

            PauseMenu.GetNode<Button>( "Quit" ).Pressed += QuitGame;
        }
    }

    public override void _Process( double delta )
    {
        if ( level is null ) return;
        if ( Input.IsActionJustPressed( "pause" ) == false ) return;

        if ( PauseMenu.Visible ) ResumeGame();
        else                     PauseGame();
    }


    private void PauseGame()
    {
        PauseMenu.Visible = true;
        Engine.TimeScale = 0.0f;
        level.EmitSignal( Level.SignalName.FreezeTime );
    }

    private void ResumeGame()
    {
        PauseMenu.Visible = false;
        Engine.TimeScale = 1.0f;
        level.EmitSignal( Level.SignalName.UnFreezeTime );
    }


    private void StartLevel1() { StartLevel( 1 ); }
    private void StartLevel2() { StartLevel( 2 ); }
    private void StartLevel3() { StartLevel( 3 ); }
    private void StartLevel4() { StartLevel( 4 ); }

    private void StartLevel( int index )
    {
        level = GD.Load<PackedScene>( "res://scenes/levels/level-" + index + ".tscn" ).Instantiate<Level>();
        level.LevelCompleted += NextLevel;

        AddChild( level );
        LevelsMenu.Visible = false;
        MoveChild( level, 0 );

        level.SpawnPlayers();
    }

    private void DeleteLevel()
    {
        level.GetNode( "ObjectsLogic" ).QueueFree();
        level.QueueFree();
        CallDeferred( "SetLevelNull" );
    }

    private void SetLevelNull() { level = null; }
    private void NextLevel()    { DeleteLevel(); CallDeferred( "StartLevel", level.Index + 1 ); }
    public  void RestartLevel() { DeleteLevel(); CallDeferred( "StartLevel", level.Index ); }


    private void QuitGame()
    {
        // TODO: Handle saves...
        GetTree().Quit();
    }
}
