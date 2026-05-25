// See https://aka.ms/new-console-template for more information
using ConsoleBankingApplication;
using System.Data.Common;
using System.Security.Principal;
using System.Transactions;
bool showMenu = true;
BankAccount myAccount = new BankAccount();
//static void WelcomeMsg(){
//    Console.WriteLine("| Welcome to GRB bank!!! |");
//}
static void MenuDisplay(){
    Console.WriteLine("-------GRB BANk---------");
    //Console.WriteLine("-------------------------");
    ////WelcomeMsg();

    //Console.WriteLine("-------------------------");

    Console.WriteLine("1. Account creation");
    Console.WriteLine("2. View Account");
    Console.WriteLine("3. Check Balance");
    Console.WriteLine("4. Deposit");
    Console.WriteLine("5. Withdraw");
    Console.WriteLine("6. TransactionHistory");
    Console.WriteLine("7. Exit");
}
//static void DisplayAccountInfo(string accountHolderName, int accountNumber, decimal accountBalance){
//    Console.WriteLine("--- Account Details ---");
//    Console.WriteLine($"Name: {accountHolderName}");
//    Console.WriteLine($"Account Number: {accountHolderName}");
//    Console.WriteLine($"Balance: {accountBalance:C}");
//}

//static decimal Deposit(decimal accountBalance, decimal depositAmmount)
//{
//    Console.Write("Enter your deposit ammount : ");

//        depositAmmount = decimal.Parse(Console.ReadLine());
//        if (depositAmmount > 0)
//        {
//            accountBalance += depositAmmount;
//        }
//        else
//        {
//            Console.WriteLine("Enter valid amount above 0!!!");
//        }

//        Console.WriteLine("Your Current Balance : " + accountBalance);
//    return accountBalance;

//}

//static decimal Withdraw(decimal accountBalance, decimal withdrawalAmmount)
//{
//    Console.Write("Enter your Withdrawal ammount : ");

//    withdrawalAmmount = decimal.Parse(Console.ReadLine());
//    if (withdrawalAmmount > 0)
//    {
//        if (accountBalance > 0)
//        {
//            Console.WriteLine("Your Balance is : " + accountBalance);
//            accountBalance -= withdrawalAmmount;
//        }
//        else
//        {
//            Console.WriteLine("Account balance is Not enough to withdrawal !!!");
//        }
//    }
//    Console.WriteLine("Your account balance is : " + accountBalance);
//    return accountBalance;

//}

//String bankName = "GRB BANK";
//String accountHolderName = "";
//int accountNumber = 0;
//decimal accountBalance = 0;
//decimal depositAmmount = 0;
//decimal withdrawalAmmount = 0;
while (showMenu)
{
    Console.Clear();
    MenuDisplay();





    Console.Write("Choose your menu option to enter option Number :");
    int selectedOption = int.Parse(Console.ReadLine());

    Console.WriteLine("You select option : " + selectedOption);


    if (selectedOption == 1)
    {
        Console.Clear();
        Console.WriteLine("--- Account Creation ---");

        Console.Write("Enter your Account Number: ");
        int num = int.Parse(Console.ReadLine());

        Console.Write("Enter your Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your opening balance: ");
        decimal balance = decimal.Parse(Console.ReadLine());

        // Send the inputs directly into your object method
        myAccount.SetupAccount(name, num, balance);

        Console.WriteLine("\nAccount Setup Complete!");
        Console.ReadKey();
        //Console.WriteLine("Account creation");
        //Console.Write("Enter your Account Number :" );
        //accountNumber =int.Parse(Console.ReadLine());

        //Console.WriteLine("Enter your Name :");
        //accountHolderName = Console.ReadLine();

        //Console.WriteLine("Welcome to GRB Bank" + accountHolderName);

        //Console.WriteLine("Enter your opening balance");


        //decimal openingBalance = decimal.Parse(Console.ReadLine());
        //accountBalance += openingBalance;

        //Console.WriteLine("Welcome to " + bankName + accountHolderName + "."
        //    + "Your account number is " + accountNumber + " " + "Your balance is " + accountBalance);
        Console.ReadKey();
    }
    else if (selectedOption == 2)
    {

      
            Console.Clear(); // Clears the menu screen
            Console.WriteLine("--- Account Details ---");

            // Pull data directly from your object instance
            Console.WriteLine($"Account Holder Name : {myAccount.accountHolderName}");
            Console.WriteLine($"Account Number      : {myAccount.accountNumber}");
            Console.WriteLine($"Current Balance     : {myAccount.accountBalance:C}"); // :C formats it as currency

            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        
        //Console.WriteLine("Account Holder Name : " + accountHolderName);
        //Console.WriteLine("Account Number :" + accountNumber);
        //Console.WriteLine("Current balance :" + accountBalance);

        //DisplayAccountInfo(accountHolderName, accountNumber, accountBalance);

        //Console.ReadKey();

    }
    else if (selectedOption == 3)
    {
        Console.WriteLine("Account Balance :" + myAccount.accountBalance);
        Console.ReadKey();
    }
    else if (selectedOption == 4)
    {
        Console.Clear();
        Console.WriteLine("--- Deposit Money ---");
        Console.Write("Enter your deposit amount: ");

        // 1. TryParse prevents crashes if the user types letters like "abc"
        if (decimal.TryParse(Console.ReadLine(), out decimal depositAmount))
        {
            // 2. Check if the amount is logically valid (greater than zero)
            if (depositAmount > 0)
            {
                myAccount.Deposit(depositAmount);
                Console.WriteLine($"\nSuccessfully deposited {depositAmount:C}!");
                Console.WriteLine($"Current Balance: {myAccount.accountBalance:C}");
            }
            else
            {
                Console.WriteLine("\nError: Deposit amount must be greater than zero.");
            }
        }
        else
        {
            Console.WriteLine("\nError: Invalid input. Please enter a valid number.");
        }

        Console.WriteLine("\nPress any key to return to the menu...");
        Console.ReadKey();
        //Console.Write("Enter your deposit ammount : ");

        //decimal depositAmmount = decimal.Parse(Console.ReadLine());
        //myAccount.Deposit(depositAmmount);

        //Console.WriteLine("Deposit successful.");

        //Console.WriteLine($"Current Balance: {myAccount.accountBalance:C}");
        //Console.ReadKey();

    }
    else if (selectedOption == 5)
    {

        Console.Clear();
        Console.WriteLine("--- Withdraw Money ---");
        Console.Write("Enter your withdrawal amount: ");

        // 1. Prevent formatting crashes
        if (decimal.TryParse(Console.ReadLine(), out decimal withdrawalAmount))
        {
            // 2. Prevent negative withdrawal requests
            if (withdrawalAmount > 0)
            {
                // 3. Check if there are sufficient funds
                if (myAccount.accountBalance >= withdrawalAmount)
                {
                    myAccount.Withdraw(withdrawalAmount);
                    Console.WriteLine($"\nSuccessfully withdrew {withdrawalAmount:C}!");
                    Console.WriteLine($"Remaining Balance: {myAccount.accountBalance:C}");
                }
                else
                {
                    Console.WriteLine("\nError: Insufficient funds. You do not have enough balance.");
                }
            }
            else
            {
                Console.WriteLine("\nError: Withdrawal amount must be greater than zero.");
            }
        }
        else
        {
            Console.WriteLine("\nError: Invalid input. Please enter a valid number.");
        }

        Console.WriteLine("\nPress any key to return to the menu...");
        Console.ReadKey();
        //Console.Write("Enter Withdrawal Amount: ");
        //decimal withdrawalAmmount = decimal.Parse(Console.ReadLine());
        //myAccount.Withdraw(withdrawalAmmount);

        //Console.WriteLine("Deposit successful.");

        //Console.ReadKey();
    }
    else if (selectedOption == 6)
    {
        

        if (myAccount.TransactionHistory == null || myAccount.TransactionHistory.Count == 0)
        {
            Console.WriteLine("No transactions have been recorded yet.");
        }
        else
        {
            Console.WriteLine("\n--- Transaction History ---");
            Console.WriteLine("Date                | Type       | Amount    | Balance");
            Console.WriteLine("------------------------------------------------------");
            foreach (var record in myAccount.TransactionHistory)
            {
                Console.WriteLine($"{record.Date,-19} | {record.Type,-10} | {record.Amount,8:C} | {record.BalanceAfter,8:C}");
            }
        }

        Console.ReadKey();
    }
    else if (selectedOption == 7){
        showMenu = false;
    }
   
    else
    {
        Console.WriteLine("Invalid choice!!!");
        Console.ReadKey();
    }

}
/*switch (selectedOption)
{
    case 1:
        Console.WriteLine("Account Holder Name : " + accountHolderName);
        Console.WriteLine("Account Number :" + accountNumber);
        break;
    case 2:
        Console.WriteLine("Account Balance :" + accountBalance);
        break;
    case 3:
        Console.Write("Enter your deposit ammount : ");
        decimal depositAmmount = decimal.Parse(Console.ReadLine());
        accountBalance += depositAmmount;
        break;
    case 4:
        Console.Write("Enter your Withdrawal ammount : ");
        decimal withdrawalAmmount = decimal.Parse(Console.ReadLine());
        accountBalance -= withdrawalAmmount;
        break;
    case 5:
        Console.WriteLine("Exit");
        break;

    default:
        Console.WriteLine("Invalid choice!!!");
        break;

}*/
