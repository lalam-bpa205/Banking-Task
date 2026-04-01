namespace Banking_Taskk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank();
            Account account1 = new Account("Lala",1500);
            Account account2 = new Account("Jala",1200.20);
            Account account3 = new Account("Elnara",5000.50);

            Bank.ShowBankInfo();
        }
    }
}
