using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Manager : Employee
    {
        public override string GetInfo()
        {
            return "Менеджер";
        }

    }
}
