using Godot;

public partial class Platform : AnimatableBody2D
{
    private Vector2 constantLinearVelocity;
    private float   constantAngularVelocity;


    public override void _Ready()
    {
        GetParent().GetParent<Level>().FreezeTime   += Freeze;
        GetParent().GetParent<Level>().UnFreezeTime += UnFreeze;

        constantLinearVelocity  = ConstantLinearVelocity;
        constantAngularVelocity = ConstantAngularVelocity;
    }

    public void Freeze()
    {
        ConstantLinearVelocity  = Vector2.Zero;
        ConstantAngularVelocity = 0.0f;
    }

    public void UnFreeze()
    {
        ConstantLinearVelocity  = constantLinearVelocity;
        ConstantAngularVelocity = constantAngularVelocity;
    }
}
