using System.Globalization;
using MovieTools.Core;

namespace MovieTools.App;

public partial class UnsortedPage : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly List<UnsortedFile> _external = [];
    private Dictionary<string, CollectionSource> _sources = [];
    private Dictionary<string, List<string>> _available = [];
    private Dictionary<string, (string? Id, string? Number)> _remembered = [];
    private UnsortedReport? _report;
    private int _problems;
    private bool _filling;
    private bool _busy;

    public UnsortedPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
        _settings = settings;
        _catalog = catalog;
        tableFiles.DataError += TableFiles_DataError;
        tableFiles.CellValidating += TableFiles_CellValidating;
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

        _remembered = Remember();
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

        int rejected = dialog.FileNames.Count(path => !TryAddExternal(path));

        UpdatePreview();
        UpdateStatus(rejected > 0 ? $"Not added: {rejected}" : null);
        UpdateButtons();
    }

    private async void BtnApply_Click(object sender, EventArgs e)
    {
        tableFiles.EndEdit();
        var requests = Requests();
        if (requests.Count == 0)
        {
            ShowStatus("Nothing selected.");
            return;
        }

        var ids = _catalog.Entries.Select(entry => entry.Id).ToList();
        UnsortedOutcome? outcome = null;
        SetBusy(true, "Renaming…");
        try
        {
            outcome = await Task.Run(() => UnsortedService.Apply(requests, ids));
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
        if (_filling || (e.ColumnIndex != columnId.Index && e.ColumnIndex != columnNumber.Index)) return;

        UpdatePreview();
        UpdateStatus();
        UpdateButtons();
    }

    private void TableFiles_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (e.Control is ComboBox combo)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDown;
            combo.AutoCompleteSource = AutoCompleteSource.ListItems;
            combo.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        }
        else if (e.Control is TextBox box && tableFiles.CurrentCell?.ColumnIndex == columnNumber.Index)
        {
            box.MaxLength = 5;
            box.ShortcutsEnabled = false;
            box.KeyPress -= NumberEditor_KeyPress;
            box.KeyPress += NumberEditor_KeyPress;
        }
    }

    private void NumberEditor_KeyPress(object? sender, KeyPressEventArgs e) => InputGuards.DigitsOnly(e);

    private void TableFiles_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex != columnId.Index || e.RowIndex < 0) return;

        string text = Convert.ToString(e.FormattedValue)?.Trim() ?? "";
        if (text.Length == 0) return;

        var combo = (DataGridViewComboBoxCell)tableFiles.Rows[e.RowIndex].Cells[e.ColumnIndex];
        if (!combo.Items.Contains(text))
            combo.Items.Add(text);
    }

    private void TableFiles_DataError(object? sender, DataGridViewDataErrorEventArgs e) =>
        e.ThrowException = false;

    private void Clear()
    {
        tableFiles.Rows.Clear();
        _report = null;
        _sources = [];
        _available = [];
        _problems = 0;
        UpdateButtons();
    }

    private void Fill(UnsortedReport report, List<CollectionSource> sources)
    {
        _report = report;
        _sources = sources.ToDictionary(source => source.Name);
        _available = report.States.ToDictionary(pair => pair.Key, pair => pair.Value.AvailableIds);

        _filling = true;
        try
        {
            tableFiles.Rows.Clear();
            foreach (var file in report.Files)
                AddRow(file);

            _external.RemoveAll(file => !File.Exists(file.FullPath) || !report.States.ContainsKey(file.Collection));
            foreach (var file in _external)
                AddRow(file);
        }
        finally
        {
            _filling = false;
        }

        _remembered = [];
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

        FillIdCell(row, file);
        LockNumberCell(row, file);
    }

    private void FillIdCell(DataGridViewRow row, UnsortedFile file)
    {
        var items = _available.TryGetValue(file.Collection, out var available) ? [.. available] : new List<string>();
        _remembered.TryGetValue(file.FullPath, out var kept);

        string? id = kept.Id ?? file.Suggested;
        string? match = id is null
            ? null
            : items.FirstOrDefault(item => string.Equals(item, id, StringComparison.OrdinalIgnoreCase));

        if (id is not null && match is null)
        {
            items.Add(id);
            match = id;
        }

        var combo = (DataGridViewComboBoxCell)row.Cells[columnId.Index];
        combo.Items.AddRange([.. items]);
        combo.Value = match;

        if (kept.Number is not null)
            row.Cells[columnNumber.Index].Value = kept.Number;
    }

    private void LockNumberCell(DataGridViewRow row, UnsortedFile file)
    {
        var naming = _sources[file.Collection].Naming;
        if (naming.Numbered && naming.Split(file.Name) is { Prefix.Length: 0 }) return;

        var cell = row.Cells[columnNumber.Index];
        cell.ReadOnly = true;
        cell.Style.BackColor = SystemColors.Control;
    }

    private bool TryAddExternal(string path)
    {
        var source = _sources.Values.FirstOrDefault(candidate =>
            path.EndsWith(candidate.Naming.Extension, StringComparison.OrdinalIgnoreCase)
            && _report!.States.ContainsKey(candidate.Name));

        if (source is null || UnsortedService.IsInFolder(source.Folder, path) || HasRow(path)) return false;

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

    private bool HasRow(string path) =>
        tableFiles.Rows.Cast<DataGridViewRow>()
            .Any(row => string.Equals(FileOf(row).FullPath, path, StringComparison.OrdinalIgnoreCase));

    private void UpdatePreview()
    {
        if (_report is null) return;

        var rows = tableFiles.Rows.Cast<DataGridViewRow>().ToList();
        var chosen = rows.Where(HasId).ToList();
        var plan = UnsortedPlanner.Plan([.. chosen.Select(RequestOf)], _report.States);
        _problems = plan.Items.Count(item => !item.IsValid);

        _filling = true;
        try
        {
            foreach (var row in rows.Where(row => !HasId(row)))
                ShowPreview(row, "", null);

            for (int i = 0; i < chosen.Count; i++)
                ShowPreview(chosen[i], plan.Items[i].NewName, plan.Items[i].Problem);
        }
        finally
        {
            _filling = false;
        }
    }

    private void ShowPreview(DataGridViewRow row, string newName, string? problem)
    {
        var cell = row.Cells[columnNewName.Index];
        cell.Value = problem ?? newName;
        cell.Style.ForeColor = problem is null ? Color.Empty : Color.Firebrick;
        cell.ToolTipText = problem ?? "";
    }

    private Dictionary<string, (string? Id, string? Number)> Remember() =>
        tableFiles.Rows.Cast<DataGridViewRow>().ToDictionary(
            row => FileOf(row).FullPath,
            row => (Id: row.Cells[columnId.Index].Value as string,
                    Number: Convert.ToString(row.Cells[columnNumber.Index].Value) is { Length: > 0 } number ? number : null),
            StringComparer.OrdinalIgnoreCase);

    private List<UnsortedRequest> Requests() =>
        [.. tableFiles.Rows.Cast<DataGridViewRow>().Where(HasId).Select(RequestOf)];

    private UnsortedRequest RequestOf(DataGridViewRow row)
    {
        var file = FileOf(row);
        string text = Convert.ToString(row.Cells[columnNumber.Index].Value)?.Trim() ?? "";

        int? number = null;
        if (text.Length > 0)
            number = int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) ? value : 0;

        return new UnsortedRequest(_sources[file.Collection], file.FullPath, IdOf(row), number);
    }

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

        if (_problems > 0) parts.Add($"Problems: {_problems}");
        if (note is not null) parts.Add(note);

        bool skipped = _report is { Skipped.Count: > 0 };
        if (skipped) parts.Add($"Skipped (see Settings): {string.Join(", ", _report!.Skipped)}");

        ShowStatus(string.Join(" · ", parts), problem: _problems > 0 || skipped);
    }

    private void ShowStatus(string text, bool problem = false)
    {
        fieldStatus.Text = text;
        fieldStatus.ForeColor = problem ? Color.Firebrick : SystemColors.ControlText;
    }

    private void UpdateButtons()
    {
        btnAddFiles.Enabled = !_busy && _report is not null;
        btnApply.Enabled = !_busy && _problems == 0 && ReadyCount() > 0;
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