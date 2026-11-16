namespace MovieTools.App
{
    internal static class InputGuards
    {
        // пропускает только цифры и управляющие клавиши (Backspace и т.д.)
        public static void DigitsOnly(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsAsciiDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}