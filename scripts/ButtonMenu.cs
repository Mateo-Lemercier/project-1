using Godot;

public partial class ButtonMenu : Button
{
    [Export] public Control Menu;
    [Export] public Control BackMenu;

    public override void _Pressed()
    {
        if ( BackMenu is not null )
            Menu.GetNode<ButtonMenu>( "Back" ).Menu = BackMenu;

        Menu.Visible = true;
        GetParent<Control>().Visible = false;
    }
}
