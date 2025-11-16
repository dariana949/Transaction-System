using System;
using System.Security.Principal;
using Transaction_System;

class Program
{
	static void Main(string[] args)
	{
		Console.WriteLine("Please specify which operation you want to perform:");
		Console.WriteLine("1.create account, 2.deposit, 3.withdraw, 4.check balance, 5.exit");
		string? input = Console.ReadLine();
		string? normalizedInput = input?.Replace(" ", "").ToLower();
		bool isAccountCreated = false;
		if (Enum.TryParse<TypeOfAction>(normalizedInput, true, out var action))
		{
			AccountManager? accountManager = null;
			var accountStorage = new HashSet<AccountManager>();
			while (action != TypeOfAction.Exit)
			{
				
				if (!isAccountCreated && action != TypeOfAction.CreateAccount)
				{

					Console.WriteLine("Please create first an account!");
					return;
				}
				isAccountCreated = true;
				Enum.TryParse<TypeOfAction>(normalizedInput, true, out var mainAction);

				switch (mainAction)
				{
					case TypeOfAction.CreateAccount:
						Console.WriteLine("Please provide user information as followed: username, balance, account number");
						string? userInfo = Console.ReadLine();
						string[] parts = userInfo!.Split(',', StringSplitOptions.RemoveEmptyEntries);
						var newAccount = new AccountManager(parts[0], Convert.ToDecimal(parts[1]), parts[2]);
						if (accountStorage.Add(newAccount))
						{
							accountManager = newAccount;
							Console.WriteLine("Account was successfully created");
						}
						else
							Console.WriteLine($"Account with current account number: {parts[2]} already exists!");
						break;
					case TypeOfAction.Deposit:
						Console.WriteLine("Enter the amount of money you're going to deposit:");
						string? amount = Console.ReadLine();
						if (!decimal.TryParse(amount, out decimal amountToDeposit) || amountToDeposit <= 0)
						{
							Console.WriteLine("Invalid amount. Please enter a positive number.");
							return;
						}
						ExecuteIfAccountExists(accountManager, a => a.Deposit(Convert.ToDecimal(amount)));
						break;
					case TypeOfAction.Withdraw:
						Console.WriteLine("Enter the amount of money you're going to withdraw:");
						string? withdrawAmount = Console.ReadLine();
						decimal convertedAmount = Convert.ToDecimal(withdrawAmount);
						bool result = ExecuteIfAccountExists(accountManager, a => a.Withdraw(convertedAmount));
						Console.WriteLine(result ? "Withdrawal completed successfully" : $"Unable to withdraw the current balance: {withdrawAmount}");
						break;
					case TypeOfAction.CheckBalance:
						decimal? balance = GetCurrentBalance(accountManager, a => a.CheckBalance());
						if (balance != null)
							Console.WriteLine($"Your current balance is: {balance}");
						else Console.WriteLine("No account available to display balance.");
						break;
					case TypeOfAction.Exit:
						Console.WriteLine("Exit");
						return;
				}
				Console.WriteLine("Please specify which operation you want to perform:");
				Console.WriteLine("1.deposit, 2.withdraw, 3.check balance, 4.exit");
				input = Console.ReadLine();
				normalizedInput = input?.Replace(" ", "").ToLower();
				Enum.TryParse(normalizedInput, true, out action);
			}			
		}		
		else
		{
			Console.WriteLine("Invalid input type!");
		}


		bool ExecuteIfAccountExists(AccountManager? account, Action<AccountManager> action)
		{
			if (account != null)
			{
				action(account!);
				return true;
			}
			else Console.WriteLine("You should create an account first!");
			return false;
		}

		decimal? GetCurrentBalance(AccountManager? account, Action<AccountManager> action)
		{
			if (account != null)
			{
				return account.Balance;
			}
			return null;
		}
	}
}
