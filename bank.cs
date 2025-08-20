namespace BankApp

{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank("the Bank", "1");

          
            Customer customer1 = new Customer("mahmoud", "154484844", new DateTime(2005, 10, 1));
            bank.AddCustomer(customer1);

            
            SavingsAccount customer2= new SavingsAccount(6.5);
           customer2.Accounts.Add(customer2);

           
           customer2.Deposit(1000);

            
            Console.WriteLine(customer2.MonthlyInterest());

            
            bank.GetReport();
        }
        
class Bank
    {
        public string Name { get; set; }
        public string BranchCode { get; set; }
        public List<Customer> Customers { get; set; }

        public Bank(string name, string branchCode)
        {
            Name = name;
            BranchCode = branchCode;
            Customers = new List<Customer>();
        }

        public void AddCustomer(Customer c)
        {
            Customers.Add(c);
        }

        public void RemoveCustomer(Customer c)
        {
            bool Remove = true;
            foreach (var account in c.Accounts)
            {
                if (account.Balance != 0) 
                {
                    Remove = false;
                    break;
                }
            }

            if (Remove)
            {
                Customers.Remove(c);
            }
            else
            {
                Console.WriteLine("Cannot remove customer. Accounts must have zero balance.");
            }
        }

        public void GetReport()
        {
            Console.WriteLine("the Report");
            foreach (var customer in Customers)
            {
                Console.WriteLine("Customer: " + customer.FullName + ", Total Balance: " + customer.GetTotalBalance());
                foreach (var acc in customer.Accounts)
                {
                    Console.WriteLine("  Account " + acc.AccountNumber + " Balance: " + acc.Balance);
                }
            }
        }
    }

    class Customer
    {
        private static int counter = 1;

        public int ID { get; private set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<Account> Accounts { get; set; }

        public Customer(string fullName, string nationalId, DateTime birth)
        {
            ID = counter++;
            FullName = fullName;
            NationalID = nationalId;
            DateOfBirth = birth;
            Accounts = new List<Account>();
        }

        public double totalBalance()
        {
            double total = 0;
            foreach (var acc in Accounts)
            {
                total += acc.Balance;
            }
            return total;
        }
    }

    abstract class Account
    {
        private static int accCounter = 1;

        public int AccountNumber { get; private set; }
        public double Balance { get; protected set; }
        public DateTime DateOpened { get; private set; }
        public List<Transaction> Transaction { get; set; }

        public Account()
        {
            AccountNumber = accCounter++;
            Balance = 0;
            DateOpened = DateTime.Now;
            Transaction = new List<Transaction>();
        }

        public virtual void Deposit(double amount)
        {
            Balance += amount;
            Transaction.Add(new Transaction("Deposit", amount, this));
        }

        public virtual void Withdraw(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                Transaction.Add(new Transaction("Withdraw", amount, this));
            }
            else
            {
                Console.WriteLine("Insufficient balance!");
            }
        }

        public void Transfer(Account toAccount, double amount)
        {
            if (Balance >= amount)
            {
                this.Withdraw(amount);
                toAccount.Deposit(amount);
                Transaction.Add(new Transaction("Transfer", amount, this, toAccount));
            }
            else
            {
                Console.WriteLine("cant transefer");
            }
        }
    }

    class SavingsAccount : Account
    {
        public double InterestRate { get; set; }

        public SavingsAccount(double interestRate)
        {
            InterestRate = interestRate;
        }

        public decimal MonthlyInterest()
        {
            return Balance * (decimal)InterestRate / 12;
        }
    }

    class CurrentAccount : Account
    {
        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(double  overdraftLimit)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Withdraw(double amount)
        {
            if ((Balance + OverdraftLimit) >= amount)
            {
                Balance =Balance- amount;
                Transaction.Add(new Transaction("Withdraw", amount, this));
            }
            else
            {
                Console.WriteLine("Overdraft limit exceeded!");
            }
        }
    }

    class Transaction
    {
        public DateTime Date { get; set; }
        public string Type { get; set; }
        public double Amount { get; set; }
        public Account From { get; set; }
        public Account To { get; set; }

        public Transaction(string type, double amount, Account from, Account to = null)
        {
            Date = DateTime.Now;
            Type = type;
            Amount = amount;
            From = from;
            To = to;
        }
    }

}
}
