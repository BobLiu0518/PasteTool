using System.Collections.ObjectModel;
using Windows.ApplicationModel.DataTransfer;

namespace PasteTool.Views;

public sealed partial class MainPage : Page
{
    private PatternGenerator? _generator;
    private readonly KeyboardHook _hook = new();
    private readonly ObservableCollection<string> _history = [];
    private readonly DispatcherQueue _dispatcherQueue;
    private bool _isEnabled = false;

    public MainPage()
    {
        InitializeComponent();
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
        ListHistory.ItemsSource = _history;
        _hook.OnCtrlV += OnCtrlVPressed;

        UpdateButtonStates();
    }

    private void OnPatternChanged(object sender, TextChangedEventArgs e)
    {
        UpdateGenerator();
    }

    private void OnStartValueChanged(object sender, TextChangedEventArgs e)
    {
        UpdateGenerator();
    }

    private void UpdateGenerator()
    {
        string pattern = TxtPattern.Text.Trim();
        string startValue = TxtStartValue.Text.Trim();

        if (!PatternGenerator.ValidatePattern(pattern))
        {
            TxtCurrentValue.Text = "--";
            _generator = null;
            UpdateButtonStates();
            return;
        }

        try
        {
            if (!string.IsNullOrEmpty(startValue))
            {
                if (!PatternGenerator.ValidateStartValue(pattern, startValue))
                {
                    TxtCurrentValue.Text = "起始值无效";
                    _generator = null;
                    UpdateButtonStates();
                    return;
                }
                _generator = new PatternGenerator(pattern, startValue);
            }
            else
            {
                _generator = new PatternGenerator(pattern);
            }

            _generator.IncrementEvery = (int)NumIncrement.Value;
            TxtCurrentValue.Text = _generator.GetCurrentValue();

            if (_isEnabled && _generator != null)
            {
                CopyToClipboard(_generator.GetCurrentValue());
            }

            UpdateButtonStates();
        }
        catch
        {
            TxtCurrentValue.Text = "配置无效";
            _generator = null;
            UpdateButtonStates();
        }
    }

    private void OnToggleClicked(object sender, RoutedEventArgs e)
    {
        if (_generator == null)
        {
            BtnToggle.IsChecked = false;
            return;
        }

        _isEnabled = BtnToggle.IsChecked ?? false;

        try
        {
            if (_isEnabled)
            {
                _hook.Start();
                TxtStatus.Text = "监听中 - 按 Ctrl+V 粘贴并递增";
                CopyToClipboard(_generator.GetCurrentValue());
            }
            else
            {
                _hook.Stop();
                TxtStatus.Text = "未启用";
            }
        }
        catch (Exception ex)
        {
            BtnToggle.IsChecked = false;
            _isEnabled = false;
            _hook.Stop();
            TxtStatus.Text = $"监听出错: {ex.Message}";
        }
    }

    private void UpdateButtonStates()
    {
        bool hasGenerator = _generator != null;

        BtnToggle.IsEnabled = hasGenerator;
        if (!hasGenerator)
        {
            BtnToggle.IsChecked = false;
        }

        BtnReset.IsEnabled = hasGenerator;
        BtnCopy.IsEnabled = hasGenerator;
    }

    private void CopyToClipboard(string text)
    {
        try
        {
            var dataPackage = new DataPackage();
            dataPackage.SetText(text);
            Clipboard.SetContent(dataPackage);
        }
        catch
        {
        }
    }

    private void OnCtrlVPressed()
    {
        _dispatcherQueue.TryEnqueue(() =>
        {
            if (_generator == null || !_isEnabled) return;

            try
            {
                _generator.IncrementEvery = (int)NumIncrement.Value;
                string value = _generator.GetNextValue();

                CopyToClipboard(value);

                TxtCurrentValue.Text = _generator.GetCurrentValue();
                _history.Insert(0, $"{DateTime.Now:HH:mm:ss.fff} - {value}");
                if (_history.Count > 50) _history.RemoveAt(_history.Count - 1);
            }
            catch
            {
            }
        });
    }

    private void OnResetClicked(object sender, RoutedEventArgs e)
    {
        if (_generator == null) return;

        string startValue = TxtStartValue.Text.Trim();

        if (!string.IsNullOrEmpty(startValue) &&
            PatternGenerator.ValidateStartValue(TxtPattern.Text.Trim(), startValue))
        {
            _generator.SetStartValue(startValue);
        }
        else
        {
            _generator.Reset();
        }

        TxtCurrentValue.Text = _generator.GetCurrentValue();
        if (_isEnabled)
        {
            CopyToClipboard(_generator.GetCurrentValue());
        }
        _history.Clear();
    }

    private void OnCopyClicked(object sender, RoutedEventArgs e)
    {
        if (_generator == null) return;

        string currentValue = _generator.GetCurrentValue();
        CopyToClipboard(currentValue);

        _history.Insert(0, $"{DateTime.Now:HH:mm:ss.fff} - {currentValue} (手动)");
        if (_history.Count > 50) _history.RemoveAt(_history.Count - 1);
    }
}
