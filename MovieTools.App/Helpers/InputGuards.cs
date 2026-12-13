namespace MovieTools.App.Helpers;

internal static class InputGuards
{
    public static void DigitsOnly(KeyPressEventArgs e)
    {
        if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar))
            e.Handled = true;
    }
}