using System.Windows;
using ArenaSaveEditor.ViewModels;

namespace ArenaSaveEditor.Views;

/// <summary>
/// Code-behind reduced to the minimum required by WPF (InitializeComponent).
/// All presentation logic lives in <see cref="MainViewModel"/>.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
