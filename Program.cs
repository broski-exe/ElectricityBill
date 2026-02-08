using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using static System.Net.Mime.MediaTypeNames;

namespace ElectricityBill
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Customer customer1 = new Customer();
            

            Console.WriteLine($"Please enter Customer Id: ");

            customer1.Id = int.Parse(Console.ReadLine());

            Console.WriteLine($"Please enter Customer Name: ");

            customer1.Name = Console.ReadLine();


            Console.WriteLine($"Please enter Units consumed. Decimals Accepted: ");
            
            customer1.UnitsConsumed = float.Parse(Console.ReadLine());
            customer1.ElectricityBill();
            customer1.Surcharge();


            Console.WriteLine($"Customer {customer1.Id}: consumed {customer1.UnitsConsumed}");
            Console.WriteLine($"Amount Charges @ ${customer1.unitsper} per unit: {customer1.BillCharge}");
            Console.WriteLine($"Surcharge amount: {customer1.Surchargeamount}");
            Console.WriteLine($"----------------------------");
            Console.WriteLine($"Net Amount: {customer1.BillChargepost}");
        }
        



    }




}


            

        

  