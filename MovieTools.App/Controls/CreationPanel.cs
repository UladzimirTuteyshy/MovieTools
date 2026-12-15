using System.Media;
using MovieTools.App.Helpers;
using MovieTools.Core.Collections;
using MovieTools.Core.Movies;
using MovieTools.Core.Settings;

namespace MovieTools.App;

public partial class CreationPanel : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly string _collection;
    private readonly string _template;
    private readonly CreationQueue _queue = new();
    private string _signature = "";
    private string? _problem;
    private int _total;
    private int _missing;
    private bool _busy;
    private bool _creating;

    public CreationPanel(AppSettings settings, MovieCatalog catalog, string collection, string template)
    {
        InitializeComponent();
        _settings = settings;
        _catalog = catalog;
        _collection = collection;
        _template = template;
        ShowState();
    }

    public bool IsBusy => _creating;

    public async Task RefreshIfChangedAsync()
    {
        if (!Visible || _busy || Signature() == _signature) return;

        await LoadAsync();
    }

    private void ComboCreateIds_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = e.SuppressKeyPress = true;
        AddTyped();
    }

    private void BtnCreateAdd_Click(object sender, EventArgs e) => AddTyped();

    private void BtnCreateAddMissing_Click(object sender, EventArgs e)
    {
        _queue.AddAll();
        comboCreateIds.Text = "";
        ShowState();
    }

    private void BtnCreateClear_Click(object sender, EventArgs e)
    {
        _queue.Clear();
        ShowState();
    }

    private void ListCreateQueue_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Delete) return;

        _queue.Remove(listCreateQueue.SelectedItems.Cast<string>());
        ShowState();
    }

    private async void BtnCreateRun_Click(object sender, EventArgs e)
    {
        List<string> ids = [.. _queue.Queued];
        var source = SourceOf();
        int created = 0;
        Exception? error = null;

        _creating = true;
        SetBusy(true);
        try
        {
            var files = new CollectionFolder(source.Folder, source.Naming.Extension);
            created = await Task.Run(() => files.Create(ids, _template).Count);
        }
        catch (Exception ex)
        {
            error = ex;
        }
        finally
        {
            SetBusy(false);
            _creating = false;
        }

        if (IsDisposed) return;

        if (error is null)
            _queue.Clear();

        await LoadAsync();

        if (error is null)
            MessageBox.Show($"{created} created", _collection, MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void AddTyped()
    {
        string id = comboCreateIds.Text.Trim();
        if (id.Length == 0) return;

        if (_queue.Add(id))
        {
            comboCreateIds.Text = "";
            ShowState();
            return;
        }

        SystemSounds.Beep.Play();
        comboCreateIds.SelectAll();
    }

    private async Task LoadAsync()
    {
        if (_busy) return;

        string signature = Signature();
        string movieLog = _settings.MovieLogPath;
        var source = SourceOf();

        var problems = new List<string>();
        if (!File.Exists(movieLog)) problems.Add("No movie log");
        if (!Directory.Exists(source.Folder)) problems.Add($"No folder: {_collection}");

        ScanResult? scan = null;
        int total = 0;
        string? failure = null;

        SetBusy(true);
        try
        {
            if (problems.Count == 0)
                (total, scan) = await Task.Run(() => Scan(movieLog, source));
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
        {
            _signature = signature;
            _queue.Update(scan?.Missing ?? []);
        }

        _total = total;
        _missing = scan?.Missing.Count ?? 0;
        _problem = failure ?? (problems.Count > 0 ? string.Join(" · ", problems) : null);
        ShowState();
    }

    private (int Total, ScanResult Scan) Scan(string movieLog, CollectionSource source)
    {
        _catalog.Refresh(movieLog);

        var ids = _catalog.Entries
            .Select(entry => entry.Id)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var files = new CollectionFolder(source.Folder, source.Naming.Extension);
        return (ids.Count, files.Scan(ids));
    }

    private void ShowState()
    {
        bool ready = _problem is null;
        List<string> available = ready ? _queue.Available : [];
        bool queued = _queue.Queued.Count > 0;

        Fill(comboCreateIds.Items, available);
        Fill(listCreateQueue.Items, _queue.Queued);

        comboCreateIds.Enabled = ready;
        btnCreateAdd.Enabled = ready && available.Count > 0;
        btnCreateAddMissing.Enabled = ready && available.Count > 0;
        btnCreateClear.Enabled = queued;
        btnCreateRun.Enabled = ready && queued;

        fieldCreateFiles.Text = _problem ?? $"Files: {_total - _missing} of {_total}";
        fieldCreateFiles.ForeColor = _problem is null ? SystemColors.ControlText : Color.Firebrick;
        fieldCreateCount.Text = ready ? $"To create: {_queue.Queued.Count}" : "";
    }

    private static void Fill(ListBox.ObjectCollection items, IEnumerable<string> values)
    {
        items.Clear();
        items.AddRange([.. values]);
    }

    private static void Fill(ComboBox.ObjectCollection items, IEnumerable<string> values)
    {
        items.Clear();
        items.AddRange([.. values]);
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Enabled = !busy;
        UseWaitCursor = busy;
    }

    private CollectionSource SourceOf() =>
        CollectionSources.From(_settings).First(source => source.Name == _collection);

    private string Signature() => PathStamp.Of(_settings.MovieLogPath, SourceOf().Folder);
}