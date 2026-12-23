using System.Diagnostics;
using MovieTools.App.Helpers;
using MovieTools.Core.Files;
using MovieTools.Core.Posters;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class PostersPage : UserControl
{
    private readonly AppSettings _settings;
    private bool _updating;
    private bool _busy;
    private PosterScan? _scan;
    private bool _stale;
    private NormalizeStatus? _status;
    private int _statusRequestId;
    private string _shownFolder = "";
    private string _stamp = "";
    private readonly PosterSizeCache _sizes = new();
    private readonly Lock _fileAccess = new();

    public PostersPage(AppSettings settings)
    {
        InitializeComponent();
        columnNote.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        columnNote.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        _settings = settings;

        LoadSizeSettings();
        RefreshFolder();
    }

    public bool IsBusy => _busy;

    public void ReloadFolder()
    {
        if (Visible && !_busy && FolderStamp.Of(_settings.PostersFolder) != _stamp)
            RefreshFolder(clearTable: false);
    }

    public void OnShown()
    {
        bool folderChanged = _settings.PostersFolder != _shownFolder;
        if (!_busy && (folderChanged || _stale))
            RefreshFolder(clearTable: folderChanged);
    }

    public void MarkStale() => _stale = true;

    private async void BtnReorder_Click(object sender, EventArgs e)
    {
        ReloadScan();
        var check = ValidateTable();
        if (!CanReorder(check))
        {
            RefreshFolder(clearTable: false);
            MessageBox.Show("The folder has changed. Check the highlighted cells and try again.",
                "Reorder", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var folder = new PosterFolder(_settings.PostersFolder);
        var (renames, elapsed) = await RunBusyAsync(() => folder.Reorder(check.Placements));

        RefreshFolder(clearTable: renames is not null);

        if (renames is not null)
            ShowDone(renames.Count == 0 ? "No changes" : $"{renames.Count} renamed", elapsed);
    }

    private async void BtnNormalize_Click(object sender, EventArgs e)
    {
        if (SizeFromFields() is not PosterSize size) return;
        string path = _settings.PostersFolder;

        var (result, elapsed) = await RunBusyAsync(() =>
        {
            lock (_fileAccess)
                return new PosterNormalizer(path, _sizes).Run(size);
        });

        RefreshFolder(clearTable: result is not null);

        if (result is not null)
            ShowDone(Describe(result), elapsed);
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
        OnSideChanged(widthChanged: true);
    }

    private void ComboProportions_SelectedIndexChanged(object sender, EventArgs e) =>
        OnSideChanged(widthChanged: true);

    private void TimerSizeScan_Tick(object sender, EventArgs e)
    {
        timerSizeScan.Stop();
        if (!_busy)
            _ = RefreshStatusAsync();
    }

    private void TableRenamePosters_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (e.Control is not TextBox box) return;

        box.KeyPress -= CellEditor_KeyPress;

        if (tableRenamePosters.CurrentCell?.ColumnIndex == columnNote.Index)
        {
            box.MaxLength = 100;
            box.ShortcutsEnabled = true;
            return;
        }

        box.MaxLength = 5;
        box.ShortcutsEnabled = false;
        box.KeyPress += CellEditor_KeyPress;
    }

    private void CellEditor_KeyPress(object? sender, KeyPressEventArgs e) => InputGuards.DigitsOnly(e);

    private void TableRenamePosters_CellEndEdit(object sender, DataGridViewCellEventArgs e)
    {
        KeepSingleAnchor(e.RowIndex, e.ColumnIndex);
        ValidateTable();
    }

    private void TableRenamePosters_UserDeletedRow(object sender, DataGridViewRowEventArgs e) => ValidateTable();

    private void TableRenamePosters_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
    {
        if (tableRenamePosters.Rows[e.RowIndex].IsNewRow) return;

        var bounds = new Rectangle(
            e.RowBounds.Left, e.RowBounds.Top, tableRenamePosters.RowHeadersWidth - 6, e.RowBounds.Height);

        TextRenderer.DrawText(e.Graphics, (e.RowIndex + 1).ToString(), tableRenamePosters.Font,
            bounds, SystemColors.ControlText, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }

    private void KeepSingleAnchor(int rowIndex, int columnIndex)
    {
        var row = tableRenamePosters.Rows[rowIndex];
        if (row.IsNewRow) return;

        if (columnIndex == columnBefore.Index && CellText(row, columnBefore).Trim().Length > 0)
            row.Cells[columnAfter.Index].Value = null;
        else if (columnIndex == columnAfter.Index && CellText(row, columnAfter).Trim().Length > 0)
            row.Cells[columnBefore.Index].Value = null;
    }

    private void RefreshFolder(bool clearTable = true)
    {
        _shownFolder = _settings.PostersFolder;
        _stamp = FolderStamp.Of(_shownFolder);
        _stale = false;

        ReloadScan();
        ShowCount();

        if (clearTable)
        {
            tableRenamePosters.Rows.Clear();
            _status = null;
        }

        ValidateTable();
        UpdateIssues();
        _ = RefreshStatusAsync();
    }

    private void ReloadScan()
    {
        _scan = ReadScan();
        tableRenamePosters.Enabled = _scan is { CanEdit: true };
    }

    private PosterScan? ReadScan()
    {
        string path = _settings.PostersFolder;
        if (!Directory.Exists(path)) return null;

        try
        {
            return new PosterFolder(path).Scan();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private void ShowCount()
    {
        string path = _settings.PostersFolder;

        (fieldPostersCount.Text, fieldPostersCount.ForeColor) = _scan is not null
            ? ($"Posters: {_scan.Count}", SystemColors.ControlText)
            : string.IsNullOrEmpty(path)
                ? ("Set the folder in Settings", SystemColors.GrayText)
                : ("Folder not found", Color.Firebrick);
    }

    private async Task<(T? Result, TimeSpan Elapsed)> RunBusyAsync<T>(Func<T> work) where T : class
    {
        var timer = Stopwatch.StartNew();
        SetBusy(true);
        try
        {
            return (await Task.Run(work), timer.Elapsed);
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return (null, timer.Elapsed);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Enabled = !busy;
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

    private static string Describe(NormalizeResult result)
    {
        var parts = new List<string>();
        if (result.Converted > 0) parts.Add($"{result.Converted} converted");
        if (result.ResizedLines.Count > 0) parts.Add($"{result.ResizedLines.Count} resized");
        if (result.Renames.Count > 0) parts.Add($"{result.Renames.Count} renamed");

        return parts.Count == 0 ? "Nothing to fix" : string.Join(", ", parts);
    }

    private PlacementTableCheck ValidateTable()
    {
        var rows = tableRenamePosters.Rows.Cast<DataGridViewRow>().Where(r => !r.IsNewRow).ToList();
        var existing = _scan?.Files.Select(f => f.Number).ToHashSet() ?? [];

        var input = rows
            .Select(r => new PlacementRowInput(
                CellText(r, columnPoster), CellText(r, columnBefore), CellText(r, columnAfter)))
            .ToList();
        var check = PlacementTableValidator.Check(input, existing);

        for (int i = 0; i < rows.Count; i++)
        {
            var cells = rows[i].Cells;
            ApplyCheck(cells[columnPoster.Index], check.Rows[i].Poster);
            ApplyCheck(cells[columnBefore.Index], check.Rows[i].Before);
            ApplyCheck(cells[columnAfter.Index], check.Rows[i].After);
        }

        btnReorder.Enabled = CanReorder(check);
        btnClear.Enabled = rows.Count > 0;
        return check;
    }

    private bool CanReorder(PlacementTableCheck check) =>
        tableRenamePosters.Enabled && !check.HasErrors && check.Placements.Count > 0;

    private static string CellText(DataGridViewRow row, DataGridViewColumn column) =>
        Convert.ToString(row.Cells[column.Index].Value) ?? "";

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

    private PosterSize? SizeFromFields() =>
        SizeLimits.Parse(fieldPostersWidth.Text) is int width && SizeLimits.Parse(fieldPostersHeight.Text) is int height
            ? new PosterSize(width, height)
            : null;

    private void HandleSizeKey(KeyPressEventArgs e)
    {
        if (e.KeyChar != (char)Keys.Enter)
        {
            InputGuards.DigitsOnly(e);
            return;
        }

        e.Handled = true;
        if (tableRenamePosters.Enabled)
            tableRenamePosters.Focus();
    }

    private void LoadSizeSettings()
    {
        WithoutEvents(() =>
        {
            comboProportions.SelectedIndex = Math.Max(comboProportions.Items.IndexOf(_settings.Proportion), 0);
            checkProportion.Checked = _settings.KeepProportion;
            comboProportions.Enabled = checkProportion.Checked;
            fieldPostersWidth.Text = _settings.PosterWidth.ToString();
            fieldPostersHeight.Text = _settings.PosterHeight.ToString();
        });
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

    private void SyncSides(bool widthChanged)
    {
        if (!checkProportion.Checked) return;
        if (!AspectRatio.TryParse(comboProportions.SelectedItem as string, out var ratio)) return;

        var source = widthChanged ? fieldPostersWidth : fieldPostersHeight;
        var target = widthChanged ? fieldPostersHeight : fieldPostersWidth;

        int? side = SizeLimits.Parse(source.Text) is int value ? ratio.Counterpart(value, widthChanged) : null;
        WithoutEvents(() => target.Text = side?.ToString() ?? "");
    }

    private void WithoutEvents(Action action)
    {
        _updating = true;
        try { action(); }
        finally { _updating = false; }
    }

    private void UpdateSizeState()
    {
        bool widthOk = SizeLimits.Parse(fieldPostersWidth.Text) is not null;
        bool heightOk = SizeLimits.Parse(fieldPostersHeight.Text) is not null;
        bool linked = checkProportion.Checked;

        fieldPostersWidth.ForeColor = IsBad(fieldPostersWidth.Text, widthOk, heightOk, linked)
            ? Color.Firebrick : SystemColors.WindowText;
        fieldPostersHeight.ForeColor = IsBad(fieldPostersHeight.Text, heightOk, widthOk, linked)
            ? Color.Firebrick : SystemColors.WindowText;

        UpdateIssues();
    }

    private static bool IsBad(string text, bool selfOk, bool otherOk, bool linked) =>
        text.Length > 0 && (!selfOk || (linked && !otherOk));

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

    private void ScheduleStatusRefresh()
    {
        timerSizeScan.Stop();
        timerSizeScan.Start();
    }

    private async Task RefreshStatusAsync()
    {
        int requestId = ++_statusRequestId;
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
            status = await Task.Run(() =>
            {
                lock (_fileAccess)
                    return new PosterNormalizer(path, _sizes).Inspect(size);
            });
        }
        catch (Exception)
        {
            status = null;
        }

        if (requestId != _statusRequestId || IsDisposed) return;

        _status = status;
        UpdateIssues();
    }

    private void UpdateIssues()
    {
        if (_busy) return;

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
            if (status.ToConvert > 0) resize.Add($"To convert: {status.ToConvert}");
            if (status.NameTaken > 0)
            {
                resize.Add($"Name taken: {status.NameTaken}");
                resizeProblem = true;
            }
            if (status.ToResize > 0) resize.Add($"To resize: {status.ToResize}");
            if (status.Unreadable > 0)
            {
                resize.Add($"Unreadable: {status.Unreadable}");
                resizeProblem = true;
            }
            if (status.ToRenumber > 0) renumber = $"To renumber: {status.ToRenumber}";
        }

        bool renumberBlocked = _scan is { CanEdit: false };
        ShowIssues(string.Join(" · ", resize), resizeProblem, renumber, renumberBlocked,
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
}