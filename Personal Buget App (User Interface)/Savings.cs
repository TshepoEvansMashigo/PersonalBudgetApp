using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Buget_App__User_Interface_
{
    public class Savings
    {
        public double SavingsAmount { get; set; }
        public double MonthlySavings { get; set; }
        public String Reason { get; set; }
        public int Years { get; set; }

        public Savings(double _savings , int _years ,String _reason)
        {
            SavingsAmount = _savings;
            Years = _years;
            Reason = _reason;
        }

        public double calculateMonthlySaving()
        {
            int repaymentMonths = Years * 12;  
            MonthlySavings = SavingsAmount / repaymentMonths;
            return MonthlySavings;
        }
    }
}
