using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Gazprombank : IBankService
    {
        public string Name { get; set; } = "Газпромбанк";
        public double CalculateSalary(double baseSalary)
        {
            return baseSalary - baseSalary * 0.015;
        }
    }
}
