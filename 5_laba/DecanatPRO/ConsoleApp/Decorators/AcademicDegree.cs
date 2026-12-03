using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class AcademicDegree : EmployeeDecorator
    {
        public string DissertationTitle { get; set; }
        public int Year { get; set; }
        public string ScienceArea { get; set; }

        public AcademicDegree(Employee employee) : base(employee) 
        { }

        public override string GetInfo()
        {
            return _employee.GetInfo() + 
                "\nТема диссертационной работы: " 
                + DissertationTitle +
                "\nГод защиты: "
                + Year +
                "\nОбласть науки: "
                + ScienceArea;
        }
    }
}
