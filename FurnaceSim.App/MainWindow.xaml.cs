using System.Windows;
using FurnaceSim.App.ViewModels;

namespace FurnaceSim.App
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
