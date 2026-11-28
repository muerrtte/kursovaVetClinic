using System.ComponentModel;
using System.Windows;
using VetClinic.Services;
using VetClinic.ViewModels;

namespace VetClinic
{
    /// <summary>
    /// Головне вікно. Уся логіка знаходиться у MainViewModel,
    /// тут лише створюється ViewModel і задається DataContext.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel(new DialogService(this));
            DataContext = _viewModel;
        }

        private void Window_Closing(object sender, CancelEventArgs e) => _viewModel.SaveAll();
    }
}
