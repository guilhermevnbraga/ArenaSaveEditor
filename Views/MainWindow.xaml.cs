using System.Windows;
using ArenaSaveEditor.ViewModels;

namespace ArenaSaveEditor.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
