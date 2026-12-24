using System;
using System.Collections.Generic;

class Sample
{

    static void Main()
    {
        int accountNo = 1000;
        string[] accountType = { "Savings", "Current", "Fixed Deposit" };
        string[] bankOptions = { "Create Account", "Check Balance", "Deposit Money", "Withdraw Money", "Exit" };
        Dictionary<int, AccountHolderInfo> accountInfo = new Dictionary<int, AccountHolderInfo>();

        int choice = 1;
        //this loop goes till user wants to exit the program
        while (choice != 0)
        {
            Console.WriteLine("Enter your choice number for following options: ");
            for (int i = 0; i < bankOptions.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {bankOptions[i]}");
            }
            choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Please Enter your name sir/mam: ");
                    string name = Console.ReadLine();

                    Console.WriteLine("You have following options for the account Type to select:");
                    for (int i = 0; i < accountType.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {accountType[i]}");
                    }
                    Console.WriteLine("Please select your account type by entering the number: ");
                    int accountTypeChoice = Convert.ToInt32(Console.ReadLine());
                    accountInfo.Add(++accountNo, new AccountHolderInfo(name, accountType[accountTypeChoice - 1], 0));

                    break;
                case 2:
                    Console.WriteLine("Please Enter your account number to check balance: ");
                    int accNo = Convert.ToInt32(Console.ReadLine());
                    if (accountInfo.ContainsKey(accNo))
                    {
                        Console.WriteLine($"Your account balance is: {accountInfo[accNo].balance}");
                        Console.WriteLine($"Account Holder Name: {accountInfo[accNo].name}");
                        Console.WriteLine($"Account Type: {accountInfo[accNo].accountType}");
                    }
                    else
                    {
                        Console.WriteLine("Account number not found.");
                    }
                    break;
                case 3:
                    Console.WriteLine("Please Enter your account number to deposit money: ");
                    int depositAccNo = Convert.ToInt32(Console.ReadLine());
                    if (accountInfo.ContainsKey(depositAccNo))
                    {
                        Console.WriteLine("Please enter the amount to deposit: ");
                        double depositAmount = Convert.ToDouble(Console.ReadLine());
                        accountInfo[depositAccNo].balance += depositAmount;
                        Console.WriteLine($"Amount deposited successfully. New balance: {accountInfo[depositAccNo].balance}");
                    }
                    else
                    {
                        Console.WriteLine("Account number not found.");
                    }
                    break;
                case 4:
                    Console.WriteLine("Please Enter your account number to withdraw money: ");
                    int withdrawAccNo = Convert.ToInt32(Console.ReadLine());
                    if (accountInfo.ContainsKey(withdrawAccNo))
                    {
                        Console.WriteLine("Please enter the amount to withdraw: ");
                        double withdrawAmount = Convert.ToDouble(Console.ReadLine());
                        if (accountInfo[withdrawAccNo].balance >= withdrawAmount)
                        {
                            accountInfo[withdrawAccNo].balance -= withdrawAmount;
                            Console.WriteLine($"Amount withdrawn successfully. New balance: {accountInfo[withdrawAccNo].balance}");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient balance.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Account number not found.");
                    }
                    break;
                case 5:
                    Console.WriteLine("Exiting the Console Bank Application program. Thank you!");
                    choice = 0; // Set choice to 0 to exit the loop
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}


public class AccountHolderInfo
{
    public string name;
    public string accountType;
    public double balance;

    public AccountHolderInfo(string name, string accountType, double balance)
    {
        this.name = name;
        this.accountType = accountType;
        this.balance = balance;
    }
}