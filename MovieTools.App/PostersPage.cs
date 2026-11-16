using MovieTools.Core;

namespace MovieTools.App
{
    public partial class PostersPage : UserControl
    {
        private readonly AppSettings _settings;
        private bool _updating; // true, пока значения в полях меняет сама программа

        public PostersPage(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            LoadSizeSettings();
            RefreshFolder();
        }

        // ===================== События =====================

        private void BtnPostersFolder_Click(object sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select the posters folder",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = false,
                InitialDirectory = Directory.Exists(_settings.PostersFolder) ? _settings.PostersFolder : ""
            };

            if (dialog.ShowDialog() != DialogResult.OK) return;

            _settings.PostersFolder = dialog.SelectedPath; // на диск попадёт при закрытии программы
            RefreshFolder();
        }

        private void FieldPostersWidth_KeyPress(object sender, KeyPressEventArgs e) => HandleSizeKey(e);

        private void FieldPostersHeight_KeyPress(object sender, KeyPressEventArgs e) => HandleSizeKey(e);

        private void FieldPostersWidth_TextChanged(object sender, EventArgs e) => OnSideChanged(widthChanged: true);

        private void FieldPostersHeight_TextChanged(object sender, EventArgs e) => OnSideChanged(widthChanged: false);

        private void CheckProportion_CheckedChanged(object sender, EventArgs e)
        {
            comboProportions.Enabled = checkProportion.Checked;
            if (_updating) return;

            SyncSides(widthChanged: true); // ширина остаётся, высота пересчитывается
            UpdateSizeState();
            StoreSettings();
        }

        private void ComboProportions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            SyncSides(widthChanged: true);
            UpdateSizeState();
            StoreSettings();
        }

        // ===================== Папка =====================

        // показывает путь и количество постеров; несуществующая папка подсвечивается красным
        private void RefreshFolder()
        {
            string path = _settings.PostersFolder;
            bool exists = Directory.Exists(path);

            fieldPostersFolder.Text = path;
            fieldPostersFolder.ForeColor = exists ? SystemColors.ControlText : Color.Firebrick;
            fieldPostersCount.Text = exists
                ? $"Posters: {new PosterFolder(path).Scan().Count}"
                : "Posters: ";
        }

        // ===================== Размер постеров =====================

        private void HandleSizeKey(KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;           // без звукового сигнала
                tableRenamePosters.Focus(); // уходим из поля ввода
                return;
            }

            InputGuards.DigitsOnly(e);
        }

        private void LoadSizeSettings()
        {
            _updating = true;
            try
            {
                int index = comboProportions.Items.IndexOf(_settings.Proportion);
                if (comboProportions.Items.Count > 0)
                    comboProportions.SelectedIndex = index >= 0 ? index : 0;

                checkProportion.Checked = _settings.KeepProportion;
                comboProportions.Enabled = checkProportion.Checked;
                fieldPostersWidth.Text = _settings.PosterWidth.ToString();
                fieldPostersHeight.Text = _settings.PosterHeight.ToString();
            }
            finally
            {
                _updating = false;
            }
            UpdateSizeState();
        }

        private void OnSideChanged(bool widthChanged)
        {
            if (_updating) return;

            SyncSides(widthChanged);
            UpdateSizeState();
            StoreSettings();
        }

        // второе поле считается из того, которое меняет пользователь
        private void SyncSides(bool widthChanged)
        {
            if (!checkProportion.Checked) return;
            if (!AspectRatio.TryParse(comboProportions.SelectedItem as string, out var ratio)) return;

            var source = widthChanged ? fieldPostersWidth : fieldPostersHeight;
            var target = widthChanged ? fieldPostersHeight : fieldPostersWidth;

            string result = "";
            if (ParseSide(source.Text) is int value)
            {
                int computed = widthChanged ? ratio.HeightFor(value) : ratio.WidthFor(value);
                if (SizeLimits.IsValid(computed))
                    result = computed.ToString();
            }

            SetText(target, result);
        }

        // без этого пересчёт второго поля снова запустил бы пересчёт первого
        private void SetText(TextBox box, string text)
        {
            _updating = true;
            try { box.Text = text; }
            finally { _updating = false; }
        }

        // подсветка полей, доступность кнопки ресайза и подпись о причине
        private void UpdateSizeState()
        {
            bool widthOk = ParseSide(fieldPostersWidth.Text) is not null;
            bool heightOk = ParseSide(fieldPostersHeight.Text) is not null;
            bool linked = checkProportion.Checked;

            fieldPostersWidth.ForeColor = IsBad(fieldPostersWidth.Text, widthOk, heightOk, linked)
                ? Color.Firebrick : SystemColors.WindowText;
            fieldPostersHeight.ForeColor = IsBad(fieldPostersHeight.Text, heightOk, widthOk, linked)
                ? Color.Firebrick : SystemColors.WindowText;

            bool valid = widthOk && heightOk;
            btnNormalize.Enabled = valid;
            fieldPostersIssues.Text = valid ? "To fix: " : "Invalid size";
            fieldPostersIssues.ForeColor = valid ? SystemColors.ControlText : Color.Firebrick;
        }

        // красным: значение вне 1..10000, либо пропорция включена, а второе поле не удалось посчитать
        private static bool IsBad(string text, bool selfOk, bool otherOk, bool linked) =>
            text.Length > 0 && (!selfOk || (linked && !otherOk));

        // обновляет объект настроек в памяти; некорректные значения не записываются
        private void StoreSettings()
        {
            if (ParseSide(fieldPostersWidth.Text) is int width && ParseSide(fieldPostersHeight.Text) is int height)
            {
                _settings.PosterWidth = width;
                _settings.PosterHeight = height;
            }

            _settings.KeepProportion = checkProportion.Checked;
            if (comboProportions.SelectedItem is string proportion)
                _settings.Proportion = proportion;
        }

        private static int? ParseSide(string text) =>
            int.TryParse(text, out int value) && SizeLimits.IsValid(value) ? value : null;
    }
}