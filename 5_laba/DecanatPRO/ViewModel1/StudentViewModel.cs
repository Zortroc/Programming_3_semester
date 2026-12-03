using System;
using BusinessLogic;
using Model;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace ViewModel
{
    /// <summary>
    /// Класс модели представления для управления данными студентов.
    /// Обеспечивает взаимодействие интерфейса с бизнес-логикой.
    /// </summary>
    public class StudentViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие, уведомляющее интерфейс об изменении свойств.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Команда добавления нового студента.
        /// </summary>
        public RelayCommand AddStudentCommand { get; set; }

        /// <summary>
        /// Команда удаления выбранного студента.
        /// </summary>
        public RelayCommand DeleteStudentCommand { get; set; }

        /// <summary>
        /// Коллекция студентов, отображаемых в интерфейсе.
        /// </summary>
        public ObservableCollection<Student> Students { get; set; }

        /// <summary>
        /// Объект для взаимодействия с бизнес-логикой.
        /// </summary>
        private Logic _logic;

        /// <summary>
        /// Инициализирует команды, бизнес-логику
        /// и загружает список студентов.
        /// </summary>
        public StudentViewModel()
        {
            AddStudentCommand = new RelayCommand(AddNewStudent);
            DeleteStudentCommand = new RelayCommand(DeleteSelectedStudent);

            _logic = new Logic();
            Students = _logic.ShowTableList();
        }

        /// <summary>
        /// Получает или устанавливает имя нового студента.
        /// </summary>
        public string NewStudentName
        {
            get { return _newStudentName; }
            set
            {
                _newStudentName = value;
                OnPropertyChanged(nameof(NewStudentName));
            }
        }

        /// <summary>
        /// Поле для хранения имени нового студента.
        /// </summary>
        private string _newStudentName;

        /// <summary>
        /// Получает или устанавливает специальность нового студента.
        /// </summary>
        public string NewStudentSpeciality
        {
            get { return _newStudentSpeciality; }
            set
            {
                _newStudentSpeciality = value;
                OnPropertyChanged(nameof(NewStudentSpeciality));
            }
        }

        /// <summary>
        /// Поле для хранения специальности нового студента.
        /// </summary>
        private string _newStudentSpeciality;

        /// <summary>
        /// Получает или устанавливает группу нового студента.
        /// </summary>
        public string NewStudentGroup
        {
            get { return _newStudentGroup; }
            set
            {
                _newStudentGroup = value;
                OnPropertyChanged(nameof(NewStudentGroup));
            }
        }

        /// <summary>
        /// Поле для хранения группы нового студента.
        /// </summary>
        private string _newStudentGroup;

        /// <summary>
        /// Получает или устанавливает выбранного студента.
        /// </summary>
        public Student CurrentStudent
        {
            get { return _currentStudent; }
            set
            {
                _currentStudent = value;
                OnPropertyChanged(nameof(CurrentStudent));
            }
        }

        /// <summary>
        /// Поле для хранения выбранного студента.
        /// </summary>
        private Student _currentStudent;

        /// <summary>
        /// Получает или устанавливает сообщение об ошибке.
        /// </summary>
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }

        /// <summary>
        /// Поле для хранения сообщения об ошибке.
        /// </summary>
        private string _errorMessage;

        /// <summary>
        /// Добавляет нового студента с указанным именем,
        /// специальностью и группой.
        /// При возникновении исключения сохраняет сообщение об ошибке.
        /// </summary>
        private void AddNewStudent()
        {
            try
            {
                _logic.AddStudent(
                    NewStudentName,
                    NewStudentSpeciality,
                    NewStudentGroup
                );

                ErrorMessage = "";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        /// <summary>
        /// Удаляет выбранного студента и сбрасывает текущий выбор.
        /// При возникновении исключения сохраняет сообщение об ошибке.
        /// </summary>
        private void DeleteSelectedStudent()
        {
            try
            {
                _logic.DeleteStudent(CurrentStudent);
                CurrentStudent = null;
                ErrorMessage = "";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }

        /// <summary>
        /// Вызывает событие PropertyChanged для уведомления
        /// интерфейса об изменении значения свойства.
        /// </summary>
        /// <param name="propertyName">
        /// Название изменённого свойства.
        /// </param>
        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName)
            );
        }
    }
}