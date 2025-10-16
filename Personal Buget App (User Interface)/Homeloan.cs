using System;
using System.Collections.Generic;
using System.Text;

namespace Personal_Buget_App__User_Interface_
{
    class Homeloan : Expenses
    {
        //Initializations

        //Defining our own properties for users accomodation type 
        public enum AccomdationTypeEnum
        {
            RENT,
            BUYPROPERTY
        }

        //Default constructor
        public Homeloan(double _income, double _taxDeducted, double _groceries, double _waterAndLights, double _travelCost, double _cellphone, double _otherExpenses) :
            base(_income, _taxDeducted, _groceries, _waterAndLights, _travelCost, _cellphone, _otherExpenses)
        {

        }


        //Preperty which will be used to set users accommodation selection
        //Prone to less error
        AccomdationTypeEnum AccomodationType
        {
            set { if (value.Equals(AccomdationTypeEnum.RENT)) { value = AccomdationTypeEnum.RENT; } else { value = AccomdationTypeEnum.BUYPROPERTY; } }
        }

        // The following method will calculate monthly homeloan based on buy property
        public double MonthlyRepayment(double _PurchasePrice, double _total_deposit, int _intrestRate, int _months)
        {
            /*
             *P = Price
             *I = intrest
             *N = number of months
             */

            double _P = _PurchasePrice - _total_deposit;
            double _I = (double)_intrestRate / 100;  //devide the percentage by a 100
            int _N = _months / 12;  //devided by 12 to get number of years
            double monthlyRepayment = (double)_P * (_I + _I * _N) / _N;
            return monthlyRepayment;
        }

        //The following  method will be called after the monthly repayment has been calculated
        public bool IsAlert(double _MonthlyRepayment)
        {

            double alertValue = Income / 3;
            if (alertValue < _MonthlyRepayment) return true; else return false; // we check if the users monthly repayment is more than a third
        }

        //The following method calculates the money left after specified deductions
        public override double AfterDeductions(double homeloan, double carloan) //argument carloan should be invoked with the value zero not intented for use in this method
        {
            //we focus on the homeloan argument since we are calculating homeloan and not carloan
            double leftOver = (double)Income - (Groceries + WaterAndLights + TravelCost + CellPhone + OtherExpenses + homeloan + carloan);
            return leftOver;
        }
    }
}
