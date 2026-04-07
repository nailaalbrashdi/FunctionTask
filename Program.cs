namespace FunctionTask
{
    internal class Program
    {
        static void Main(string[] args)

        {
            bool exit = false;
            while (exit == false)
            {
                Console.WriteLine("choose an option");
                Console.WriteLine("1.Today's Greeting");
                Console.WriteLine("2.Star Border");
                Console.WriteLine("3.Random Motivational Quote");
                Console.WriteLine("4.Personalised Invoice Header");
                Console.WriteLine("5.Number Pattern Printer");
                Console.WriteLine("6.Word Frequency Analyser");
                Console.WriteLine("7.Temperature Converter");
                Console.WriteLine("8.Password Strength Checker");
                Console.WriteLine("9.Simple Statistics Calculator");
                Console.WriteLine("10.Session Timer");
                Console.WriteLine("11.Magic Number Generator");
                Console.WriteLine("12.Inspirational Day Message");
                Console.WriteLine("13.Flexible Discount Calculator");
                Console.WriteLine("14.Configurable Report Header");
                Console.WriteLine("15.Smart Product Search");
                Console.WriteLine("16.Exit");

                int option = int.Parse(Console.ReadLine());
                switch (option)

                {
                    case 1: //Today's Greeting

                        PrintDailyGreeting();

                        break;
  
                    case 2:


                        break;
                    case 3:
                        break;
                    case 4:
                        
                    Console.WriteLine("enter customer name:");
                    string customerName = Console.ReadLine().ToUpper();

                    Console.WriteLine("enter the date(dd/MM/yyyy):");
                    string invoiceDate = Console.ReadLine();
                    
                    PrintInvoiceHeader(customerName, invoiceDate);

                        break;
                    case 5:
                        break;
                    case 6:
                        break;
                    case 7:
                        break;
                    case 8:
                        break;
                    case 9:
                        break;
                    case 10:
                        break;
                    case 11:
                        break;
                    case 12:
                        break;
                    case 13:
                        break;
                    case 14:
                        break;
                    case 15:
                        break;
                    case 16:
                        break;
                    default:
                        break;


                }

                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
            
        }

        static public void PrintDailyGreeting()
        {
            Console.WriteLine("Good morning, Trainee!");
            DateTime todaysDateTime= DateTime.Now;
            string currentDate = todaysDateTime.ToString("dd/MM/yyyy");
            string currentTime = todaysDateTime.ToString(" hh:mm tt");
            Console.WriteLine("todays date is :" + currentDate);
            Console.WriteLine("current time is :" + currentTime);
            Console.WriteLine("Let's code something great today!");

        }

        static public void PrintInvoiceHeader(string customerName, string invoiceDate)
        {
            Console.WriteLine("==========================");
            Console.WriteLine("INVOICE");
            Console.WriteLine("customer :" + customerName);
            Console.WriteLine("Date :" + invoiceDate);
            Console.WriteLine("==========================");

        }


    }
}
