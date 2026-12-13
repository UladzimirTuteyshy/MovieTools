using System.Media;
using MovieTools.Core;

namespace MovieTools.App;

public partial class QuotesPage : UserControl
{
    private readonly AppSettings _settings;
    private readonly MovieCatalog _catalog;
    private readonly CreationQueue _queue = new();
    private string _signature = "";
    private string? _problem;
    private int _total;
    private int _missing;
    private bool _busy;

    public QuotesPage(AppSettings settings, MovieCatalog catalog)
    {
        InitializeComponent();
        _settings = settings;
        _catalog = catalog;
        ShowState();
    }

    public bool IsBusy => _busy;

    public async Task RefreshIfChangedAsync()
    {
        if (!Visible || _busy || Signature() == _signature) return;

        await LoadAsync();
    }

    private void ComboQuotesIds_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;

        e.Handled = e.SuppressKeyPress = true;
        AddTyped();
    }

    private void BtnQuotesAdd_Click(object sender, EventArgs e) => AddTyped();

    private void BtnQuotesAddMissing_Click(object sender, EventArgs e)
    {
        _queue.AddAll();
        comboQuotesIds.Text = "";
        ShowState();
    }

    private void BtnQuotesClear_Click(object sender, EventArgs e)
    {
        _queue.Clear();
        ShowState();
    }

    private void ListQuotesQueue_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Delete) return;

        _queue.Remove(listQuotesQueue.SelectedItems.Cast<string>());
        ShowState();
    }

    private async void BtnQuotesCreate_Click(object sender, EventArgs e)
    {
        List<string> ids = [.. _queue.Queued];
        string folder = _settings.QuotesFolder;
        int created = 0;
        Exception? error = null;

        SetBusy(true);
        try
        {
            var files = new CollectionFolder(folder, CollectionNaming.Quotes.Extension);
            created = await Task.Run(() => files.Create(ids, FileTemplates.Quote).Count);
        }
        catch (Exception ex)
        {
            error = ex;
        }
        finally
        {
            SetBusy(false);
        }

        if (IsDisposed) return;

        if (error is null)
            _queue.Clear();

        await LoadAsync();

        if (error is null)
            MessageBox.Show($"{created} created", "Quotes", MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    private void AddTyped()
    {
        string id = comboQuotesIds.Text.Trim();
        if (id.Length == 0) return;

        if (_queue.Add(id))
        {
            comboQuotesIds.Text = "";
            ShowState();
            return;
        }

        SystemSounds.Beep.Play();
        comboQuotesIds.SelectAll();
    }

    private async Task LoadAsync()
    {
        if (_busy) return;

        string signature = Signature();
        string movieLog = _settings.MovieLogPath;
        string folder = _settings.QuotesFolder;

        var problems = new List<string>();
        if (!File.Exists(movieLog)) problems.Add("No movie log");
        if (!Directory.Exists(folder)) problems.Add("No folder: Quotes");

        ScanResult? scan = null;
        int total = 0;
        string? failure = null;

        SetBusy(true);
        try
        {
            if (problems.Count == 0)
                (total, scan) = await Task.Run(() => Scan(movieLog, folder));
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

    private (int Total, ScanResult Scan) Scan(string movieLog, string folder)
    {
        _catalog.Refresh(movieLog);

        var ids = _catalog.Entries
            .Select(entry => entry.Id)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var files = new CollectionFolder(folder, CollectionNaming.Quotes.Extension);
        return (ids.Count, files.Scan(ids));
    }

    private void ShowState()
    {
        bool ready = _problem is null;
        List<string> available = ready ? _queue.Available : [];
        bool queued = _queue.Queued.Count > 0;

        Fill(comboQuotesIds.Items, available);
        Fill(listQuotesQueue.Items, _queue.Queued);

        comboQuotesIds.Enabled = ready;
        btnQuotesAdd.Enabled = ready && available.Count > 0;
        btnQuotesAddMissing.Enabled = ready && available.Count > 0;
        btnQuotesClear.Enabled = queued;
        btnQuotesCreate.Enabled = ready && queued;

        fieldQuotesFiles.Text = _problem ?? $"Files: {_total - _missing} of {_total}";
        fieldQuotesFiles.ForeColor = _problem is null ? SystemColors.ControlText : Color.Firebrick;
        fieldQuotesToCreate.Text = ready ? $"To create: {_queue.Queued.Count}" : "";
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

    private string Signature() => $"{Stamp(_settings.MovieLogPath)}|{Stamp(_settings.QuotesFolder)}";

    private static string Stamp(string path) => $"{path}:{LastWrite(path).Ticks}";

    private static DateTime LastWrite(string path) =>
        File.Exists(path) ? File.GetLastWriteTimeUtc(path)
        : Directory.Exists(path) ? Directory.GetLastWriteTimeUtc(path)
        : DateTime.MinValue;
}