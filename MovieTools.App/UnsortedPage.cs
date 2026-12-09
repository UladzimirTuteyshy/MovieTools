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
    private string _signature = "";
    private string? _firstProblem;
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
        tableFiles.CellFormatting += TableFiles_CellFormatting;
        tableFiles.CellClick += TableFiles_CellClick;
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

        string signature = Signature();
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
                _signature = signature;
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

    public async Task RefreshIfChangedAsync()
    {
        if (!Visible || _busy || Signature() == _signature) return;

        await LoadAsync();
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

    private void TableFiles_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != columnId.Index) return;

        tableFiles.CurrentCell = tableFiles.Rows[e.RowIndex].Cells[e.ColumnIndex];
        tableFiles.BeginEdit(true);
        if (tableFiles.EditingControl is ComboBox combo)
            combo.DroppedDown = true;
    }

    private void TableFiles_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
    {
        if (e.ColumnIndex != columnId.Index || e.RowIndex < 0) return;

        string text = Convert.ToString(e.FormattedValue)?.Trim() ?? "";
        if (text.Length == 0) return;

        var combo = (DataGridViewComboBoxCell)tableFiles.Rows[e.RowIndex].Cells[e.ColumnIndex];
        if (!combo.Items.Contains(text))
            combo.Items.Add(text);
    }

    private void TableFiles_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex != columnNumber.Index || e.RowIndex < 0) return;

        var cell = tableFiles.Rows[e.RowIndex].Cells[e.ColumnIndex];
        if (cell.Tag is not int number || cell.ReadOnly || Convert.ToString(e.Value)?.Length > 0) return;

        e.Value = number.ToString();
        e.CellStyle!.ForeColor = SystemColors.GrayText;
        e.FormattingApplied = true;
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
        _firstProblem = null;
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
        Rows().Any(row => string.Equals(FileOf(row).FullPath, path, StringComparison.OrdinalIgnoreCase));

    private void UpdatePreview()
    {
        if (_report is null) return;

        var rows = Rows();
        var chosen = rows.Where(HasId).ToList();
        var plan = UnsortedPlanner.Plan([.. chosen.Select(RequestOf)], _report.States);

        _problems = plan.Items.Count(item => !item.IsValid);
        _firstProblem = plan.Items.Select(item => item.Problem).FirstOrDefault(problem => problem is not null);

        foreach (var row in rows.Where(row => !HasId(row)))
            ShowPreview(row, null, null);

        for (int i = 0; i < chosen.Count; i++)
            ShowPreview(chosen[i], plan.Items[i].Problem, plan.Items[i].PosterNumber);

        RefreshChoices(rows);
    }

    private void ShowPreview(DataGridViewRow row, string? problem, int? autoNumber)
    {
        var idCell = row.Cells[columnId.Index];
        idCell.Style.ForeColor = problem is null ? Color.Empty : Color.Firebrick;
        idCell.ToolTipText = problem ?? "";

        row.Cells[columnNumber.Index].Tag = autoNumber;
        tableFiles.InvalidateCell(columnNumber.Index, row.Index);
    }

    private void RefreshChoices(List<DataGridViewRow> rows)
    {
        foreach (var group in rows.GroupBy(row => FileOf(row).Collection))
        {
            if (!_available.TryGetValue(group.Key, out var available)) continue;

            var members = group.ToList();
            foreach (var row in members)
            {
                var combo = (DataGridViewComboBoxCell)row.Cells[columnId.Index];
                if (ReferenceEquals(tableFiles.CurrentCell, combo) && tableFiles.IsCurrentCellInEditMode) continue;

                var takenByOthers = members.Where(other => other != row && HasId(other))
                    .Select(IdOf)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var allowed = available.Where(id => !takenByOthers.Contains(id)).ToList();
                if (combo.Value is string own && own.Length > 0 && !allowed.Contains(own, StringComparer.OrdinalIgnoreCase))
                    allowed.Add(own);

                SetItems(combo, allowed);
            }
        }
    }

    private static void SetItems(DataGridViewComboBoxCell combo, List<string> items)
    {
        if (combo.Items.Cast<object>().Select(item => item.ToString()).SequenceEqual(items)) return;

        combo.Items.Clear();
        combo.Items.AddRange([.. items]);
    }

    private Dictionary<string, (string? Id, string? Number)> Remember() =>
        Rows().ToDictionary(
            row => FileOf(row).FullPath,
            row => (Id: row.Cells[columnId.Index].Value as string,
                    Number: Convert.ToString(row.Cells[columnNumber.Index].Value) is { Length: > 0 } number ? number : null),
            StringComparer.OrdinalIgnoreCase);

    private List<UnsortedRequest> Requests() => [.. Rows().Where(HasId).Select(RequestOf)];

    private UnsortedRequest RequestOf(DataGridViewRow row)
    {
        var file = FileOf(row);
        string text = Convert.ToString(row.Cells[columnNumber.Index].Value)?.Trim() ?? "";

        int? number = null;
        if (text.Length > 0)
            number = int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out int value) ? value : 0;

        return new UnsortedRequest(_sources[file.Collection], file.FullPath, IdOf(row), number);
    }

    private List<DataGridViewRow> Rows() => [.. tableFiles.Rows.Cast<DataGridViewRow>()];

    private static UnsortedFile FileOf(DataGridViewRow row) => (UnsortedFile)row.Tag!;

    private bool HasId(DataGridViewRow row) => row.Cells[columnId.Index].Value is string { Length: > 0 };

    private string IdOf(DataGridViewRow row) => (string)row.Cells[columnId.Index].Value!;

    private int ReadyCount() => Rows().Count(HasId);

    private string Signature() =>
        string.Join('|', new[]
        {
            _settings.MovieLogPath, _settings.PostersFolder, _settings.QuotesFolder, _settings.SoundtracksFolder
        }.Select(path => $"{path}:{LastWrite(path).Ticks}"));

    private static DateTime LastWrite(string path) =>
        File.Exists(path) ? File.GetLastWriteTimeUtc(path)
        : Directory.Exists(path) ? Directory.GetLastWriteTimeUtc(path)
        : DateTime.MinValue;

    private void UpdateStatus(string? note = null)
    {
        var rows = Rows();
        var parts = new List<string>
        {
            rows.Count == 0 ? "Nothing unsorted" : $"Ready: {ReadyCount()} of {rows.Count}"
        };

        if (_problems > 0)
        {
            parts.Add($"Problems: {_problems}");
            parts.Add(_firstProblem!);
        }

        if (note is not null) parts.Add(note);

        if (_report is not null && _report.States.TryGetValue("Posters", out var posters)
            && posters.HasGaps && rows.Any(row => FileOf(row).Collection == "Posters"))
            parts.Add("Poster numbers have gaps");

        bool noFolder = _report is { Skipped.Count: > 0 };
        if (noFolder) parts.Add($"No folder: {string.Join(", ", _report!.Skipped)}");

        ShowStatus(string.Join(" · ", parts), problem: _problems > 0 || noFolder);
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