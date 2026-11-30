using FontAwesome.Sharp;

namespace MovieTools.App;

public sealed class FlatIconButton : IconButton
{
    public FlatIconButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }
}