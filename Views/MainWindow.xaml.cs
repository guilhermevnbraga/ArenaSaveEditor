using System.Windows;
using ArenaSaveEditor.ViewModels;

namespace ArenaSaveEditor.Views;

/// <summary>
/// Code-behind reduzido ao mínimo exigido pelo WPF (InitializeComponent).
/// Toda lógica de apresentação vive em <see cref="MainViewModel"/>.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
