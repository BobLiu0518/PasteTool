using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Media;
using WinUIEx;

namespace PasteTool;

public partial class App : Application
{
    private WindowEx? _window;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs e)
    {
        _window = new WindowEx
        {
            SystemBackdrop = new MicaBackdrop(),
            Content = new MainPage(),

            Title = "PasteTool",
            IsShownInSwitchers = true,
            IsAlwaysOnTop = false,

            Width = 400,
            Height = 720,
            MinWidth = 400,
            MinHeight = 720,

            ExtendsContentIntoTitleBar = true
        };

        _window.SetTitleBar(null);
        _window.Activate();
    }

    void OnNavigationFailed(object sender, NavigationFailedEventArgs e)
    {
        throw new Exception("Failed to load Page " + e.SourcePageType.FullName);
    }
}
