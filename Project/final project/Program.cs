using System.Diagnostics;

namespace final_project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Movie[] movie = new Movie[3];

            movie[0] = new Movie("The santa clause", 94, 13);
            movie[2] = new Movie("ELF", 117, 15);
            movie[1] = new Movie("A Wonderful Life", 125, 18);

            Reservation reservation1 = new Reservation("John Gill", movie[0],4);
            Reservation reservation2 = new Reservation("Kailey Perrel", movie[2], 2);

            Theater theater1 = new Theater(1, 100, movie[2]);
            Theater theater2 = new Theater(2, 125, movie[1]);

            Seat seat1a = new Seat("a", 1, theater1);
            Seat seatf5 = new Seat("f", 5, theater2);

            movie[0].DisplayInfo();
            
            Console.WriteLine("Is the movie over 2hrs: " + movie[0].IsLongMovie());

            Console.WriteLine("Added 1 ticket " + reservation1.AddTickets(1));

            Console.WriteLine("Total cost without discount: " + movie[0].CalculateTicketCost(5));

            Console.WriteLine("Discounted total: " + reservation1.CalculateDiscountedTotal(25));

            string choice;
           
            do
            {
                Console.WriteLine();
                Console.WriteLine("===== Movie Theater Menu =====");
                Console.WriteLine("1. View movies");
                Console.WriteLine("2. View reservations");
                Console.WriteLine("3. Theater Rooms");
                Console.WriteLine("4. Seats");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                     
                        for (int i = 0; i < movie.Length; i++)
                        {
                            movie[i].DisplayInfo();
                        }
                        break;

                    case "2":
                        reservation1.DisplayInfo();
                        Console.WriteLine();
                        reservation2.DisplayInfo();
                        break;

                    case "3":
                        theater1.DisplayInfo();
                        Console.WriteLine("Large room: " + theater1.IsRoomLarge());
                        Console.WriteLine("Max revenue: " + theater1.CalculateMaxRevenue());
                        Console.WriteLine();
                        
                        theater2.DisplayInfo();
                        Console.WriteLine("Large room: " + theater2.IsRoomLarge());
                        Console.WriteLine("Max revenue: " + theater2.CalculateMaxRevenue());
                        Console.WriteLine();


                        break;

                    case "4":
                        seat1a.DisplayInfo();
                        Console.WriteLine("Front row: " + seat1a.InFrontRow());
                        Console.WriteLine("Seat price: " + seat1a.CalculateSeatPrice());
                        Console.WriteLine();
                        Console.WriteLine();
                        seatf5.DisplayInfo();
                        Console.WriteLine("Front row: " + seatf5.InFrontRow());
                        Console.WriteLine("Seat price: " + seatf5.CalculateSeatPrice());
                        Console.WriteLine();

                        break;
                    
                    case "0":
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
                if (choice != "0")
                {
                    Console.WriteLine("Press Enter to continue");
                    Console.ReadLine();
                }

            }
            while (choice != "0");

        }
    }
}
