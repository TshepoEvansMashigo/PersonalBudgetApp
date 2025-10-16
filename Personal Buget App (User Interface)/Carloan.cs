using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Buget_App__User_Interface_
{
    class Carloan : Expenses
    {
        List<string> stringExpenses;
        public notifyUser del;
        public delegate bool notifyUser(double homerepayment, double carRepayment, double income, double savings, double totalExpenses);

        public Carloan(double _income, double _taxDeducted, double _groceries, double _waterAndLights, double _travelCost, double _cellphone, double _otherExpenses) :
            base(_income, _taxDeducted, _groceries, _waterAndLights, _travelCost, _cellphone, _otherExpenses)
        {
            del = new notifyUser(ExpensesExceed);
        }

        //Initialization
        string ModelAndMake { get; set; }
        double PurchasePrice { get; set; }
        double TotalDeposit { get; set; }
        double IntrestRate { get; set; }
        double EstimatedInsurancePremium { get; set; }
        double MonthlyRepayment { get; set; }
        double TotalExpenses { get; set; }

        public void AssignValues(string _modelAndMake, double _purchasePrice, double _totalDeposit, double _intrestRate, double _estimatedPremium, double homerepayment)
        {
            ModelAndMake = _modelAndMake;
            PurchasePrice = _purchasePrice;
            TotalDeposit = _totalDeposit;
            IntrestRate = _intrestRate;
            EstimatedInsurancePremium = _estimatedPremium;
           
        }

        public double CalculateMonthlyRepayment()
        {
            double _P = (double)PurchasePrice - TotalDeposit, _I = (double)IntrestRate / 100, _N = 5;
            return MonthlyRepayment = (double)_P * (_I + _I * _N) / 12 + EstimatedInsurancePremium;
        }


        public override double AfterDeductions(double homeloan, double carloan)
        {
            throw new NotImplementedException();
        }



        //Method to display all expenses
        public void DisplayExpenses(double houseRepayment)
        {
            var expenses = new List<KeyValuePair<string, double>>();
            //Save to list 
            expenses.Add(new KeyValuePair<string, double>("TAX DEDUCTIONS         ", TaxDeducted));
            expenses.Add(new KeyValuePair<string, double>("GROCERIES              ", Groceries));
            expenses.Add(new KeyValuePair<string, double>("WATER AND LIGHTS       ", WaterAndLights));
            expenses.Add(new KeyValuePair<string, double>("CELLPHONE BILLS        ", CellPhone));
            expenses.Add(new KeyValuePair<string, double>("TRAVEL COST            ", TravelCost));
            expenses.Add(new KeyValuePair<string, double>("OTHER EXPENSES         ", OtherExpenses));
            expenses.Add(new KeyValuePair<string, double>("Monthly Car Repayment  ", MonthlyRepayment));
            expenses.Add(new KeyValuePair<string, double>("Monthly house repayment", houseRepayment));
            expenses.Sort((x, y) => y.Value.CompareTo(x.Value));

            Console.WriteLine("*****************************************************\n" +
                "Expenses displayed by DESC\n" +
                              "*****************************************************\n");
            foreach (var item in expenses)
            {
                Console.WriteLine(item.Key + "    :R" + item.Value);
            }
        }

       public Boolean ExpensesExceed(double homerepayment, double carRepayment,double income ,double savings,double totalExpenses)
        {
            bool isExceed = false;
            double _totalExpenses = 0;
            _totalExpenses = (double)carRepayment + savings + homerepayment + totalExpenses;
            double incomeRoundedPercentage = (double)(income / 100) * 76;

            //Check if the expenses exceed 75% of income
            if (_totalExpenses > incomeRoundedPercentage)
            { isExceed = true; }
            else { isExceed = false; }
            return isExceed;
        }
        //Calc
    }
}

public  delegate Boolean notifyUser(double homerepayment, double carRepayment, double income, double savings, double totalExpenses);