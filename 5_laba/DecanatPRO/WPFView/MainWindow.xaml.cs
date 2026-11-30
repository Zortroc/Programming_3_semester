using System.Windows;
using ViewModel;

namespace WPFView
{
    /// <summary>
    /// Представляет главное окно приложения для работы со студентами.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Создаёт главное окно и устанавливает модель представления.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            StudentViewModel viewModel = new StudentViewModel();
            DataContext = viewModel;

            viewModel.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(StudentViewModel.ErrorMessage))
                {
                    if (!string.IsNullOrEmpty(viewModel.ErrorMessage))
                    {
                        MessageBox.Show(
                            viewModel.ErrorMessage,
                            "Ошибка",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            };
        }
    }
}
