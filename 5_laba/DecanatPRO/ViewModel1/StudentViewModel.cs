using System;
using System.Collections.Generic;
using BusinessLogic;
using Model;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace ViewModel
{
    /// <summary>
    /// Представляет модель представления студентов и связывает бизнес-логику с интерфейсом.
    /// </summary>
    public class StudentViewModel : INotifyPropertyChanged
    {
        private string _errorMessage;
        /// <summary>
        /// Получает или задаёт сообщение об ошибке.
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
        /// <inheritdoc/>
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
        /// Получает коллекцию студентов, автоматически уведомляющую об изменениях.
        /// </summary>
        public ObservableCollection<Student> Students { get; set; }

        private Logic _logic;
        /// <summary>
        /// Получает или задаёт ФИО нового студента.
        /// </summary>
        public string NewStudentName
        {
            get { return _newStudentName; }
            set { _newStudentName = value; OnPropertyChanged(nameof(NewStudentName)); }
        }
        private string _newStudentName;
        /// <summary>
        /// Создаёт модель представления, команды и загружает начальный список студентов.
        /// </summary>
        public StudentViewModel()
        {
            AddStudentCommand = new RelayCommand(AddNewStudent);
            DeleteStudentCommand = new RelayCommand(DeleteSelectedStudent);
            _logic = new Logic();
            Students = new ObservableCollection<Student>();

            foreach (string[] student in _logic.ShowTableList())
            {
                Students.Add(new Student
                {
                    Name = student[0],
                    Speciality = student[1],
                    Group = student[2],
                }
                );
            }
        }
        /// <summary>
        /// Получает или задаёт направление подготовки нового студента.
        /// </summary>
        public string NewStudentSpeciality
        {
            get { return _newStudentSpeciality; }
            set { _newStudentSpeciality = value; OnPropertyChanged(nameof(NewStudentSpeciality)); }
        }
        private string _newStudentSpeciality;
        /// <summary>
        /// Получает или задаёт группу нового студента.
        /// </summary>
        public string NewStudentGroup
        {
            get { return _newStudentGroup; }
            set {  _newStudentGroup = value; OnPropertyChanged(nameof(NewStudentGroup)); }
        }
        private string _newStudentGroup;

        private Student _currentStudent;
        /// <summary>
        /// Получает или задаёт выбранного в таблице студента.
        /// </summary>
        public Student CurrentStudent 
        {
            get { return _currentStudent; }
            set { _currentStudent = value; OnPropertyChanged(nameof(CurrentStudent)); }
        }

        private void DeleteSelectedStudent()
        {
            if (CurrentStudent == null)
            {
                ErrorMessage = "Ошибка: выберите студента для удаления.";
                return;
            }

            int studentNumber = Students.IndexOf(CurrentStudent) + 1;

            _logic.DeleteStudent(studentNumber);

            Students.Remove(CurrentStudent);
            CurrentStudent = null;

            ErrorMessage = "";
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void AddNewStudent()
        {
            try
            {
                _logic.AddStudent(
                    NewStudentName,
                    NewStudentSpeciality,
                    NewStudentGroup
                );

                List<string[]> students = _logic.ShowTableList();
                string[] student = students[students.Count - 1];

                Students.Add(new Student
                {
                    Name = student[0],
                    Speciality = student[1],
                    Group = student[2]
                });

                ErrorMessage = "";
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
        }
    }
}
