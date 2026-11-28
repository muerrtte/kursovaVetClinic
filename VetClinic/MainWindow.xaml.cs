using System.ComponentModel;
using System.Windows;
using VetClinic.Services;
using VetClinic.ViewModels;

namespace VetClinic
{
    /// <summary>
    /// Main window. All the logic is in <see cref="MainViewModel"/>;
    /// here the ViewModel is only created and set as the DataContext.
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

        private void MainWindow_Closing(object sender, CancelEventArgs e) => _viewModel.SaveAll();
    }
}
