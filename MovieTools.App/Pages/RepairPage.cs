using MovieTools.App.Helpers;
using MovieTools.Core.Collections;
using MovieTools.Core.IdFix;
using MovieTools.Core.Movies;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class RepairPage : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly IdFixJournal _journal = new(IdFixJournal.DefaultPath);
    private List<string> _skipped = [];
    private bool _filling;
    private bool _busy;
    private int _fixable;
    private string _signature = "";

    public RepairPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
        columnApply.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        tableFixes.DataError += TableFixes_DataError;
        _settings = settings;
        _catalog = catalog;
        UpdateButtons();
    }

    public event EventHandler? FilesChanged;

    public bool IsBusy => _busy;

    public void ClearHistory()
    {
        try
        {
            _journal.Clear();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return;
        }
    }

    public async Task LoadAsync()
    {
        if (_busy) return;

        string signature = Signature();
        tableFixes.Rows.Clear();
        _fixable = 0;
        UpdateButtons();

        string movieLog = _settings.MovieLogPath;
        if (!File.Exists(movieLog))
        {
            _signature = signature;
            ShowStatus("Set the movie log in Settings.", problem: true);
            return;
        }

        var sources = CollectionSources.From(_settings);
        SetBusy(true, "Reading the movie log…");
        try
        {
            var report = await Task.Run(() =>
            {
                _catalog.Refresh(movieLog);
                return IdFixService.Build(sources, _catalog.Entries.Select(entry => entry.Id));
            });

            if (_catalog.Entries.Count == 0)
                ShowStatus("The movie log has no entries.", problem: true);
            else
                Fill(report);

            _signature = signature;
        }
        catch (Exception ex)
        {
            ShowStatus(ex.Message, problem: true);
        }
        finally
        {
            SetBusy(false);
        }
    }

    public async Task RefreshIfChangedAsync()
    {
        if (!Visible || _busy || Signature() == _signature) return;

        await LoadAsync();
    }

    private string Signature() =>
        PathStamp.Of(_settings.MovieLogPath, _settings.PostersFolder, _settings.QuotesFolder, _settings.PlaylistsFolder);

    private void TableFixes_DataError(object? sender, DataGridViewDataErrorEventArgs e)
    {
        e.ThrowException = false;
        ShowStatus($"Table error (column {e.ColumnIndex}, row {e.RowIndex}): {e.Exception?.Message}", problem: true);
    }

    private async void BtnFixApply_Click(object sender, EventArgs e)
    {
        tableFixes.EndEdit();
        var changes = SelectedChanges();
        if (changes.Count == 0)
        {
            ShowStatus("Nothing selected.");
            return;
        }

        await RunAsync("Renaming…", "renamed", () => IdFixService.Apply(changes, _journal));
    }

    private async void BtnFixUndo_Click(object sender, EventArgs e) =>
        await RunAsync("Undoing…", "restored", () => IdFixService.Undo(_journal));

    private void TableFixes_CurrentCellDirtyStateChanged(object sender, EventArgs e)
    {
        if (tableFixes.IsCurrentCellDirty)
            tableFixes.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void TableFixes_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (!_filling && e.ColumnIndex == columnApply.Index)
            UpdateStatus();
    }

    private async Task RunAsync(string statusText, string verb, Func<IdFixOutcome> work)
    {
        IdFixOutcome? outcome = null;
        SetBusy(true, statusText);
        try
        {
            outcome = await Task.Run(work);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
            ActiveControl = null;
        }

        if (outcome is null) return;

        FilesChanged?.Invoke(this, EventArgs.Empty);
        ShowOutcome(outcome, verb);
        await LoadAsync();
    }

    private void Fill(IdFixReport report)
    {
        _filling = true;
        try
        {
            foreach (var row in report.Rows)
                AddRow(row);
        }
        finally
        {
            _filling = false;
        }

        _fixable = report.Rows.Count(row => row.NewNames.Count > 0);
        tableFixes.ClearSelection();
        tableFixes.CurrentCell = null;

        _skipped = report.Skipped;
        UpdateStatus();
    }

    private void AddRow(IdFixRow row)
    {
        var tableRow = tableFixes.Rows[tableFixes.Rows.Add()];
        tableRow.Tag = row;
        tableRow.Cells[columnCollection.Index].Value = row.Collection;
        tableRow.Cells[columnCurrentName.Index].Value = row.OldName;
        tableRow.Cells[columnCurrentName.Index].ToolTipText = HintFor(row) ?? "";
        tableRow.Cells[columnApply.Index].Value = row.Confident;

        var combo = (DataGridViewComboBoxCell)tableRow.Cells[columnNewName.Index];
        combo.Items.AddRange([.. row.NewNames]);
        combo.Value = row.NewNames[0];

        if (!row.Confident || row.Distance > 0)
            tableRow.DefaultCellStyle.BackColor = Color.Khaki;
    }

    private static string? HintFor(IdFixRow row) =>
        !row.Confident ? "Several possible matches: pick the right name and tick the row."
        : row.Distance > 0 ? "The names differ by letters, not only by punctuation: check before applying."
        : null;

    private List<IdFixChange> SelectedChanges() =>
    [
        .. tableFixes.Rows.Cast<DataGridViewRow>()
            .Where(IsChecked)
            .Select(row => (Row: (IdFixRow)row.Tag!, NewName: Convert.ToString(row.Cells[columnNewName.Index].Value)))
            .Where(item => !string.IsNullOrEmpty(item.NewName))
            .Select(item => new IdFixChange(item.Row.Collection, item.Row.Folder, item.Row.OldName, item.NewName!))
    ];

    private bool IsChecked(DataGridViewRow row) => row.Cells[columnApply.Index].Value is true;

    private void UpdateStatus()
    {
        var parts = new List<string>
        {
            _fixable == 0
                ? "Nothing to fix"
                : $"To rename: {tableFixes.Rows.Cast<DataGridViewRow>().Count(IsChecked)} of {_fixable}"
        };

        if (_skipped.Count > 0) parts.Add($"No folder: {string.Join(", ", _skipped)}");

        ShowStatus(string.Join(" · ", parts), problem: _skipped.Count > 0);
    }

    private void UpdateButtons()
    {
        btnApply.Enabled = !_busy && _fixable > 0;
        btnUndo.Enabled = !_busy && _journal.HasEntries;
    }

    private void ShowStatus(string text, bool problem = false)
    {
        fieldStatus.Text = text;
        fieldStatus.ForeColor = problem ? Color.Firebrick : SystemColors.ControlText;
    }

    private void SetBusy(bool busy, string? text = null)
    {
        _busy = busy;
        tableFixes.Enabled = !busy;
        UseWaitCursor = busy;
        UpdateButtons();

        if (text is not null)
            ShowStatus(text);
    }

    private static void ShowOutcome(IdFixOutcome outcome, string verb)
    {
        string text = $"{outcome.Renamed} {verb}";
        if (outcome.Errors.Count > 0)
            text += Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, outcome.Errors);

        MessageBox.Show(text, "Fix ids", MessageBoxButtons.OK,
            outcome.Errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
    }
}