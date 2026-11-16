using MovieTools.Core;

namespace MovieTools.App
{
    public partial class PostersPage : UserControl
    {
        private const string LogFileName = "poster_log.txt";

        private readonly AppSettings _settings;
        private bool _updating;     // true, пока значения в полях меняет сама программа
        private bool _busy;         // true, пока выполняется длинная операция
        private PosterScan? _scan;  // результат чтения папки; null, если папки нет
        private NormalizeStatus? _status; // что нужно исправить; null, пока не посчитано
        private int _statusVersion;       // номер последнего запроса: старые результаты отбрасываются
        private PosterFolder? _undoFolder; // папка последней операции, которую можно откатить
        private RenameBatch? _lastBatch;   // что именно было переименовано

        public PostersPage(AppSettings settings)
        {
            InitializeComponent();
            _settings = settings;

            ClearUndo();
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
            ClearUndo(); // откат относился к прежней папке
            RefreshFolder();
        }

        private void BtnReorder_Click(object sender, EventArgs e)
        {
            try
            {
                var folder = new PosterFolder(_settings.PostersFolder);

                RefreshFolder(clearTable: false); // файлы могли измениться снаружи, поэтому читаем папку заново
                var check = ValidateTable();
                if (!btnReorder.Enabled)
                {
                    MessageBox.Show("The folder has changed. Check the highlighted cells and try again.",
                        "Reorder", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var batch = folder.Reorder(check.Moves);
                if (batch.Renames.Count == 0)
                {
                    RefreshFolder("no changes");
                    return;
                }

                _undoFolder = folder;
                _lastBatch = batch;
                btnUndo.Enabled = true;

                WriteLog("Reorder posters", batch.Renames.Select(r => $"{r.OldName} → {r.NewName}"));
                RefreshFolder($"{batch.Renames.Count} renamed");
            }
            catch (Exception ex)
            {
                ShowError(ex);
                RefreshFolder(clearTable: false); // таблицу не стираем, но папку перечитываем
            }
        }

        private void BtnUndo_Click(object sender, EventArgs e)
        {
            if (_undoFolder is null || _lastBatch is null) return;

            var batch = _lastBatch;
            try
            {
                _undoFolder.Undo(batch);
                WriteLog("Undo", batch.Renames.Select(r => $"{r.NewName} → {r.OldName}"));
                ClearUndo();
                RefreshFolder($"{batch.Renames.Count} restored");
            }
            catch (Exception ex)
            {
                ShowError(ex);
                ClearUndo(); // после сбоя или внешних изменений отмена больше недоступна
                RefreshFolder();
            }
        }

        // ресайз несовпадающих постеров и сплошная нумерация; выполняется в фоне
        private async void BtnNormalize_Click(object sender, EventArgs e)
        {
            if (SizeFromFields() is not PosterSize size) return;
            string path = _settings.PostersFolder;

            SetBusy(true);
            try
            {
                var result = await Task.Run(() => new PosterNormalizer(path).Run(size));

                var renames = result.Renames.Renames;
                if (renames.Count > 0)
                {
                    _undoFolder = new PosterFolder(path);
                    _lastBatch = result.Renames; // откатываются только имена, ресайз вернуть нельзя
                    btnUndo.Enabled = true;
                }

                WriteLog("Resize posters", result.ResizedLines);
                WriteLog("Renumber posters", renames.Select(r => $"{r.OldName} → {r.NewName}"));

                var summary = new List<string>();
                if (result.ResizedLines.Count > 0) summary.Add($"{result.ResizedLines.Count} resized");
                if (renames.Count > 0) summary.Add($"{renames.Count} renamed");
                RefreshFolder(summary.Count > 0 ? string.Join(" · ", summary) : "nothing to fix");
            }
            catch (Exception ex)
            {
                ShowError(ex);
                RefreshFolder(clearTable: false);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            tableRenamePosters.Rows.Clear();
            ValidateTable();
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

        private void TableRenamePosters_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is not TextBox box) return;

            box.MaxLength = 5;
            box.ShortcutsEnabled = false; // без вставки из буфера и контекстного меню
            box.KeyPress -= CellEditor_KeyPress; // редактор один на всю таблицу, подписываемся один раз
            box.KeyPress += CellEditor_KeyPress;
        }

        private void CellEditor_KeyPress(object? sender, KeyPressEventArgs e) => InputGuards.DigitsOnly(e);

        private void TableRenamePosters_CellEndEdit(object sender, DataGridViewCellEventArgs e) => ValidateTable();

        private void TableRenamePosters_UserDeletedRow(object sender, DataGridViewRowEventArgs e) => ValidateTable();

        // ===================== Папка и отмена =====================

        // вызывается, когда пользователь возвращается в окно: папка могла измениться снаружи
        public void ReloadFolder()
        {
            if (!Visible || _busy) return;
            RefreshFolder(clearTable: false); // введённые строки остаются, их проверка пересчитывается
        }

        // читает папку, обновляет путь и счётчик; note дописывается к счётчику (результат операции).
        // clearTable = true означает, что содержимое папки поменялось по нашей вине: таблица и результат проверки сбрасываются
        private void RefreshFolder(string? note = null, bool clearTable = true)
        {
            string path = _settings.PostersFolder;
            bool exists = Directory.Exists(path);

            fieldPostersFolder.Text = path;
            fieldPostersFolder.ForeColor = exists ? SystemColors.ControlText : Color.Firebrick;

            _scan = exists ? new PosterFolder(path).Scan() : null;
            fieldPostersCount.Text = _scan is null ? "Posters: " : $"Posters: {_scan.Count}";
            if (note is not null)
                fieldPostersCount.Text += $" · {note}";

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

        private void ClearUndo()
        {
            _undoFolder = null;
            _lastBatch = null;
            btnUndo.Enabled = false;
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            Enabled = !busy; // у дочерних элементов собственное состояние Enabled сохраняется
            UseWaitCursor = busy;

            if (busy)
            {
                fieldPostersIssues.Text = "Working…";
                fieldPostersIssues.ForeColor = SystemColors.ControlText;
            }
        }

        // операция уже выполнена, поэтому сбой журнала не отменяет её, а только сообщается
        private void WriteLog(string title, IEnumerable<string> lines)
        {
            try
            {
                var path = System.IO.Path.Combine(_settings.ToolsFolder, LogFileName);
                new OperationLog(path).Append(title, lines);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"The operation succeeded, but the log was not written: {ex.Message}",
                    "Log", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static void ShowError(Exception ex) =>
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        // ===================== Таблица From | To =====================

        // проверяет все строки, красит ячейки и решает, доступна ли кнопка «Переставить»
        private MoveTableCheck ValidateTable()
        {
            var gridRows = tableRenamePosters.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
            var existing = _scan?.Files.Select(f => f.Number).ToHashSet() ?? new HashSet<int>();

            var input = gridRows
                .Select(r => new RowInput(CellText(r, columnFrom), CellText(r, columnTo)))
                .ToList();
            var check = MoveTableValidator.Check(input, existing);

            for (int i = 0; i < gridRows.Count; i++)
            {
                ApplyCheck(gridRows[i].Cells[columnFrom.Index], check.Rows[i].From);
                ApplyCheck(gridRows[i].Cells[columnTo.Index], check.Rows[i].To);
            }

            btnReorder.Enabled = tableRenamePosters.Enabled && !check.HasErrors && check.Moves.Count > 0;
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

            if (version != _statusVersion) return; // пока считали, появился более свежий запрос
            _status = status;
            UpdateIssues();
        }

        // единственное место, где пишется подпись справа внизу и включается кнопка-палочка
        private void UpdateIssues()
        {
            if (SizeFromFields() is null)
            {
                ShowIssues("Invalid size", problem: true, canFix: false);
                return;
            }

            var parts = new List<string>();
            bool problem = false;

            if (_scan is { } scan)
            {
                if (scan.Unnumbered.Count > 0) { parts.Add($"no number {scan.Unnumbered.Count}"); problem = true; }
                if (scan.DuplicateNumbers.Count > 0) { parts.Add($"repeated {scan.DuplicateNumbers.Count}"); problem = true; }
            }

            if (_status is { } status)
            {
                if (status.ToResize > 0) parts.Add($"resize {status.ToResize}");
                if (status.ToRenumber > 0) parts.Add($"renumber {status.ToRenumber}");
                if (status.Unreadable > 0) { parts.Add($"unreadable {status.Unreadable}"); problem = true; }
            }

            string text = parts.Count == 0 ? "" : "To fix: " + string.Join(" · ", parts);
            ShowIssues(text, problem, canFix: _status is { NeedsFix: true });
        }

        private void ShowIssues(string text, bool problem, bool canFix)
        {
            fieldPostersIssues.Text = text;
            fieldPostersIssues.ForeColor = problem ? Color.Firebrick : SystemColors.ControlText;
            btnNormalize.Enabled = canFix;
        }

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