using MovieTools.Core;

namespace MovieTools.App;

public partial class UnsortedPage : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly List<UnsortedFile> _external = [];
    private Dictionary<string, CollectionSource> _sources = [];
    private UnsortedReport? _report;
    private int _duplicates;
    private bool _filling;
    private bool _busy;

    public UnsortedPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
        _settings = settings;
        _catalog = catalog;
        tableFiles.DataError += TableFiles_DataError;
        UpdateButtons();
    }

    public event EventHandler? FilesChanged;

    public bool IsBusy => _busy;

    public async Task LoadAsync()
    {
        if (_busy) return;

        string movieLog = _settings.MovieLogPath;
        if (!File.Exists(movieLog))
        {
            Clear();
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
                return UnsortedService.Scan(sources, _catalog.Entries.Select(entry => entry.Id));
            });

            if (_catalog.Entries.Count == 0)
            {
                Clear();
                ShowStatus("The movie log has no entries.", problem: true);
            }
            else
            {
                Fill(report, sources);
            }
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

    private void BtnAddFiles_Click(object sender, EventArgs e)
    {
        if (_report is null)
        {
            ShowStatus("Set the movie log and folders in Settings first.", problem: true);
            return;
        }

        using var dialog = new OpenFileDialog
        {
            Title = "Add files",
            Multiselect = true,
            Filter = "Posters, quotes, playlists|" +
                     string.Join(';', _sources.Values.Select(source => "*" + source.Naming.Extension)) +
                     "|All files|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        int rejected = 0;
        foreach (var path in dialog.FileNames)
        {
            if (!TryAddExternal(path))
                rejected++;
        }

        UpdatePreview();
        UpdateStatus(rejected > 0 ? $"Not added: {rejected}" : null);
        UpdateButtons();
    }

    private async void BtnApply_Click(object sender, EventArgs e)
    {
        tableFiles.EndEdit();
        var assignments = Assignments();
        if (assignments.Count == 0)
        {
            ShowStatus("Nothing selected.");
            return;
        }

        UnsortedOutcome? outcome = null;
        SetBusy(true, "Renaming…");
        try
        {
            outcome = await Task.Run(() => UnsortedService.Apply(assignments));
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

        _external.RemoveAll(file => outcome.Done.Any(done => done.FullPath == file.FullPath));
        FilesChanged?.Invoke(this, EventArgs.Empty);
        ShowOutcome(outcome);
        await LoadAsync();
    }

    private void TableFiles_CurrentCellDirtyStateChanged(object sender, EventArgs e)
    {
        if (tableFiles.IsCurrentCellDirty)
            tableFiles.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void TableFiles_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (_filling || e.ColumnIndex != columnId.Index) return;

        UpdatePreview();
        UpdateStatus();
        UpdateButtons();
    }

    private void TableFiles_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (e.Control is not ComboBox combo) return;

        combo.DropDownStyle = ComboBoxStyle.DropDown;
        combo.AutoCompleteSource = AutoCompleteSource.ListItems;
        combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
    }

    private void TableFiles_DataError(object? sender, DataGridViewDataErrorEventArgs e) =>
        e.ThrowException = false;

    private void Clear()
    {
        tableFiles.Rows.Clear();
        _report = null;
        _sources = [];
        _duplicates = 0;
        UpdateButtons();
    }

    private void Fill(UnsortedReport report, List<CollectionSource> sources)
    {
        _report = report;
        _sources = sources.ToDictionary(source => source.Name);

        _filling = true;
        try
        {
            tableFiles.Rows.Clear();
            foreach (var file in report.Files)
                AddRow(file);

            _external.RemoveAll(file => !File.Exists(file.FullPath) || !report.AvailableIds.ContainsKey(file.Collection));
            foreach (var file in _external)
                AddRow(file);
        }
        finally
        {
            _filling = false;
        }

        tableFiles.ClearSelection();
        tableFiles.CurrentCell = null;
        UpdatePreview();
        UpdateStatus();
        UpdateButtons();
    }

    private void AddRow(UnsortedFile file)
    {
        var row = tableFiles.Rows[tableFiles.Rows.Add()];
        row.Tag = file;
        row.Cells[columnFile.Index].Value = file.Name;
        row.Cells[columnFile.Index].ToolTipText = file.FullPath;
        row.Cells[columnCollection.Index].Value = file.Collection;

        if (!_report!.AvailableIds.TryGetValue(file.Collection, out var ids)) return;

        var combo = (DataGridViewComboBoxCell)row.Cells[columnId.Index];
        combo.Items.AddRange([.. ids]);
        if (file.Suggested is not null && ids.Contains(file.Suggested))
            combo.Value = file.Suggested;
    }

    private bool TryAddExternal(string path)
    {
        var source = _sources.Values.FirstOrDefault(candidate =>
            path.EndsWith(candidate.Naming.Extension, StringComparison.OrdinalIgnoreCase)
            && _report!.AvailableIds.ContainsKey(candidate.Name));

        if (source is null || IsInside(source.Folder, path) || HasRow(path)) return false;

        var file = new UnsortedFile(source.Name, path, null);
        _external.Add(file);

        _filling = true;
        try
        {
            AddRow(file);
        }
        finally
        {
            _filling = false;
        }

        return true;
    }

    private static bool IsInside(string folder, string path) =>
        string.Equals(
            Path.GetDirectoryName(Path.GetFullPath(path)),
            Path.GetFullPath(folder).TrimEnd('\\', '/'),
            StringComparison.OrdinalIgnoreCase);

    private bool HasRow(string path) =>
        tableFiles.Rows.Cast<DataGridViewRow>()
            .Any(row => string.Equals(FileOf(row).FullPath, path, StringComparison.OrdinalIgnoreCase));

    private void UpdatePreview()
    {
        if (_report is null) return;

        _duplicates = 0;
        _filling = true;
        try
        {
            foreach (var group in tableFiles.Rows.Cast<DataGridViewRow>().GroupBy(row => FileOf(row).Collection))
                PreviewGroup([.. group], _sources[group.Key], _report.NextNumbers[group.Key]);
        }
        finally
        {
            _filling = false;
        }
    }

    private void PreviewGroup(List<DataGridViewRow> rows, CollectionSource source, int nextNumber)
    {
        var chosen = rows.Where(HasId).ToList();
        var duplicated = chosen.GroupBy(IdOf, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var targets = UnsortedService.Targets(
            chosen.Select(row => new UnsortedAssignment(source, FileOf(row).FullPath, IdOf(row))), nextNumber);

        foreach (var row in rows.Where(row => !HasId(row)))
            ShowPreview(row, "", "", problem: false);

        for (int i = 0; i < chosen.Count; i++)
        {
            bool duplicate = duplicated.Contains(IdOf(chosen[i]));
            if (duplicate) _duplicates++;

            string number = source.Naming.Numbered && PosterFile.TryParse(targets[i].NewName, out var poster)
                ? poster.Number.ToString()
                : "";

            ShowPreview(chosen[i], duplicate ? "Same id chosen twice" : targets[i].NewName, number, duplicate);
        }
    }

    private void ShowPreview(DataGridViewRow row, string newName, string number, bool problem)
    {
        row.Cells[columnNewName.Index].Value = newName;
        row.Cells[columnNumber.Index].Value = number;
        row.Cells[columnNewName.Index].Style.ForeColor = problem ? Color.Firebrick : Color.Empty;
    }

    private List<UnsortedAssignment> Assignments() =>
    [
        .. tableFiles.Rows.Cast<DataGridViewRow>()
            .Where(HasId)
            .Select(row => new UnsortedAssignment(_sources[FileOf(row).Collection], FileOf(row).FullPath, IdOf(row)))
    ];

    private static UnsortedFile FileOf(DataGridViewRow row) => (UnsortedFile)row.Tag!;

    private bool HasId(DataGridViewRow row) => row.Cells[columnId.Index].Value is string { Length: > 0 };

    private string IdOf(DataGridViewRow row) => (string)row.Cells[columnId.Index].Value!;

    private int ReadyCount() => tableFiles.Rows.Cast<DataGridViewRow>().Count(HasId);

    private void UpdateStatus(string? note = null)
    {
        int total = tableFiles.Rows.Count;
        var parts = new List<string>
        {
            total == 0 ? "Nothing unsorted" : $"Ready: {ReadyCount()} of {total}"
        };

        if (_duplicates > 0) parts.Add($"Same id twice: {_duplicates}");
        if (note is not null) parts.Add(note);
        if (_report is { Skipped.Count: > 0 }) parts.Add($"Skipped (see Settings): {string.Join(", ", _report.Skipped)}");

        ShowStatus(string.Join(" · ", parts), problem: _duplicates > 0 || _report is { Skipped.Count: > 0 });
    }

    private void ShowStatus(string text, bool problem = false)
    {
        fieldStatus.Text = text;
        fieldStatus.ForeColor = problem ? Color.Firebrick : SystemColors.ControlText;
    }

    private void UpdateButtons()
    {
        btnAddFiles.Enabled = !_busy && _report is not null;
        btnApply.Enabled = !_busy && _duplicates == 0 && ReadyCount() > 0;
    }

    private void SetBusy(bool busy, string? text = null)
    {
        _busy = busy;
        tableFiles.Enabled = !busy;
        UseWaitCursor = busy;
        UpdateButtons();

        if (text is not null)
            ShowStatus(text);
    }

    private static void ShowOutcome(UnsortedOutcome outcome)
    {
        string text = $"{outcome.Moved} renamed";
        if (outcome.Errors.Count > 0)
            text += Environment.NewLine + Environment.NewLine + string.Join(Environment.NewLine, outcome.Errors);

        MessageBox.Show(text, "Unsorted files", MessageBoxButtons.OK,
            outcome.Errors.Count > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
    }
}