using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Employee
    {
        public string Name { get; set; }
        public double BaseSalary { get; set; }
        public IBankService BankService { get; set; }

        public virtual string GetInfo()
        { 
            return "";
        }
        public virtual double CalculateSalary()
        { 
            return BankService.CalculateSalary(BaseSalary);
        }

    }
}
