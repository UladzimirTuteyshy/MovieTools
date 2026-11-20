using System.Diagnostics;
using MovieTools.Core;

namespace MovieTools.App
{
    public partial class PostersPage : UserControl
    {
        private readonly AppSettings _settings;
        private bool _updating;           // true, пока значения в полях меняет сама программа
        private bool _busy;               // true, пока выполняется длинная операция
        private PosterScan? _scan;        // результат чтения папки; null, если папки нет
        private NormalizeStatus? _status; // что нужно исправить; null, пока не посчитано
        private int _statusVersion;       // номер последнего запроса: старые результаты отбрасываются

        public PostersPage(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            LoadSizeSettings();
            RefreshFolder();
        }

        /// <summary>true, пока идёт перестановка, ресайз или нумерация: окно в это время закрывать нельзя.</summary>
        public bool IsBusy => _busy;

        // вызывается, когда пользователь возвращается в окно: папка могла измениться снаружи
        public void ReloadFolder()
        {
            if (!Visible || _busy) return;
            RefreshFolder(clearTable: false); // введённые строки остаются, их проверка пересчитывается
        }

        // ===================== События: папка и действия =====================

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

        // перестановка по таблице; тяжёлая часть выполняется в фоне
        private async void BtnReorder_Click(object sender, EventArgs e)
        {
            ReloadScan(); // файлы могли измениться снаружи: читаем папку заново
            var check = ValidateTable();
            if (!btnReorder.Enabled)
            {
                RefreshFolder(clearTable: false);
                MessageBox.Show("The folder has changed. Check the highlighted cells and try again.",
                    "Reorder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var folder = new PosterFolder(_settings.PostersFolder);
            var placements = check.Placements;

            RenameBatch? batch = null;
            var timer = Stopwatch.StartNew();
            SetBusy(true);
            try
            {
                batch = await Task.Run(() => folder.Reorder(placements));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                timer.Stop();
                SetBusy(false); // всё, что обновляет интерфейс, делаем уже после снятия блокировки
            }

            RefreshFolder(clearTable: batch is not null); // при сбое таблицу не стираем

            if (batch is not null)
                ShowDone(batch.Renames.Count == 0 ? "No changes" : $"{batch.Renames.Count} renamed", timer.Elapsed);
        }

        // ресайз несовпадающих постеров и сплошная нумерация; тяжёлая часть выполняется в фоне
        private async void BtnNormalize_Click(object sender, EventArgs e)
        {
            if (SizeFromFields() is not PosterSize size) return;
            string path = _settings.PostersFolder;

            NormalizeResult? result = null;
            var timer = Stopwatch.StartNew();
            SetBusy(true);
            try
            {
                result = await Task.Run(() => new PosterNormalizer(path).Run(size));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
            finally
            {
                timer.Stop();
                SetBusy(false);
            }

            RefreshFolder(clearTable: result is not null);

            if (result is null) return;

            var parts = new List<string>();
            if (result.ResizedLines.Count > 0) parts.Add($"{result.ResizedLines.Count} resized");
            if (result.Renames.Renames.Count > 0) parts.Add($"{result.Renames.Renames.Count} renamed");
            ShowDone(parts.Count == 0 ? "Nothing to fix" : string.Join(", ", parts), timer.Elapsed);
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            tableRenamePosters.Rows.Clear();
            ValidateTable();
        }

        // ===================== События: размер =====================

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
            ScheduleStatusRefresh();
        }

        private void ComboProportions_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updating) return;

            SyncSides(widthChanged: true);
            UpdateSizeState();
            StoreSettings();
            ScheduleStatusRefresh();
        }

        private void TimerSizeScan_Tick(object sender, EventArgs e)
        {
            timerSizeScan.Stop();
            if (_busy) return;

            _ = RefreshStatusAsync();
        }

        // ===================== События: таблица =====================

        private void TableRenamePosters_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is not TextBox box) return;

            box.MaxLength = 5;
            box.ShortcutsEnabled = false; // без вставки из буфера и контекстного меню
            box.KeyPress -= CellEditor_KeyPress; // редактор один на всю таблицу, подписываемся один раз
            box.KeyPress += CellEditor_KeyPress;
        }

        private void CellEditor_KeyPress(object? sender, KeyPressEventArgs e) => InputGuards.DigitsOnly(e);

        private void TableRenamePosters_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            KeepSingleAnchor(e.RowIndex, e.ColumnIndex);
            ValidateTable();
        }

        private void TableRenamePosters_UserDeletedRow(object sender, DataGridViewRowEventArgs e) => ValidateTable();

        // в строке заполняется одна из ячеек Before или After: новая запись вытесняет парную
        private void KeepSingleAnchor(int rowIndex, int columnIndex)
        {
            var row = tableRenamePosters.Rows[rowIndex];
            if (row.IsNewRow) return;

            if (columnIndex == columnBefore.Index && CellText(row, columnBefore).Trim().Length > 0)
                row.Cells[columnAfter.Index].Value = null;
            else if (columnIndex == columnAfter.Index && CellText(row, columnAfter).Trim().Length > 0)
                row.Cells[columnBefore.Index].Value = null;
        }

        // ===================== Папка =====================

        // читает папку и обновляет путь и счётчик.
        // clearTable = true означает, что содержимое папки поменялось по нашей вине: таблица и результат проверки сбрасываются
        private void RefreshFolder(bool clearTable = true)
        {
            string path = _settings.PostersFolder;
            bool exists = Directory.Exists(path);

            fieldPostersFolder.Text = path;
            fieldPostersFolder.ForeColor = exists ? SystemColors.ControlText : Color.Firebrick;

            _scan = exists ? new PosterFolder(path).Scan() : null;
            fieldPostersCount.Text = _scan is not null
                ? $"Posters: {_scan.Count}"
                : string.IsNullOrEmpty(path) ? "Choose a folder" : "Folder not found";

            if (clearTable)
            {
                tableRenamePosters.Rows.Clear(); // номера прежней папки больше не годятся
                _status = null;
            }
            tableRenamePosters.Enabled = _scan is { CanEdit: true };
            ValidateTable();
            UpdateIssues();

            _ = RefreshStatusAsync(); // размеры и нумерацию считаем в фоне
        }

        // только читает папку, без тяжёлой фоновой проверки размеров
        private void ReloadScan()
        {
            string path = _settings.PostersFolder;
            _scan = Directory.Exists(path) ? new PosterFolder(path).Scan() : null;
            tableRenamePosters.Enabled = _scan is { CanEdit: true };
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            Enabled = !busy; // у дочерних элементов собственное состояние Enabled сохраняется
            UseWaitCursor = busy;

            if (busy)
            {
                fieldPostersToResize.Text = "Working…";
                fieldPostersToResize.ForeColor = SystemColors.ControlText;
                fieldPostersToRenumber.Text = "";
            }
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private static void ShowDone(string text, TimeSpan elapsed) =>
            MessageBox.Show($"{text}\nTime: {elapsed.TotalSeconds:0.0} s", "Done",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ===================== Таблица Poster | Before | After =====================

        // проверяет все строки, красит ячейки, нумерует строки и решает, доступны ли кнопки «Переставить» и «Очистить»
        private PlacementTableCheck ValidateTable()
        {
            var gridRows = tableRenamePosters.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
            var existing = _scan?.Files.Select(f => f.Number).ToHashSet() ?? [];

            var input = gridRows
                .Select(r => new PlacementRowInput(
                    CellText(r, columnPoster), CellText(r, columnBefore), CellText(r, columnAfter)))
                .ToList();
            var check = PlacementTableValidator.Check(input, existing);

            for (int i = 0; i < gridRows.Count; i++)
            {
                var row = gridRows[i];
                ApplyCheck(row.Cells[columnPoster.Index], check.Rows[i].Poster);
                ApplyCheck(row.Cells[columnBefore.Index], check.Rows[i].Before);
                ApplyCheck(row.Cells[columnAfter.Index], check.Rows[i].After);
            }

            btnReorder.Enabled = tableRenamePosters.Enabled && !check.HasErrors && check.Placements.Count > 0;
            btnClear.Enabled = gridRows.Count > 0; // чистить нечего, пока в таблице нет введённых строк
            return check;
        }

        private static string CellText(DataGridViewRow row, DataGridViewColumn column) =>
            Convert.ToString(row.Cells[column.Index].Value) ?? "";

        // подсказка с причиной показывается при наведении на ячейку
        private static void ApplyCheck(DataGridViewCell cell, CellCheck check)
        {
            cell.Style.BackColor = check.State switch
            {
                CellState.Error => Color.LightCoral,
                CellState.Warning => Color.Khaki,
                _ => Color.Empty
            };
            cell.ToolTipText = check.Message ?? "";
        }

        // ===================== Размер постеров =====================

        private PosterSize? SizeFromFields() =>
            ParseSide(fieldPostersWidth.Text) is int width && ParseSide(fieldPostersHeight.Text) is int height
                ? new PosterSize(width, height)
                : null;

        private void HandleSizeKey(KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // без звукового сигнала

                // уходим из поля ввода; у отключённого элемента фокус не принимается, поэтому запасной вариант
                Control next = tableRenamePosters.Enabled ? tableRenamePosters : btnPostersFolder;
                next.Focus();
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
            ScheduleStatusRefresh();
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

        // подсветка полей размера
        private void UpdateSizeState()
        {
            bool widthOk = ParseSide(fieldPostersWidth.Text) is not null;
            bool heightOk = ParseSide(fieldPostersHeight.Text) is not null;
            bool linked = checkProportion.Checked;

            fieldPostersWidth.ForeColor = IsBad(fieldPostersWidth.Text, widthOk, heightOk, linked)
                ? Color.Firebrick : SystemColors.WindowText;
            fieldPostersHeight.ForeColor = IsBad(fieldPostersHeight.Text, heightOk, widthOk, linked)
                ? Color.Firebrick : SystemColors.WindowText;

            UpdateIssues();
        }

        // красным: значение вне 1..10000, либо пропорция включена, а второе поле не удалось посчитать
        private static bool IsBad(string text, bool selfOk, bool otherOk, bool linked) =>
            text.Length > 0 && (!selfOk || (linked && !otherOk));

        // обновляет объект настроек в памяти; некорректные значения не записываются
        private void StoreSettings()
        {
            if (SizeFromFields() is { } size)
            {
                _settings.PosterWidth = size.Width;
                _settings.PosterHeight = size.Height;
            }

            _settings.KeepProportion = checkProportion.Checked;
            if (comboProportions.SelectedItem is string proportion)
                _settings.Proportion = proportion;
        }

        private static int? ParseSide(string text) =>
            int.TryParse(text, out int value) && SizeLimits.IsValid(value) ? value : null;

        // ===================== Что нужно исправить =====================

        // пересчёт после паузы в вводе, а не на каждую цифру
        private void ScheduleStatusRefresh()
        {
            timerSizeScan.Stop();
            timerSizeScan.Start();
        }

        // читает размеры и считает нумерацию в фоне, чтобы окно не замирало
        private async Task RefreshStatusAsync()
        {
            int version = ++_statusVersion;
            string path = _settings.PostersFolder;

            if (!Directory.Exists(path) || SizeFromFields() is not PosterSize size)
            {
                _status = null;
                UpdateIssues();
                return;
            }

            NormalizeStatus? status;
            try
            {
                status = await Task.Run(() => new PosterNormalizer(path).Inspect(size));
            }
            catch (Exception)
            {
                status = null; // папка могла исчезнуть во время чтения
            }

            // пока считали, мог появиться более свежий запрос или закрыться окно
            if (version != _statusVersion || IsDisposed) return;

            _status = status;
            UpdateIssues();
        }

        // единственное место, где пишутся подписи внизу и включается кнопка-палочка
        private void UpdateIssues()
        {
            if (_busy) return; // во время операции подписи показывают «Working…»

            if (SizeFromFields() is null)
            {
                ShowIssues("Invalid size", resizeProblem: true, renumber: "", renumberProblem: false, canFix: false);
                return;
            }

            var resize = new List<string>();
            string renumber = "";
            bool resizeProblem = false;

            if (_status is { } status)
            {
                if (status.ToResize > 0) resize.Add($"To resize: {status.ToResize}");
                if (status.Unreadable > 0) { resize.Add($"Unreadable: {status.Unreadable}"); resizeProblem = true; }
                if (status.ToRenumber > 0) renumber = $"To renumber: {status.ToRenumber}";
            }

            // красным: перестановка заблокирована, пока палочка не пронумерует папку заново
            bool blocked = _scan is { CanEdit: false };

            ShowIssues(string.Join(" · ", resize), resizeProblem, renumber, blocked,
                       canFix: _status is { NeedsFix: true });
        }

        private void ShowIssues(string resize, bool resizeProblem, string renumber, bool renumberProblem, bool canFix)
        {
            fieldPostersToResize.Text = resize;
            fieldPostersToResize.ForeColor = resizeProblem ? Color.Firebrick : SystemColors.ControlText;
            fieldPostersToRenumber.Text = renumber;
            fieldPostersToRenumber.ForeColor = renumberProblem ? Color.Firebrick : SystemColors.ControlText;
            btnNormalize.Enabled = canFix;
        }

        // номер строки в заголовке: строки выполняются сверху вниз, поэтому порядок должен быть виден
        private void TableRenamePosters_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            if (tableRenamePosters.Rows[e.RowIndex].IsNewRow) return;

            var bounds = new Rectangle(
                e.RowBounds.Left, e.RowBounds.Top, tableRenamePosters.RowHeadersWidth - 6, e.RowBounds.Height);

            TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), tableRenamePosters.Font,
                bounds, SystemColors.ControlText, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }
}