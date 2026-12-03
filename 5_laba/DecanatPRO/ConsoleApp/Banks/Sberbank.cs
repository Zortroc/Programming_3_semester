using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Sberbank : IBankService
    {
        public string Name { get; set; } = "Сбербанк";
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary - baseSalary * 0.01;
        }
    }
}
