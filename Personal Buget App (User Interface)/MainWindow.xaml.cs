using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Personal_Buget_App__User_Interface_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //Property Initialization
        Homeloan homeloan = null;
        Carloan carloan = null;
        Savings savings = null;
        Boolean isPaymentRent = true ,isHomeSelected = false ,isCarSelected = false , isSavingsSelected = false;
        double income = 0, taxDeducted = 0, groceries = 0, travelCost = 0, cellphoneBill = 0, waterAndLights = 0,
                   otherExpenses = 0 , houseMonthlyRepayment = 0 ,carPurchase, carDeposit,carInsurance ,carMonthlyPayment ,savingsMonthlyRepayment = 0, savingsAmount = 0 ,totalExpenditures;

        private void txtIncome_TextChanged(object sender, TextChangedEventArgs e)
        {
            if(txtIncome.Text == "")
            {
                btnExpenses.IsEnabled = false;
            }
            else
            {
                btnExpenses.IsEnabled = true;
            }
        }

        private void btnClearDisplay_Click(object sender, RoutedEventArgs e)
        {
            //Close all group panels
            gbCarMonthlyRepayment.Visibility = Visibility.Collapsed;
            gbHouseMonthlyRepayment.Visibility = Visibility.Collapsed;
            gbMonthlySavingsRepayment.Visibility = Visibility.Collapsed;
            gbDeductionsDisplay.Visibility = Visibility.Collapsed;
            gbMonthlyDeductions.Visibility = Visibility.Collapsed;

            //Show the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Visible;
        }

        String savingsReason = "", carNameAndModel ="";
        int savingYears = 0 , carIntrest = 0;

        public MainWindow()
        {
            InitializeComponent();
        }



        //Display homeloan groupBox So that a user can be able to  inter values for property of choice
        private void btnHomeLoan_Click(object sender, RoutedEventArgs e)
        {
            //Set to home selected to true
            
            //check if the group box is visible and close if not
            if(gbHomeLoan.Visibility == Visibility.Visible) {
                gbHomeLoan.Visibility = Visibility.Collapsed;
                isHomeSelected = false;
                btnCalHouse.IsEnabled = false;
            }
            else
            {
                gbHomeLoan.Visibility = Visibility.Visible;
                isHomeSelected = true;
                btnCalHouse.IsEnabled = true;

            }
            

        }

        private void btnCarLoan_Click(object sender, RoutedEventArgs e)
        {
            
            //check if the group box is visible and close if not
            if (gbCarLoan.Visibility == Visibility.Visible)
            {
                gbCarLoan.Visibility = Visibility.Collapsed;
                isCarSelected = false;
                btnCalCar.IsEnabled = false;
            }
            else
            {
                gbCarLoan.Visibility = Visibility.Visible;
                isCarSelected = true;
                btnCalCar.IsEnabled = true;
            }
        }

        //Display the Savings group box when the user clicks on the Savings button
        private void btnSavings_Click(object sender, RoutedEventArgs e)
        {
            //check if the group box is visible and close if not
            if (gbSavings.Visibility == Visibility.Visible)
            {
                gbSavings.Visibility = Visibility.Collapsed;
                isSavingsSelected = false;
                btnSavingsDisplay.IsEnabled = false;
            }
            else
            {
                gbSavings.Visibility = Visibility.Visible;
                isSavingsSelected = true;
                btnSavingsDisplay.IsEnabled = true;
            }

            if(gbSavings.Visibility == Visibility.Visible)
            {
                isSavingsSelected = true;
            }

        }

        //When the users clicks on Rent Radio button
        private void rbRent_Checked(object sender, RoutedEventArgs e)
        {
            //Close the buy property stack Panel and show Rent property
            spBuyLoan.Visibility = Visibility.Collapsed;
            stRentloan.Visibility = Visibility.Visible;
            isPaymentRent = true;
        }

        //Btn Expenses that needs to be clicked before a user can continue 
        private void btnExpenses_Click(object sender, RoutedEventArgs e)
        {
            //Close all group panels
            gbCarMonthlyRepayment.Visibility = Visibility.Collapsed;
            gbHouseMonthlyRepayment.Visibility = Visibility.Collapsed;
            gbMonthlySavingsRepayment.Visibility = Visibility.Collapsed;
            gbDeductionsDisplay.Visibility = Visibility.Collapsed;
            gbMonthlyDeductions.Visibility = Visibility.Collapsed;

            //Show the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Visible;

            //Get text from string and changing it to a double 
            //if the parse proccess fails .the methods will return false 
            Double.TryParse(txtIncome.Text, out income);
            Double.TryParse(txtTaxDeductions.Text, out taxDeducted);
            Double.TryParse(txtGroceries.Text, out groceries);
            Double.TryParse(txtCellphone.Text, out cellphoneBill);
            Double.TryParse(txtWaterAndLights.Text, out waterAndLights);
            Double.TryParse(txtOtherExpenses.Text, out otherExpenses);
            Double.TryParse(txtTravelCost.Text, out travelCost);

            //Check if the income field is not empty 
            //if not display the interations stack panel
            if(income == 0)
            {
                //Hide the buttons panel since well the app is not usefull 
                //without the users income 
                spInterationButtons.Visibility = Visibility.Collapsed;

                //Note also closing group box incase they are open but the buttons are hidden
                gbCarLoan.Visibility = Visibility.Collapsed;
                gbHomeLoan.Visibility = Visibility.Collapsed;
                gbSavings.Visibility = Visibility.Collapsed;
            }
            else
            {
                spInterationButtons.Visibility = Visibility.Visible;
                //initialize property 
                homeloan = new Homeloan(income, taxDeducted, groceries, waterAndLights, travelCost, cellphoneBill, otherExpenses);
            }
        }

        private void rdBuy_Checked(object sender, RoutedEventArgs e)
        {
            //Close the Rent property stack Panel and show Buy property
            stRentloan.Visibility = Visibility.Collapsed;
            spBuyLoan.Visibility = Visibility.Visible;

            //Set the isPropertyRent variable to false
            isPaymentRent = false;
        }

        //Event to call when the user clicks on the calculate house repayment button 
        private void btnCalHouse_Click(object sender, RoutedEventArgs e)
        {
            //Initialization 
            //Only to be used within this scope
            double monthlyRentPayment = 0 , housePurchasePrice= 0 , houseDeposit = 0;
            int houseNumberMonths = 0 , houseIntrestRate = 0;
            
            
            homeloan.MonthlyRepayment(housePurchasePrice, houseDeposit, houseIntrestRate, houseNumberMonths);

            //When the rent radio button is clicked
            if (isPaymentRent)
            {
                //Parse 
                Double.TryParse(txtRentMonthlyPrice.Text, out monthlyRentPayment);
                houseMonthlyRepayment = Math.Round(monthlyRentPayment,2,MidpointRounding.AwayFromZero);
            }
            else
            {
                //Parse buy property fields
                Double.TryParse(txtPurchasePrice.Text, out housePurchasePrice);
                Double.TryParse(txtHomeDeposit.Text, out houseDeposit);
                int.TryParse(txtHomeIntrestRate.Text, out houseIntrestRate);
                int.TryParse(txtHomeMonths.Text, out houseNumberMonths);
                //
                houseMonthlyRepayment = Math.Round(homeloan.MonthlyRepayment(housePurchasePrice, houseDeposit, houseIntrestRate, houseNumberMonths),2,MidpointRounding.AwayFromZero);
            }

            //Set the house price for display and show the house group box
            //also check if users monthly rental is not more than a third
            lblHousePrice.Content = "R" + houseMonthlyRepayment;

            if (homeloan.IsAlert(houseMonthlyRepayment)) houseAlert.Visibility = Visibility.Visible; else houseAlert.Visibility = Visibility.Collapsed;
            //Hide the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Collapsed;
            //Group box has to be displayed for a user to see
            gbHouseMonthlyRepayment.Visibility = Visibility.Visible;
        }

        //event to  call when the calculate car button is clicked
        private void btnCalCar_Click(object sender, RoutedEventArgs e)
        {
            //
            if (isCarSelected)
            {
                //set the car properties
                double.TryParse(txtCarPurchasePrice.Text, out carPurchase);
                int.TryParse(txtCarIntrestRate.Text, out carIntrest);
                double.TryParse(txtCarInsurance.Text, out carInsurance);
                double.TryParse(txtCarTotalDeposit.Text, out carDeposit);
                carNameAndModel = txtCarModelAndMake.Text;

                //Check if the user clicked property value
                if (isHomeSelected)
                {
                    carloan = new Carloan(homeloan.Income, homeloan.TaxDeducted, homeloan.Groceries, homeloan.WaterAndLights, homeloan.TravelCost, homeloan.CellPhone, homeloan.OtherExpenses);
                }
                else
                {
                    carloan = new Carloan(income, taxDeducted, groceries, waterAndLights, travelCost, cellphoneBill, otherExpenses);
                }

                //Assign car values
                carloan.AssignValues(carNameAndModel, carPurchase, carDeposit, carIntrest, carInsurance, houseMonthlyRepayment);

                //Set the car Monthly repayment 
                carMonthlyPayment = Math.Round(carloan.CalculateMonthlyRepayment(),2,MidpointRounding.AwayFromZero);
            }
            //Set the car monthly repayment label to calculated value
            lblCarNameAndMake.Content = txtCarModelAndMake.Text;
            lblCarPrice.Content ="R"+carMonthlyPayment;

            //Hide the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Collapsed;
            //Set the group box visibility to true 
            gbCarMonthlyRepayment.Visibility = Visibility.Visible;
        }


        //Event to call when the calculate all deductions button is clicked
        private void btnCalDeductions_Click(object sender, RoutedEventArgs e)
        {
            //check if car , home ,and savings if they are clicked
            //if they are clicked display the monthly expense else we hide the house stack panel

            //house
            if (isHomeSelected)
            {
                lblDeductionsHomeloan.Content = "R" + houseMonthlyRepayment;
                spDeductionsHouse.Visibility = Visibility.Visible;
            }
            else
            {
                spDeductionsHouse.Visibility = Visibility.Collapsed;
            }

            //car
            if (isCarSelected)
            {
                lblDeductionsCarloan.Content = "R" + carMonthlyPayment;
                spDeductionsCar.Visibility = Visibility.Visible;
            }
            else
            {
                spDeductionsCar.Visibility = Visibility.Collapsed;
            }


            //Savings 
            if (isSavingsSelected)
            {
                lblDeductionsSavings.Content = "R" + savingsMonthlyRepayment;
                spDeductionSavings.Visibility = Visibility.Visible;
            }
            else
            {
                spDeductionSavings.Visibility = Visibility.Collapsed;
            }

            //Total expenditures
            totalExpenditures = (double) Math.Round(taxDeducted + groceries + waterAndLights + cellphoneBill + otherExpenses + travelCost,2,MidpointRounding.AwayFromZero);

            //Display total expenditures
            lblDeductionsExpenditure.Content = "R" + totalExpenditures;

            //calculate available money after all deductions 
            double availableMoney =(Double) Math.Round( income - (totalExpenditures + carMonthlyPayment + houseMonthlyRepayment + savingsMonthlyRepayment),2,MidpointRounding.AwayFromZero);

            //display 
            lblDeductionsAfter.Content = "R" + availableMoney;

            Boolean isNoteOn = false;
            //
            if (isCarSelected)
            {
                isNoteOn = carloan.del.Invoke(houseMonthlyRepayment, carMonthlyPayment, income, savingsMonthlyRepayment, totalExpenditures);
            }
            else
            {
                carloan = new Carloan(10,10,10,10,10,10,10);
                isNoteOn = carloan.del.Invoke(houseMonthlyRepayment, carMonthlyPayment, income, savingsMonthlyRepayment, totalExpenditures);
            }

            //Check if note is on
            if (isNoteOn)
            {
                imgNote.Visibility = Visibility.Visible;
            }
            else
            {
                imgNote.Visibility = Visibility.Collapsed;
            }
            //Hide the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Collapsed;
            //set the visibility to visible
            gbMonthlyDeductions.Visibility = Visibility.Visible;
        }

        //Event to call when the display expenses button is clicked 
        private void btnDisplayExpenses_Click(object sender, RoutedEventArgs e)
        {
            //List of all expenses
            var expenses = new List<KeyValuePair<string, double>>();
            //Save to list 
            expenses.Add(new KeyValuePair<string, double>("TAX DEDUCTIONS           ", taxDeducted));
            expenses.Add(new KeyValuePair<string, double>("GROCERIES                ", groceries));
            expenses.Add(new KeyValuePair<string, double>("WATER AND LIGHTS         ", waterAndLights));
            expenses.Add(new KeyValuePair<string, double>("CELLPHONE BILLS          ", cellphoneBill));
            expenses.Add(new KeyValuePair<string, double>("TRAVEL COST              ", travelCost));
            expenses.Add(new KeyValuePair<string, double>("OTHER EXPENSES           ", otherExpenses));
            expenses.Add(new KeyValuePair<string, double>("MONTHLY CAR REPAYMENT    ", carMonthlyPayment));
            expenses.Add(new KeyValuePair<string, double>("MONTHLY HOUSE REPAYMENT  ", houseMonthlyRepayment));
            expenses.Add(new KeyValuePair<string, double>("MONTHLY SAVINGS REPAYMENT", savingsMonthlyRepayment));
            
            //sort the list in decending order
            expenses.Sort((x, y) => y.Value.CompareTo(x.Value));

            //display the list to the user

            Label tag, amount;
            StackPanel stack;

            spDisplayExpenses.Children.Clear();

            foreach (var item in expenses)
            {
                //Stack panel to hold values
                stack = new StackPanel();
                stack.Orientation = Orientation.Horizontal;

                //The display name
                tag = new Label();
                tag.Content = item.Key;
                tag.Width = 200;
                tag.FontWeight = FontWeights.Bold;
                tag.Margin = new Thickness(40, 4, 0, 0);

                //Add children
                stack.Children.Add(tag);

                //the price of the expense

                amount = new Label();
                amount.Content = "R"+ item.Value;
                amount.FontWeight = FontWeights.Bold;
                amount.FontSize = 20;
                amount.Margin = new Thickness(50, 4, 0, 0);

                stack.Children.Add(amount);

                //Add the stack to a list of expenses
                spDisplayExpenses.Children.Add(stack);
            }

            //Hide the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Collapsed;
            //Show Panel
            gbDeductionsDisplay.Visibility = Visibility.Visible;
        }

        //Event for Displaying savings
        private void btnSavingsDisplay_Click(object sender, RoutedEventArgs e)
        {
            //parse savings property values
            double.TryParse(txtSavingsPrice.Text, out savingsAmount);
            int.TryParse(txtSavingsYears.Text, out savingYears);
            savingsReason = txtSavingsReason.Text;


            savings = new Savings(savingsAmount,savingYears,savingsReason);
            savingsMonthlyRepayment = Math.Round(savings.calculateMonthlySaving(),2,MidpointRounding.AwayFromZero);

            //Display savings accordingly
            lblMonthlySavingAmount.Content = "R" + Math.Round(savings.SavingsAmount,2,MidpointRounding.AwayFromZero);
            lblMonthlySaving.Content = "R" + savingsMonthlyRepayment;
            lblSavingsYears.Content = savings.Years;

            //Hide the wellcome stack
            gbWellcomeScreen.Visibility = Visibility.Collapsed;
            //set the panels to visible
            gbMonthlySavingsRepayment.Visibility = Visibility.Visible;
        }
    }
}
