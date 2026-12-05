using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace final_project
{
    internal class Seat
    {
        //feilds
        private string rowLetter;
        private int seatNumber;
        private Theater theater;

        //constuctors

        public Seat(string rowLetter, int seatNumber, Theater theater)
        {
            this.rowLetter = rowLetter;
            this.seatNumber = seatNumber;
            this.theater = theater;
        }

        //Getter / setters

        public string GetRowLetter()
        {
            return rowLetter;
        }
        public int GetSeat()
        {
            return seatNumber;

        }    
        public Theater GetTheater()
        {
            return theater;
        }
        public void SetRowLetter(string rowLetter)
        {
            if (rowLetter.Length == 1)
                this.rowLetter = rowLetter;
            else
                Console.WriteLine("unknown row");
        }
        public void SetSeat(int seatNumber)
        {
            if (seatNumber>0 && seatNumber<=125)
            this.seatNumber = seatNumber;
            else
            Console.WriteLine("unknown seat number");
            
        }
        public void SetTheater(Theater theater)
        {
            if (theater != null)
                this.theater = theater;
            else
                this.theater = new Theater(1, 100, new Movie("unknown", 90, 0)); //had to look this up 

        }
        public bool InFrontRow()
        {
            if (rowLetter == "A")
                return true;
            else
                return false;
        }
        public bool IsAisleSeat()
        {
            if (seatNumber == 1)
                return true;
            else
                return false;
        }
        public decimal CalculateSeatPrice()
        {
           decimal price = theater.Getmovie().GetTicketPrice();
            if (rowLetter == "a" || rowLetter == "b")
                return (price - price * 0.25m);
            else
                return price;

        }
        public void DisplayInfo()
        {
            Console.WriteLine("Row: " + rowLetter);
            Console.WriteLine("Seat Number: " + seatNumber);
            Console.WriteLine("Theater Room: " + theater.GetRoom());
        }
    }
}
