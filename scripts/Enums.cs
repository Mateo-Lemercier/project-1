using Godot;

public enum CustomCollisionLayers: uint
{
    Player    = 1 << 0, // 1
    Platforms = 1 << 1, // 2
    Objects   = 1 << 2, // 3
}

public enum CustomSourceIds: int
{
    PlatformAtlas = 0,
    ObjectsAtlas  = 2
}

public enum ObjectsTileID
{
    SpikeLeft   = 10,
    SpikeTop    = 11,
    SpikeBottom = 20,
    SpikeRight  = 21,
    WallVerticalTop      = 04,
    WallVerticalMiddle   = 14,
    WallVerticalBottom   = 24,
    WallVertical         = 08,
    WallHorizontalLeft   = 05,
    WallHorizontalMiddle = 06,
    WallHorizontalRight  = 07,
    WallHorizontal       = 09,
    Trampoline         = 29,
    TrampolineExtended = 19,

    RedButton        = 30,
    RedButtonPressed = 31,
    RedSpikeLeft   = 40,
    RedSpikeTop    = 41,
    RedSpikeBottom = 50,
    RedSpikeRight  = 51,
    RedWallVerticalTop      = 34,
    RedWallVerticalMiddle   = 44,
    RedWallVerticalBottom   = 54,
    RedWallVertical         = 38,
    RedWallHorizontalLeft   = 35,
    RedWallHorizontalMiddle = 36,
    RedWallHorizontalRight  = 37,
    RedWallHorizontal       = 39,
    RedPiston         = 59,
    RedPistonExtended = 49,

    YellowButton        = 60,
    YellowButtonPressed = 61,
    YellowSpikeLeft   = 70,
    YellowSpikeTop    = 71,
    YellowSpikeBottom = 80,
    YellowSpikeRight  = 81,
    YellowWallVerticalTop      = 64,
    YellowWallVerticalMiddle   = 74,
    YellowWallVerticalBottom   = 84,
    YellowWallVertical         = 68,
    YellowWallHorizontalLeft   = 65,
    YellowWallHorizontalMiddle = 66,
    YellowWallHorizontalRight  = 67,
    YellowWallHorizontal       = 69,
    YellowPiston         = 89,
    YellowPistonExtended = 79,

    GreenButton        = 90,
    GreenButtonPressed = 91,
    GreenSpikeLeft   = 100,
    GreenSpikeTop    = 101,
    GreenSpikeBottom = 110,
    GreenSpikeRight  = 111,
    GreenWallVerticalTop      = 94,
    GreenWallVerticalMiddle   = 104,
    GreenWallVerticalBottom   = 114,
    GreenWallVertical         = 98,
    GreenWallHorizontalLeft   = 95,
    GreenWallHorizontalMiddle = 96,
    GreenWallHorizontalRight  = 97,
    GreenWallHorizontal       = 99,
    GreenPiston         = 119,
    GreenPistonExtended = 109,

    LadderTop = 02,
    LadderMid = 12,
    LadderBot = 22,

    RedLadderTop = 32,
    RedLadderMid = 42,
    RedLadderBot = 52,

    YellowLadderTop = 62,
    YellowLadderMid = 72,
    YellowLadderBot = 82,

    GreenLadderTop = 92,
    GreenLadderMid = 102,
    GreenLadderBot = 112,
}
