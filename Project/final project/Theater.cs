using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Runtime.CompilerServices;
using System.Text;

namespace final_project
{
    internal class Theater
    {
      //feilds
        private int roomNumber;
        private int TotalSeats;
        private Movie movie;

        //constructors

        public Theater(int roomNumber, int TotalSeats, Movie movie)
        {
            this.roomNumber = roomNumber;
            this.TotalSeats = TotalSeats;
            this.movie = movie;
            
        }
        public int GetRoom()
        {
            return roomNumber;

        }
        public int GetSeats()
        {
            return TotalSeats;

        }
        public Movie Getmovie()
        {
            return movie;
        }
        public void SetRoom(int roomNumber)
        {
            if (roomNumber <= 0)
                Console.WriteLine("Theater room does not exist.");
            else
                this.roomNumber = roomNumber;
        }
        public void SetTotalSeats(int TotalSeats)
        {
            if (TotalSeats == 100 || TotalSeats == 125)
                this.TotalSeats = TotalSeats;
            else
                Console.WriteLine("Pick regular or large theater.");

        }
        public void SetMovie(Movie movie)
        {
            if (movie != null)
            {

                this.movie = movie;
            }
            else
                Console.WriteLine("No movie is playing in the theater.");
        }
        public bool IsRoomLarge()
        {
            if (TotalSeats == 125)
                return true;
            else
                return false;
        }
        public decimal CalculateMaxRevenue()
        {
            return TotalSeats * movie.GetTicketPrice();
        }
        public int CalculateAvalibleMovieTimes()
        {
            int Mlength = movie.GetDurationMin();
                // 15 min to clean theater
                return Mlength + 15;

        }
        public void DisplayInfo()
        {
            Console.WriteLine("Room: " + roomNumber);
            Console.WriteLine("Total Seats: " + TotalSeats);
            Console.WriteLine("Now Playing: " + movie.GetTitle());
        }
    }
}
