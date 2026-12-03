using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        public string ExaminationTitle { get; set; }
        public int YearOfSertificate { get; set; }

        public IntermediateEnglishCertificate(Employee employee) : base(employee) 
        { }

        public override string GetInfo()
        {
            return _employee.GetInfo() +
                "\nУровень английского: Intermediate" +
                "\nНаименование сертификата: "
                + ExaminationTitle +
                "\nДата: "
                + YearOfSertificate;
        }
    }
}
