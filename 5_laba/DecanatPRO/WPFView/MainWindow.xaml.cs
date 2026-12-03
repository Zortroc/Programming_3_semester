using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ViewModel;

namespace WPFView
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        ///  Создаёт главное окно и устанавливает модель представления.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();

            StudentViewModel viewModel = new StudentViewModel();
            DataContext = viewModel;

            viewModel.PropertyChanged += ShowError;

        }

        private void ShowError(object sender, PropertyChangedEventArgs e) 
        {
            if (e.PropertyName == nameof(StudentViewModel.ErrorMessage))
            {
                StudentViewModel viewModel = (StudentViewModel)sender;

                if (!string.IsNullOrEmpty(viewModel.ErrorMessage))
                {
                    MessageBox.Show(viewModel.ErrorMessage, "Ой-ой!", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
