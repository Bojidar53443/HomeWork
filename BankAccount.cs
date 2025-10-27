using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Bojidar11g
{
    internal class BankAccount
    {
        private string ownerName;
        private decimal balance;
        private string iban;

        public BankAccount(string ownerName, decimal balance, string iban)
        {
            OwnerName = ownerName;
            Balance = balance;
            IBAN = iban;
        }

        public string OwnerName
        {
            get { return ownerName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Името на собственика е задължително и не може да бъде празно.");
                }
                ownerName = value;
            }
        }

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Балансът не може да бъде отрицателен.");
                }
                balance = value;
            }
        }

        public string IBAN
        {
            get { return iban; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length != 22)
                {
                    throw new ArgumentException("IBAN трябва да бъде с дължина точно 22 символа.");
                }
                iban = value;
            }
        }
    }
}
