using System.Windows;
using System.Windows.Controls;
using VardiyaAnalizor.Models;
using VardiyaAnalizor.ViewModels;
using VardiyaAnalizor.Views;

namespace VardiyaAnalizor;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void DataGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is not DataGrid dg)
            return;

        if (dg.SelectedItem is not ClassifiedRecord record)
            return;

        var vm = new DetailViewModel(record);
        var w = new DetailWindow(vm)
        {
            Owner = this
        };
        w.ShowDialog();
    }
}