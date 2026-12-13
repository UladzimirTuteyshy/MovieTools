using FontAwesome.Sharp;

namespace MovieTools.App.Controls;

public sealed class FlatIconButton : IconButton
{
    public FlatIconButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }
}