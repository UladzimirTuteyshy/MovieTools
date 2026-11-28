using FontAwesome.Sharp;

namespace MovieTools.App;

public sealed class FlatIconButton : IconButton
{
    protected override bool ShowFocusCues => false;

    public override void NotifyDefault(bool value)
    {
    }
}