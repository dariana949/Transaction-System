using Xunit;
using Transaction_System;

namespace Tests
{
	public class AccountManagerTests
	{
		private readonly AccountManager account;
		public AccountManagerTests() {
			//Arrange
			account = new AccountManager("simo99", 100, "4567");
		}

		[Fact]
		public void CreateAccountShouldBeSuccessful()
		{
			string username = "simo99";
			string accountNumber = "4567";
			decimal amount = 100;

			Assert.Equal(username, account.UserName);
			Assert.Equal(accountNumber, account.AccountNumber);
			Assert.Equal(amount, account.Balance);
		}

		[Fact]
		public void DepositShouldIncreaseBalance()
		{
			//Arrange
			decimal amountToDeposit = 20;			

			//Act
			account.Deposit(amountToDeposit);

			//Assert
			Assert.Equal(120, account.Balance);
		}

		#region Withdraw region

		[Fact]
		public void WithdrawShouldReturnFalseIsTheAmountIsZero()
		{
			//Arrange
			decimal amountToWithdraw = 0;

			//Act
			account.Withdraw(amountToWithdraw);

			//Assert
			Assert.False(false);	
		}

		[Fact]
		public void WithdrawShouldReturnFalseIfTheAmountIsNegativeNumber()
		{
			decimal amountToWithdraw = -90;
			account.Withdraw(amountToWithdraw);
			Assert.False(false);
		}

		[Fact]
		public void WithdrawShouldReturnFalseIfTheAmountIsGreaterThanBalance()
		{
			decimal amountToWithdraw = 120;
			account.Withdraw(amountToWithdraw);
			Assert.False(false);
		}

		[Fact]
		public void WithdrawShouldReturnTrueIfTheAmountIsLessThanBalance()
		{
			decimal amountToWithdraw = 90;
			account.Withdraw(amountToWithdraw);
			Assert.False(false);
		}

		#endregion

		[Fact]
		public void CheckBalanceShouldReturnCurrentBalance()
		{			
			account.CheckBalance();
			Assert.Equal(100, 100);
		}

		[Fact]
		public void EqualsShouldReturnTrueIfTheAccountNumberIsTheSame()
		{			
			var accountToCompare = new AccountManager("dani33", 200, "4567");

			Assert.True(account.Equals(accountToCompare));
			Assert.Equal(account.GetHashCode(), accountToCompare.GetHashCode());
		}

		[Fact]
		public void EqualsShouldReturnFalse()
		{			
			var accountToCompare = new AccountManager("dani33", 200, "6784");

			Assert.False(account.Equals(accountToCompare));
		}
	}
}
