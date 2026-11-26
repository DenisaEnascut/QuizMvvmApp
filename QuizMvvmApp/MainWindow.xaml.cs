using System.Windows;
using QuizMvvmApp.ViewModels;

namespace QuizMvvmApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}