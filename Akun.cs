using System;
using System.Collections.Generic;
using System.Text;

namespace developer
{
    class Akun
    {
        private double_budget; //encap
        public double Budget
        {
            get { return _budget; }
            set { _budget = value; }
        }
        public void TampilkanBudget()
        {
            Console.WriteLine("Budget: " + Budget);
        }
    }
}
