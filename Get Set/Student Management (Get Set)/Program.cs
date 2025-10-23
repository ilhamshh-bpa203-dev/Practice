using Student_Management__Get_Set_.school;

namespace Student_Management__Get_Set_
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            double amount = 23.5;
            Student student = new Student(null, 20, 1000);

            //student.GetInfo();
            Account acc = new Account
            {
                Name = "Ilham",
                AccNumber = "1234567890",
                Balance = 34,
            };
            //acc.Deposit(amount);
            //acc.Withdraw(amount);
            acc.GetInfo();
        }
    }
}
