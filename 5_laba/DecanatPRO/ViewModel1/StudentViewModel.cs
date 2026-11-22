using System;
using BusinessLogic;
using Model;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace ViewModel
{
    public class StudentViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public RelayCommand AddStudentCommand { get; set; }
        public RelayCommand DeleteStudentCommand { get; set; }

        public ObservableCollection<Student> Students { get; set; }

        private Logic _logic;

        public StudentViewModel()
        {
            AddStudentCommand = new RelayCommand(AddNewStudent);
            DeleteStudentCommand = new RelayCommand(DeleteSelectedStudent);

            _logic = new Logic();
            Students = _logic.ShowTableList();
        }

        public string NewStudentName
        {
            get { return _newStudentName; }
            set
            {
                _newStudentName = value;
                OnPropertyChanged(nameof(NewStudentName));
            }
        }
        private string _newStudentName;

        public string NewStudentSpeciality
        {
            get { return _newStudentSpeciality; }
            set
            {
                _newStudentSpeciality = value;
                OnPropertyChanged(nameof(NewStudentSpeciality));
            }
        }
        private string _newStudentSpeciality;

        public string NewStudentGroup
        {
            get { return _newStudentGroup; }
            set
            {
                _newStudentGroup = value;
                OnPropertyChanged(nameof(NewStudentGroup));
            }
        }
        private string _newStudentGroup;

        public Student CurrentStudent
        {
            get { return _currentStudent; }
            set
            {
                _currentStudent = value;
                OnPropertyChanged(nameof(CurrentStudent));
            }
        }
        private Student _currentStudent;

        public string ErrorMessage
        {
            get { return _errorMessage; }
            set
            {
                _errorMessage = value;
                OnPropertyChanged(nameof(ErrorMessage));
            }
        }
        private string _errorMessage;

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

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}