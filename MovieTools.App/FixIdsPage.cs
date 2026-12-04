using MovieTools.Core;

namespace MovieTools.App;

public partial class FixIdsPage : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly IdFixJournal _journal = new(IdFixJournal.DefaultPath);
    private List<string> _skipped = [];
    private int _noMatch;
    private bool _filling;
    private bool _busy;

    public FixIdsPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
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

        tableFixes.Rows.Clear();
        UpdateButtons();

        string movieLog = _settings.MovieLogPath;
        if (!File.Exists(movieLog))
        {
            ShowStatus("Set the movie log in Settings.", problem: true);
            return;
        }

        var sources = Sources();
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

    private List<CollectionSource> Sources() =>
    [
        new("Posters", _settings.PostersFolder, CollectionNaming.Posters),
        new("Quotes", _settings.QuotesFolder, CollectionNaming.Quotes),
        new("Soundtracks", _settings.SoundtracksFolder, CollectionNaming.Playlists),
    ];

    private void Fill(IdFixReport report)
    {
        _filling = true;
        try
        {
            foreach (var row in report.Rows)
            {
                var tableRow = tableFixes.Rows[tableFixes.Rows.Add()];
                tableRow.Cells[columnApply.Index].Value = row.Confident;
                tableRow.Cells[columnCollection.Index].Value = row.Collection;
                tableRow.Cells[columnCurrentName.Index].Value = row.OldName;

                var combo = (DataGridViewComboBoxCell)tableRow.Cells[columnNewName.Index];
                combo.Items.AddRange([.. row.NewNames]);
                combo.Value = row.NewNames[0];

                if (HintFor(row) is { } hint)
                {
                    tableRow.DefaultCellStyle.BackColor = Color.Khaki;
                    tableRow.Cells[columnCurrentName.Index].ToolTipText = hint;
                }

                tableRow.Tag = row;
            }
        }
        finally
        {
            _filling = false;
        }

        tableFixes.ClearSelection();
        tableFixes.CurrentCell = null;

        _noMatch = report.NoMatch;
        _skipped = report.Skipped;
        UpdateStatus();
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

    private bool IsChecked(DataGridViewRow row) => Convert.ToBoolean(row.Cells[columnApply.Index].Value);

    private void UpdateStatus()
    {
        var parts = new List<string>
        {
            tableFixes.Rows.Count == 0
                ? "Nothing to fix"
                : $"To rename: {tableFixes.Rows.Cast<DataGridViewRow>().Count(IsChecked)} of {tableFixes.Rows.Count}"
        };

        if (_noMatch > 0) parts.Add($"No match: {_noMatch}");
        if (_skipped.Count > 0) parts.Add($"Skipped (see Settings): {string.Join(", ", _skipped)}");

        ShowStatus(string.Join(" · ", parts), problem: _skipped.Count > 0);
    }

    private void ShowStatus(string text, bool problem = false)
    {
        fieldStatus.Text = text;
        fieldStatus.ForeColor = problem ? Color.Firebrick : SystemColors.ControlText;
    }

    private void UpdateButtons()
    {
        btnApply.Enabled = !_busy && tableFixes.Rows.Count > 0;
        btnUndo.Enabled = !_busy && _journal.HasEntries;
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