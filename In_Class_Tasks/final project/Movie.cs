using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace final_project
{
    internal class Movie
    {
        //feilds
        private string title;
        private int durationMin;
        private decimal ticketPrice;

        //constructors
        public Movie(string title, int durationMin, decimal ticketPrice)
        {
            this.title = title;
            this.durationMin = durationMin;
            this.ticketPrice = ticketPrice;

        }
        //methods

        public string GetTitle()
        {
            return title;
        }
        public int GetDurationMin()
        {
            return durationMin;
        }
        public decimal GetTicketPrice()
        {
            return ticketPrice;
        }
        public void SetTitle(string title)
        {
            if (string.IsNullOrEmpty(title))
                this.title = "unknown title";
            else
                this.title = title;
        }
        public void SetDurationMin(int durationMin)
        {
            if (durationMin <= 0)
                this.durationMin = 0;

            else

                this.durationMin = durationMin;

        }
        public void SetTicketPrice(decimal ticketPrice)
        {
            if (ticketPrice >= 0)
                this.ticketPrice = ticketPrice;
            else
                this.ticketPrice = 0;
        }
        public decimal CalculateTicketCost(int count)
        {
            if (count >= 1 && count <= 10)
                return ticketPrice * count;
            else
                return 0;
        }
        public bool IsLongMovie()
        {
            if (durationMin >= 120)
                return true;
            else
                return false;

        }
        public void DisplayInfo()
        {
            Console.WriteLine("Title: " + title);
            Console.WriteLine("Length of movie: " + durationMin);
            Console.WriteLine("Ticket Cost: " + ticketPrice.ToString("C"));
        }
    }
}
