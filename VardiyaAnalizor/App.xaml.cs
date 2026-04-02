using System.Globalization;
using System.Windows;
using VardiyaAnalizor.Helpers;

namespace VardiyaAnalizor;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        var tr = TrCulture.Culture;
        CultureInfo.DefaultThreadCurrentCulture = tr;
        CultureInfo.DefaultThreadCurrentUICulture = tr;
        base.OnStartup(e);
    }
}

