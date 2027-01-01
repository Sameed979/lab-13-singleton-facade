namespace DesignPatterns
{
    internal sealed class DatabaseConnection
    {
        private static DatabaseConnection? _instance;
        private static readonly object _lock = new object();
        private DatabaseConnection() => Console.WriteLine("Database Connected!");
        public static DatabaseConnection GetInstance()
        {
            lock (_lock)
            {
                _instance ??= new DatabaseConnection();
                return _instance;
            }
        }
        public void ShowMessage() => Console.WriteLine("Using Database Connection");
    }

    internal class Account { public void VerifyAccount() => Console.WriteLine("Account verified."); }
    internal class Bank { public void CheckBalance() => Console.WriteLine("Balance checked."); }
    internal class ATM { public void DispenseCash() => Console.WriteLine("Cash dispensed."); }

    internal class ATMFacade
    {
        private readonly Account _account = new();
        private readonly Bank _bank = new();
        private readonly ATM _atm = new();
        public void WithdrawMoney()
        {
            _account.VerifyAccount();
            _bank.CheckBalance();
            _atm.DispenseCash();
        }
    }

    internal class Program
    {
        private static void Main()
        {
            var db1 = DatabaseConnection.GetInstance();
            var db2 = DatabaseConnection.GetInstance();
            db1.ShowMessage();
            db2.ShowMessage();
            Console.WriteLine($"Same instance: {ReferenceEquals(db1, db2)}");
            var pool = new DatabaseConnection[100];
            Parallel.For(0, 100, i => pool[i] = DatabaseConnection.GetInstance());
            Console.WriteLine($"Distinct instances (100 parallel calls): {pool.Distinct().Count()}");
            new ATMFacade().WithdrawMoney();
        }
    }
}
