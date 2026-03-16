using Godot;
using System;

[Tool]
public partial class ObjectsTileMap : TileMapLayer
{
    private enum Type  { Unknown, Button, Spike, Disappearing, Trampoline, Piston }
    private enum Side  { Unknown, Top, Left, Right, Bottom }
    private enum State { Unknown, Extended }

    [ExportToolButton( "Generate Objects" )]
    Callable GenerateObjectsButton => Callable.From( GenerateObjects );

    private Node ObjectsLogic;

    private PackedScene ButtonScene;
    private PackedScene SpikeScene;
    private PackedScene TrampolineScene;
    private PackedScene PistonScene;


    private void GenerateObjects()
    {
        LoadObjects();
        FixObjects();
        DeleteObjects();
        CreateObjects();
        UnloadObjects();
    }

    private void LoadObjects()
    {
        ButtonScene     = GD.Load<PackedScene>( "res://scenes/objects/button-logic.tscn" );
        SpikeScene      = GD.Load<PackedScene>( "res://scenes/objects/spike-logic.tscn" );
        TrampolineScene = GD.Load<PackedScene>( "res://scenes/objects/trampoline-logic.tscn" );
        PistonScene     = GD.Load<PackedScene>( "res://scenes/objects/piston-logic.tscn" );
    }

    private void UnloadObjects()
    {
        ButtonScene     = null;
        SpikeScene      = null;
        TrampolineScene = null;
        PistonScene     = null;
    }

    private void FixObjects()
    {
        Godot.Collections.Array<Vector2I> cells = GetUsedCells();
        foreach ( Vector2I cell in cells )
        {
            Vector2I coords = GetCellAtlasCoords( cell );
            int objectId = coords.X + coords.Y * 10;

            switch ( objectId )
            {
                case (int)ObjectsTileID.RedButtonPressed:
                case (int)ObjectsTileID.YellowButtonPressed:
                case (int)ObjectsTileID.GreenButtonPressed:
                    SetCell( cell, GetCellSourceId( cell ), coords + Vector2I.Left );
                    break;

                case (int)ObjectsTileID.TrampolineExtended:
                    SetCell( cell, GetCellSourceId( cell ), coords + Vector2I.Down );
                    break;

                default: break;
            }
        }
    }

    private void DeleteObjects()
    {
        if ( ObjectsLogic is null ) return;
        GetParent().RemoveChild( ObjectsLogic );
        ObjectsLogic.QueueFree();
        ObjectsLogic = null;
    }

    private void CreateObjects()
    {
        ObjectsLogic = new Node();
        AddSibling( ObjectsLogic );
        ObjectsLogic.Owner = GetTree().EditedSceneRoot;
        ObjectsLogic.Name = "ObjectsLogic";

        Godot.Collections.Array<Vector2I> cells = GetUsedCells();
        foreach ( Vector2I cell in cells )
        {
            Vector2I coords = GetCellAtlasCoords( cell );
            int objectId = coords.X + coords.Y * 10;

            Type type   = Type.Unknown;
            Side side   = Side.Unknown;
            State state = State.Unknown;
            string color = "";

            switch ( objectId )
            {
                case (int)ObjectsTileID.SpikeTop:    type = Type.Spike; side = Side.Top;    break;
                case (int)ObjectsTileID.SpikeLeft:   type = Type.Spike; side = Side.Left;   break;
                case (int)ObjectsTileID.SpikeRight:  type = Type.Spike; side = Side.Right;  break;
                case (int)ObjectsTileID.SpikeBottom: type = Type.Spike; side = Side.Bottom; break;
                case (int)ObjectsTileID.Trampoline: type = Type.Trampoline; break;

                case (int)ObjectsTileID.RedButton: color = "Red"; type = Type.Button; break;
                case (int)ObjectsTileID.RedSpikeTop:    color = "Red"; type = Type.Spike; side = Side.Top;    break;
                case (int)ObjectsTileID.RedSpikeLeft:   color = "Red"; type = Type.Spike; side = Side.Left;   break;
                case (int)ObjectsTileID.RedSpikeRight:  color = "Red"; type = Type.Spike; side = Side.Right;  break;
                case (int)ObjectsTileID.RedSpikeBottom: color = "Red"; type = Type.Spike; side = Side.Bottom; break;
                case (int)ObjectsTileID.RedWallVertical:         color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallVerticalTop:      color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallVerticalMiddle:   color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallVerticalBottom:   color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallHorizontal:       color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallHorizontalLeft:   color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallHorizontalMiddle: color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedWallHorizontalRight:  color = "Red"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.RedPiston:         color = "Red"; type = Type.Piston; break;
                case (int)ObjectsTileID.RedPistonExtended: color = "Red"; type = Type.Piston; state = State.Extended; break;

                case (int)ObjectsTileID.YellowButton: color = "Yellow"; type = Type.Button; break;
                case (int)ObjectsTileID.YellowSpikeTop:    color = "Yellow"; type = Type.Spike; side = Side.Top;    break;
                case (int)ObjectsTileID.YellowSpikeLeft:   color = "Yellow"; type = Type.Spike; side = Side.Left;   break;
                case (int)ObjectsTileID.YellowSpikeRight:  color = "Yellow"; type = Type.Spike; side = Side.Right;  break;
                case (int)ObjectsTileID.YellowSpikeBottom: color = "Yellow"; type = Type.Spike; side = Side.Bottom; break;
                case (int)ObjectsTileID.YellowWallVertical:         color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallVerticalTop:      color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallVerticalMiddle:   color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallVerticalBottom:   color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallHorizontal:       color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallHorizontalLeft:   color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallHorizontalMiddle: color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowWallHorizontalRight:  color = "Yellow"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.YellowPiston:         color = "Yellow"; type = Type.Piston; break;
                case (int)ObjectsTileID.YellowPistonExtended: color = "Yellow"; type = Type.Piston; state = State.Extended; break;

                case (int)ObjectsTileID.GreenButton: color = "Green"; type = Type.Button; break;
                case (int)ObjectsTileID.GreenSpikeTop:    color = "Green"; type = Type.Spike; side = Side.Top;    break;
                case (int)ObjectsTileID.GreenSpikeLeft:   color = "Green"; type = Type.Spike; side = Side.Left;   break;
                case (int)ObjectsTileID.GreenSpikeRight:  color = "Green"; type = Type.Spike; side = Side.Right;  break;
                case (int)ObjectsTileID.GreenSpikeBottom: color = "Green"; type = Type.Spike; side = Side.Bottom; break;
                case (int)ObjectsTileID.GreenWallVertical:         color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallVerticalTop:      color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallVerticalMiddle:   color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallVerticalBottom:   color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallHorizontal:       color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallHorizontalLeft:   color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallHorizontalMiddle: color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenWallHorizontalRight:  color = "Green"; type = Type.Disappearing; break;
                case (int)ObjectsTileID.GreenPiston:         color = "Green"; type = Type.Piston; break;
                case (int)ObjectsTileID.GreenPistonExtended: color = "Green"; type = Type.Piston; state = State.Extended; break;

                default: break;
            }

            float rotation =
                side == Side.Left  ? 90.0f :
                side == Side.Top   ? 180.0f :
                side == Side.Right ? 270.0f :
                0.0f;

            switch ( type )
            {
                case Type.Spike:        CreateSpike( cell, coords, color, rotation ); break;
                case Type.Button:       CreateButton( cell, coords, color ); break;
                case Type.Disappearing: CreateDisappearing( cell, coords, color ); break;
                case Type.Trampoline:   CreateTrampoline( cell, coords ); break;
                case Type.Piston:       CreatePiston( cell, coords, color, state ); break;
                default: break;
            }
        }
    }

    private void CreateSpike( Vector2I cell, Vector2I atlasCoords, string color, float rotation )
    {
        SpikeObject spike = SpikeScene.Instantiate<SpikeObject>();
        ObjectsLogic.AddChild( spike );
        spike.Owner = GetTree().EditedSceneRoot;

        spike.Cell        = cell;
        spike.AtlasCoords = atlasCoords;

        spike.Position = GetPositionFromCell( cell );
        spike.RotationDegrees = rotation;
        if ( color.Length != 0 ) spike.AddToGroup( color, true );
    }

    private void CreateButton( Vector2I cell, Vector2I atlasCoords, string color )
    {
        ButtonObject button = ButtonScene.Instantiate<ButtonObject>();
        ObjectsLogic.AddChild( button );
        button.Owner = GetTree().EditedSceneRoot;

        button.Cell        = cell;
        button.AtlasCoords = atlasCoords;
        button.Color       = color;

        button.Position = GetPositionFromCell( cell );
        if ( color.Length != 0 ) button.AddToGroup( color, true );
    }

    private void CreateDisappearing( Vector2I cell, Vector2I atlasCoords, string color )
    {
        DisappearingObject disappearing = new DisappearingObject();
        ObjectsLogic.AddChild( disappearing );
        disappearing.Owner = GetTree().EditedSceneRoot;

        disappearing.Cell        = cell;
        disappearing.AtlasCoords = atlasCoords;

        if ( color.Length != 0 ) disappearing.AddToGroup( color, true );
    }

    private void CreateTrampoline( Vector2I cell, Vector2I atlasCoords )
    {
        TrampolineObject trampoline = TrampolineScene.Instantiate<TrampolineObject>();
        ObjectsLogic.AddChild( trampoline );
        trampoline.Owner = GetTree().EditedSceneRoot;

        trampoline.Cell        = cell;
        trampoline.AtlasCoords = atlasCoords;

        trampoline.Position = GetPositionFromCell( cell );
    }

    private void CreatePiston( Vector2I cell, Vector2I atlasCoords, string color, State state )
    {
        PistonObject piston = PistonScene.Instantiate<PistonObject>();
        ObjectsLogic.AddChild( piston );
        piston.Owner = GetTree().EditedSceneRoot;

        piston.Cell        = cell;
        piston.AtlasCoords = atlasCoords;
        piston.extended    = state == State.Extended;

        piston.Position = GetPositionFromCell( cell );
        if ( color.Length != 0 ) piston.AddToGroup( color, true );
    }


    private Vector2 GetPositionFromCell( Vector2I cell )
    {
        return new Vector2( ( cell.X + 0.5f ) * 62.0f, ( cell.Y + 0.5f ) * 62.0f - 28.0f );
    }
}
