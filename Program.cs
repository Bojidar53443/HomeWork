using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Bojidar11g
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ownerName; decimal balance; string iban;

            Console.WriteLine("Enter owner name: ");
            ownerName = Console.ReadLine();

            Console.WriteLine("Enter balance: ");
            while (!decimal.TryParse(Console.ReadLine(), out balance))
            {
                Console.WriteLine("Try again: ");
            }

            Console.WriteLine("Enter IBAN (22 characters): ");
            iban = Console.ReadLine();

            try
            {
                BankAccount acc = new BankAccount(ownerName, balance, iban);
                Console.WriteLine("Bank account created successfully!");
                Console.WriteLine($"Owner: {acc.OwnerName}");
                Console.WriteLine($"IBAN: {acc.IBAN}");
                Console.WriteLine($"Balance: {acc.Balance} лв.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
