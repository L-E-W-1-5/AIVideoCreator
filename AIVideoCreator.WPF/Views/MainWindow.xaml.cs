using System.Windows;
using AIVideoCreator.WPF.ViewModels;



namespace AIVideoCreator.WPF.Views
{

    public partial class MainWindow : Window
    {


        public MainWindow(MainViewModel mainViewModel)
        {
            InitializeComponent();

            DataContext = mainViewModel;
        }

    }
}