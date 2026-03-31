using System.Windows;
using VardiyaAnalizor.ViewModels;

namespace VardiyaAnalizor.Views;

public partial class DetailWindow : Window
{
    public DetailWindow(DetailViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}

