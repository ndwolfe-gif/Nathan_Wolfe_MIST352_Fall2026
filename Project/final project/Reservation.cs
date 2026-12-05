using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace final_project
{
    internal class Reservation
    {
        //feilds

        private string customerName;
        private Movie movie;
        private int ticketCount;

        //constructors
        public Reservation(string customerName, Movie movie, int ticketCount)
        {
            this.customerName = customerName;
            this.movie = movie;
            this.ticketCount = ticketCount;
        }
        public string GetCustomerName()
        {
            return customerName;
        }
        public Movie GetMovie()
        {
            return movie;

        }
        public int GetTicketCount()
        {
            return ticketCount;
        }
        public void SetCustomerName(string customerName)
        {
            if (string.IsNullOrEmpty(customerName))
                this.customerName = "Unknown Customer";
            else
                this.customerName = customerName;
        }
        public void SetMovie(Movie movie)
        {
            if (movie != null)
                this.movie = movie;
            else
                this.movie = new Movie("Unknown Movie", 1, 0);
        }
        public void SetTicketCount(int Ticketcount)
        {
            if (Ticketcount >= 1 && Ticketcount <= 10)
                this.ticketCount = Ticketcount;
            else
                this.ticketCount = 1;
        }
        public decimal CalculateTotal()
        {
            return ticketCount * movie.GetTicketPrice();

        }
        public bool AddTickets(int Count)
        {
            if (Count > 0 && ticketCount + Count <= 10)
            {
                ticketCount += Count;
                return true;
            }

            else
            {
                return false;
            }
                
        }
        public decimal CalculateDiscountedTotal(decimal percent)
        {
            if (percent >= 0 && percent <= 100)
            {
                return CalculateTotal() - percent / 100 * CalculateTotal();
            }
            else
            {
                return CalculateTotal();
            }
        }
        public void DisplayInfo()
        {
            Console.WriteLine("Name: " + customerName);
           Console.WriteLine("Movie: " + movie.GetTitle());
            Console.WriteLine("Ticket Count: " + ticketCount);
            Console.WriteLine("Total: " + CalculateTotal());

        }

    }
}
