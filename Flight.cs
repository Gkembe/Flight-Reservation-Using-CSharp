using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleFlight
{
    internal class Flight
    {
        //Fields go here
        private string planeType;
        private string departureTime;
        private string destination;
        private int rows;
        private int seats;
        private string[] seatChart;



        public Flight() { }

        public Flight(string thePlaneType, string  theDepartureTime, string theDestination, int rows, int seats)
        {
            PlaneType = thePlaneType;
            DepartureTime = theDepartureTime;
            Destination = theDestination;
            Rows = rows;
            Seats = seats;

            //Create the seatChart
            seatChart = new string[Rows * Seats]; 

            //Initialize the seatChart
            for(int theSeat = 0; theSeat <= seatChart.GetUpperBound(0); theSeat++)
            {
                seatChart[theSeat] = "Open";
            }
        }

        // the property procedures
        public string PlaneType
        {
            get { return planeType; }
            set { planeType = value; }
        }
        public string DepartureTime
        {
            get { return departureTime; }
            set { departureTime = value; }
        }
        public string Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        public int Rows
        {
            get { return rows; }
            set { rows = value; }
        }

        public int Seats
        {
            get { return seats; }
            set { seats = value; }
        }

        public string[] SeatChart
        {
            get { return seatChart; }
            set { seatChart = value; }
        }

        public bool MakeReservation(string passenger, int seat)
        {
            bool isOK = false;

            if (seat > 0 && seat <= SeatChart.GetUpperBound(0) + 1)
            {
                if (SeatChart[seat - 1] == "Open")
                {
                    SeatChart[seat - 1] = passenger;
                    isOK = true;
                }
            }

            return isOK;

        }

        public bool IsFull()
        {
            for (int i = 0; i < seatChart.Length; i++)
            {

                if (seatChart[i] == "Open") { return false; }

            }
            return true;
            //bool full = false;

            //return full;

            //return true;

        }


    }
}
