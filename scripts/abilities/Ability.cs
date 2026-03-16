using Godot;

[GlobalClass]
public abstract partial class Ability : Resource
{
    public abstract void Ready( Player player );
    public abstract void Process( Player player, double delta );
    public abstract void PhysicsProcess( Player player, double delta );
}
