
using System;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee manager = new Manager
            {
                Name = "Петров Иван Васильевич",
                BaseSalary = 45000,
                BankService = new Gazprombank()
            };

            Employee engineer = new Engineer
            {
                Name = "Иванова Тамара Евгеньевна",
                BaseSalary = 60000,
                BankService = new Gazprombank()
            };

            Employee scientist = new Scientist
            {
                Name = "Сидоров Леонид Аркадьевич",
                BaseSalary = 50000,
                BankService = new Gazprombank()
            };

            Employee managerInfo = new IntermediateEnglishCertificate(manager)
            {
                ExaminationTitle = "Экзамен по английскому",
                YearOfSertificate = 2007
            };

            Employee scientistInfo = new AcademicDegree(scientist)
            {
                DissertationTitle = "Влияние фазы луны на способность хомячков к полётам",
                Year = 2015,
                ScienceArea = "Бесполезные исследования"
            };

            ShowEmployee(manager, managerInfo);
            ShowEmployee(engineer, engineer);
            ShowEmployee(scientist, scientistInfo);

            Console.WriteLine("================================");

            scientistInfo = new IntermediateEnglishCertificate(scientistInfo)
            {
                ExaminationTitle = "Экзамен по английскому",
                YearOfSertificate = 2024
            };

            Console.WriteLine(scientist.Name +
                ": добавлен сертификат о владении английским языком");

            engineer.BankService = new Sberbank();

            Console.WriteLine(engineer.Name +
                ": заменена банковская стратегия");

            Console.WriteLine("================================");

            ShowEmployee(manager, managerInfo);
            ShowEmployee(engineer, engineer);
            ShowEmployee(scientist, scientistInfo);

            Console.ReadKey();
        }

        static void ShowEmployee(Employee employee, Employee information)
        {
            Console.WriteLine(employee.Name);
            Console.WriteLine("Базовая зарплата: " + employee.BaseSalary);
            Console.WriteLine("Для перечисления зарплаты используется сервис "
                + employee.BankService.Name);
            Console.WriteLine("Зарплата после удержания комиссии сервиса: "
                + information.CalculateSalary());
            Console.WriteLine("Должность: " + information.GetInfo());
            Console.WriteLine();
            Console.WriteLine("============");
        }
    }
}
