/*
 * class name: banking app
 * Version 1
 * Author: Georgia Beggs
 */

int choice;
int depositWithdrawChoice;
double depositAmount;
double withdrawAmount;
double accountBalance = 1000.00 ;

void Deposit()
{

    Console.WriteLine("You have chosen 1 - Deposit funds");

    Console.WriteLine($"Your current account balance is {accountBalance}");
    Console.WriteLine("Enter what you would like to deposit");
    depositAmount = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine($"You entered {depositAmount}");

    accountBalance += depositAmount;

    Console.WriteLine($"Your new account balance will be {accountBalance += depositAmount}");
 
}

void Withdraw()
{

    Console.WriteLine("You have chosen 2 - Withdraw funds");

    Console.WriteLine($"Your current account balance is {accountBalance}");

    Console.WriteLine("Enter what you would like to withdraw");
    withdrawAmount = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine($"You entered {withdrawAmount}");

    accountBalance -= withdrawAmount;

    Console.WriteLine($"Your new account balance will be {accountBalance -= withdrawAmount}");
}

void AccountInformation()
{

    Console.WriteLine("You have chosen 2 - View current account information");
    Console.WriteLine($"Your current account balance is {accountBalance}");

}

void BuildBankingApp()
{
    Console.WriteLine("Please choose and option (Enter 1 or 2)");
    Console.WriteLine("-----------");
    Console.WriteLine("1 - Deposit or withdraw funds");
    Console.WriteLine("2 - View current account information");

    choice = Convert.ToInt32(Console.ReadLine());

    if (choice == 1)
    {
        Console.WriteLine("You have chosen 1 -- Deposit or withdraw funds");
        Console.WriteLine("Select 1 to Deposit or 2 to Withdraw");
        depositWithdrawChoice = Convert.ToInt32(Console.ReadLine());

        if (depositWithdrawChoice == 1) {
            Deposit();
        } else if (depositWithdrawChoice == 2) {
            Withdraw();
        } else
        {
            Console.WriteLine("Invalid option, Please select 1 or 2");
        }
    }
    else if (choice == 2)
    {

        AccountInformation();

    }
    else
    {

        Console.WriteLine("Option invalid -- Please enter 1 or 2");
       
    }
}

    BuildBankingApp();
