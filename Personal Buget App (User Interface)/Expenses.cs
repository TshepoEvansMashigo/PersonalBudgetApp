using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Buget_App__User_Interface_
{
    /*this class contains users expenses and monthly income properties needed for each run
    This values will be used to calculate monthly expenses*/

    abstract class Expenses
    {
        public double Income { get; set; }            //Income property varaible will be used to store users monthly income
        //NOTE!! TaxDeducted value is estimated by the user at run time
        public double TaxDeducted { get; set; }       //TaxDeducted will store the tax deducted from users monthly income

        //The following properties will capture users expenditures
        public double Groceries { get; set; }
        public double WaterAndLights { get; set; }
        public double TravelCost { get; set; }  //Including petrol
        public double CellPhone { get; set; }
        public double OtherExpenses { get; set; }

        //Defualt constructor which will be used to capture users details
        //And assign values to properties to be used internally
        public Expenses(double _income, double _taxDeducted, double _groceries, double _waterAndLights, double _travelCost, double _cellphone, double _otherExpenses)
        {
            Income = _income;
            TaxDeducted = _taxDeducted;
            Groceries = _groceries;
            WaterAndLights = _waterAndLights;
            TravelCost = _travelCost;
            CellPhone = _cellphone;
            OtherExpenses = _otherExpenses;
        }
        public abstract double AfterDeductions(double homeloan, double carloan);
    }
}
