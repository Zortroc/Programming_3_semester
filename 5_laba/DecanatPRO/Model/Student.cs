using System.ComponentModel;

namespace Model
{
    /// <summary>
    /// Представляет студента и уведомляет об изменении своих свойств.
    /// </summary>
    public class Student : INotifyPropertyChanged
    {
        /// <inheritdoc/>
        public event PropertyChangedEventHandler PropertyChanged;
        /// <summary>
        /// Получает или задаёт ФИО студента.
        /// </summary>
        public string Name 
        {
            get { return _name; }
            set { _name = value; OnPropertyChanged(nameof(Name)); }     
        }
        private string _name;
        /// <summary>
        /// Получает или задаёт направление подготовки студента.
        /// </summary>
        public string Speciality
        {
            get { return _speciality; }
            set { _speciality = value; OnPropertyChanged(nameof(Speciality)); }
        }
        private string _speciality;
        /// <summary>
        /// Получает или задаёт номер группы студента.
        /// </summary>
        public string Group
        {
            get { return _group; }
            set { _group = value; OnPropertyChanged(nameof(Group)); }
        }
        private string _group;

        private void OnPropertyChanged(string propertyName) 
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
