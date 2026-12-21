using MovieTools.App.Helpers;
using MovieTools.Core.Collections;
using MovieTools.Core.Files;
using MovieTools.Core.Movies;
using MovieTools.Core.Settings;
using System.ComponentModel;

namespace MovieTools.App;

public partial class FileListPanel : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly string _collection;
    private readonly FileInventory _inventory;
    private List<FileEntry> _all = [];
    private List<FileEntry> _view = [];
    private string _signature = "";
    private string? _problem;
    private bool _sortByCount;
    private bool _descending;
    private bool _filling;
    private bool _busy;
    private readonly bool _countUnique;

    public FileListPanel(AppSettings settings, MovieCatalog catalog, string collection,
        Func<string, IReadOnlyList<string>> read, string countHeader, bool countUnique = false)
    {
        InitializeComponent();
        columnCount.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        _settings = settings;
        _catalog = catalog;
        _collection = collection;
        _inventory = new FileInventory(read);
        _countUnique = countUnique;
        _ = SourceOf();

        columnCount.HeaderText = countHeader;
        columnId.HeaderCell.SortGlyphDirection = SortOrder.Ascending;
        ShowView();
    }

    public event EventHandler? SelectedIdChanged;

    public event EventHandler<string>? FileDeleted;

    public string? SelectedId => SelectedIndex >= 0 ? _view[SelectedIndex].Id : null;

    private int SelectedIndex
    {
        get
        {
            if (tableFiles.SelectedRows.Count == 0) return -1;

            int index = tableFiles.SelectedRows[0].Index;
            return index < _view.Count ? index : -1;
        }
    }

    public async Task RefreshIfChangedAsync()
    {
        if (!Visible || _busy || Signature() == _signature) return;

        await LoadAsync();
    }

    public void SelectId(string? id)
    {
        _filling = true;
        try
        {
            SelectRow(id is null ? -1 : IndexOf(id));
        }
        finally
        {
            _filling = false;
        }

        UpdateButtons();
    }

    public void SetItems(string id, IReadOnlyList<string> items)
    {
        int index = _all.FindIndex(entry => string.Equals(entry.Id, id, StringComparison.OrdinalIgnoreCase));
        if (index < 0) return;

        _all[index] = _all[index] with { Count = items.Count, Items = items };
        ShowView();
    }

    private void FieldFilter_TextChanged(object sender, EventArgs e) => ShowView();

    private void FieldFilter_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = e.SuppressKeyPress = true;
        if (_view.Count == 1)
        {
            SelectRow(0);
            OpenSelected();
        }
        else if (_view.Count > 1)
        {
            tableFiles.Focus();
        }
    }

    private void TableFiles_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
    {
        if ((uint)e.RowIndex >= (uint)_view.Count) return;

        var entry = _view[e.RowIndex];
        if (e.ColumnIndex == columnId.Index)
            e.Value = entry.Id;
        else
            e.Value = entry.Count < 0 ? "?" : entry.Count.ToString();
    }

    private void TableFiles_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        bool byCount = e.ColumnIndex == columnCount.Index;
        _descending = byCount == _sortByCount && !_descending;
        _sortByCount = byCount;

        var direction = _descending ? SortOrder.Descending : SortOrder.Ascending;
        columnId.HeaderCell.SortGlyphDirection = byCount ? SortOrder.None : direction;
        columnCount.HeaderCell.SortGlyphDirection = byCount ? direction : SortOrder.None;

        ShowView();
    }

    private void TableFiles_SelectionChanged(object sender, EventArgs e)
    {
        if (_filling) return;

        UpdateButtons();
        SelectedIdChanged?.Invoke(this, EventArgs.Empty);
    }

    private void TableFiles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
            OpenSelected();
    }

    private void TableFiles_KeyDown(object sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Enter:
                e.Handled = true;
                OpenSelected();
                break;
            case Keys.Delete:
                e.Handled = true;
                _ = DeleteSelectedAsync();
                break;
        }
    }

    private async void BtnDelete_Click(object sender, EventArgs e) => await DeleteSelectedAsync();

    private async Task LoadAsync()
    {
        if (_busy) return;

        string signature = Signature();
        string movieLog = _settings.MovieLogPath;
        var source = SourceOf();

        var problems = new List<string>();
        if (!File.Exists(movieLog)) problems.Add("No movie log");
        if (!Directory.Exists(source.Folder)) problems.Add($"No folder: {_collection}");

        List<FileEntry> entries = [];
        string? failure = null;

        SetBusy(true);
        try
        {
            if (problems.Count == 0)
                entries = await Task.Run(() => ReadEntries(movieLog, source));
        }
        catch (Exception ex)
        {
            failure = ex.Message;
        }
        finally
        {
            SetBusy(false);
        }

        if (IsDisposed) return;

        if (failure is null)
            _signature = signature;

        _all = entries;
        _problem = failure ?? (problems.Count > 0 ? string.Join(" · ", problems) : null);
        ShowView();
    }

    private List<FileEntry> ReadEntries(string movieLog, CollectionSource source)
    {
        _catalog.Refresh(movieLog);
        return _inventory.Read(source, _catalog.Entries.Select(entry => entry.Id));
    }

    private void OpenSelected()
    {
        if (SelectedId is not { } id) return;

        try
        {
            FileShell.Open(SourceOf().PathOf(id));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task DeleteSelectedAsync()
    {
        if (SelectedId is not { } id) return;

        string path = SourceOf().PathOf(id);
        string name = Path.GetFileName(path);
        if (!File.Exists(path))
        {
            await LoadAsync();
            return;
        }

        var answer = MessageBox.Show($"Move {name} to the Recycle Bin?", _collection,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes) return;

        try
        {
            FileShell.Recycle(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or OperationCanceledException)
        {
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (File.Exists(path))
        {
            MessageBox.Show($"{name} was not removed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        FileDeleted?.Invoke(this, id);
        await LoadAsync();
    }

    private void ShowView()
    {
        string? kept = SelectedId;

        string filter = fieldSearch.Text.Trim().Replace(' ', '_');
        IEnumerable<FileEntry> matching = filter.Length == 0
            ? _all
            : _all.Where(entry => entry.Id.Contains(filter, StringComparison.OrdinalIgnoreCase));

        _view = [.. Sorted(matching)];

        _filling = true;
        try
        {
            tableFiles.RowCount = _view.Count;
            tableFiles.Invalidate();
            SelectRow(kept is null ? -1 : IndexOf(kept));
        }
        finally
        {
            _filling = false;
        }

        ShowStatus();
        UpdateButtons();

        if (!string.Equals(kept, SelectedId, StringComparison.OrdinalIgnoreCase))
            SelectedIdChanged?.Invoke(this, EventArgs.Empty);
    }

    private IEnumerable<FileEntry> Sorted(IEnumerable<FileEntry> entries) =>
        (_sortByCount, _descending) switch
        {
            (false, false) => entries.OrderBy(entry => entry.Id, StringComparer.OrdinalIgnoreCase),
            (false, true) => entries.OrderByDescending(entry => entry.Id, StringComparer.OrdinalIgnoreCase),
            (true, false) => entries.OrderBy(entry => entry.Count)
                .ThenBy(entry => entry.Id, StringComparer.OrdinalIgnoreCase),
            (true, true) => entries.OrderByDescending(entry => entry.Count)
                .ThenBy(entry => entry.Id, StringComparer.OrdinalIgnoreCase)
        };

    private void SelectRow(int index)
    {
        tableFiles.ClearSelection();
        if (index < 0)
        {
            tableFiles.CurrentCell = null;
            return;
        }

        tableFiles.CurrentCell = tableFiles.Rows[index].Cells[columnId.Index];
        tableFiles.Rows[index].Selected = true;
    }

    private int IndexOf(string id) =>
        _view.FindIndex(entry => string.Equals(entry.Id, id, StringComparison.OrdinalIgnoreCase));

    private void ShowStatus()
    {
        int empty = _view.Count(entry => entry.Count == 0);
        int total = _view.Sum(entry => Math.Max(entry.Count, 0));
        int shown = _countUnique
            ? _view.SelectMany(entry => entry.Items).Distinct(StringComparer.OrdinalIgnoreCase).Count()
            : total;

        string files = _view.Count == _all.Count ? $"{_view.Count} files" : $"{_view.Count} of {_all.Count} files";
        string noun = columnCount.HeaderText.ToLowerInvariant();

        fieldCount.Text = _problem ?? $"{files} · {empty} empty · {shown} {noun}";
        fieldCount.ForeColor = _problem is null ? SystemColors.ControlText : Color.Firebrick;
        toolTipHints.SetToolTip(fieldCount, _countUnique && _problem is null
            ? $"{shown} different {noun}; {total} entries in all shown playlists (a track used twice counts twice)."
            : fieldCount.Text);
    }

    private void UpdateButtons() => btnDelete.Enabled = _problem is null && SelectedId is not null;

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Enabled = !busy;
        UseWaitCursor = busy;
    }

    private CollectionSource SourceOf() => CollectionSources.Find(_settings, _collection);

    private string Signature() => $"{PathStamp.Of(_settings.MovieLogPath)}|{FolderStamp.Of(SourceOf().Folder)}";
}