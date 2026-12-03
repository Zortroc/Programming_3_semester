using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public abstract class EmployeeDecorator : Employee
    {
        protected Employee _employee;
        public EmployeeDecorator(Employee employee)
        {
            _employee = employee;
        }
        public override string GetInfo()
        {
            return _employee.GetInfo();
        }

        public override double CalculateSalary()
        {
            return _employee.CalculateSalary();
        }


    }
}
