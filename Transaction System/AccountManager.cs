using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Transaction_System
{
	public class AccountManager
	{
		public string? UserName { get; set; }
		public decimal Balance { get; set; }
		private readonly object lockBalance = new();

		public string? AccountNumber { get; set; }

		public AccountManager(string userName, decimal currentBalance, string accountNumber)
		{
			UserName = userName;
			Balance = currentBalance;
			AccountNumber = accountNumber;
		}
	
		public void Deposit(decimal amount)
		{
			lock (lockBalance)
			{
				this.Balance += amount;
			}
		}

		public bool Withdraw(decimal amount)
		{
			if (amount <= 0) return false;
			
			lock (lockBalance)
			{
				if (amount < this.Balance)
				{
					this.Balance -= amount;
					return true;
				}
				return false; //or throw new InvalidOperationException("Insufficient funds!");
			}
		}

		public decimal CheckBalance()
		{
			lock (lockBalance)
			{
				return this.Balance;
			}
		}

		public override bool Equals(object? obj)
		{
			return obj is AccountManager other && AccountNumber == other.AccountNumber;
		}

		public override int GetHashCode()
		{
			return AccountNumber!.GetHashCode();
		}
	}
}
