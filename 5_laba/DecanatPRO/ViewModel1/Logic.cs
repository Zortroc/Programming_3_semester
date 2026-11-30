using System;
using System.Collections.Generic;
using Model;

namespace BusinessLogic
{
    /// <summary>
    /// Содержит бизнес-логику управления списком студентов.
    /// </summary>
    public class Logic
    {
        private List<Student> students = new List<Student>();
        /// <summary>
        /// Создаёт экземпляр бизнес-логики и заполняет список тестовыми студентами.
        /// </summary>
        public Logic()
        {
            AddStudent("Иванов Иван Иванович", "Прикладная информатика", "ГФ25-02Б");
            AddStudent("Иванов Иван Иванович", "Прикладная информатика", "ГФ25-02Б");
            AddStudent("ffff", "ffff", "ПИ25-01");
            AddStudent("О Степан Сталинович", "Лечебное дело", "ЛД26-01Б");
            AddStudent("О Степан", "Лечебное дело", "ЛД26-01Б");
        }
        /// <summary>
        /// Проверяет введённые данные и добавляет нового студента в список.
        /// </summary>
        /// <param name="name">ФИО студента.</param>
        /// <param name="speciality">Направление подготовки.</param>
        /// <param name="group">Номер группы.</param>
        /// <exception cref="Exception">Возникает, если данные не проходят проверку.</exception>
        public void AddStudent(string name, string speciality, string group)
        {
            string[] values = { name, speciality, group };
            string[] fieldNames = { "ФИО", "Направление", "Группа" };

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = (values[i] ?? "").Trim();

                if (values[i] == "")
                {
                    throw new Exception($"Ошибка: {fieldNames[i]} не может быть пустым.");
                }

                while (values[i].Contains("  "))
                {
                    values[i] = values[i].Replace("  ", " ");
                }

                if (fieldNames[i] != "Группа")
                {
                    foreach (char s in values[i])
                    {
                        if (!char.IsLetter(s) && 
                            s != ' ')
                        {
                            throw new Exception($"Ошибка: {fieldNames[i]} может содержать только буквы и пробелы.");
                        }
                    }
                }
                else
                {
                    foreach (char s in values[i])
                    {
                        if (!char.IsLetterOrDigit(s) && 
                            s != '-')
                        {
                            throw new Exception("Ошибка: группа может содержать только буквы, цифры и дефис.");
                        }
                    }

                    if (values[i].StartsWith("-") || 
                        values[i].EndsWith("-"))
                    {
                        throw new Exception("Ошибка: группа не может начинаться или заканчиваться дефисом.");
                    }

                    if (values[i].Contains("--"))
                    {
                        throw new Exception("Ошибка: группа не может содержать два и более дефиса подряд.");
                    }
                }
            }

            students.Add(new Student 
            { 
                Name = values[0], 
                Speciality = values[1], 
                Group = values[2]
            });
        }
        /// <summary>
        /// Удаляет студента из списка по его порядковому номеру.
        /// </summary>
        /// <param name="studentNumber">Порядковый номер студента, начиная с единицы.</param>
        /// <exception cref="Exception">Возникает, если указан неверный номер.</exception>
        public void DeleteStudent(int studentNumber)
        {
            int index = studentNumber - 1;
            if (index >= 0 &&
                index < students.Count)
            {
                students.RemoveAt(index);
            }
            else
            { 
                throw new Exception("Неверный номер.");
            }    
        }
        /// <summary>
        /// Возвращает список студентов в виде массивов строк с их данными.
        /// </summary>
        /// <returns>Список данных студентов: ФИО, направление и группа.</returns>
        public List<string[]> ShowTableList()
        {
            List<string[]> studentsList = new List<string[]>();

            foreach (Student student in students)
            {
                studentsList.Add(
                    new string[]
                    {
                        student.Name, 
                        student.Speciality, 
                        student.Group
                    }
                );
            }
            return studentsList;
        }

    }
}
