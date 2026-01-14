using System.Diagnostics.Eventing.Reader;
using ConsoleFlight;

namespace ReservationApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Flight flight1;


        Flight flight2;

        Flight chooseFlight;


        private void Form1_Load(object sender, EventArgs e)
        {
            flight1 = new Flight("Cessna Citation X", "10:00 AM", "Denver", 4, 3);
            flight2 = new Flight("Piper", "2:00PM", "Kansas City", 3, 2);

            rdoDenver.Checked = true;
            flightUpdate(flight1);

        }

        private void rdoDenver_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoDenver.Checked)
            {


                chooseFlight = flight1;

                flightUpdate(chooseFlight);

            }
        }

        private void rdoKansasCity_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoKansasCity.Checked) { chooseFlight = flight2; flightUpdate(chooseFlight); }
        }

        private void flightUpdate(Flight theFlight)
        {
            txtDepartureTime.Text = theFlight.DepartureTime;
            txtDestination.Text = theFlight.Destination;
            txtPlanType.Text = theFlight.PlaneType;

            lstSeats.Items.Clear();

            for (int i = 0; i < theFlight.SeatChart.Length; i++)
            {

                lstSeats.Items.Add("Seat " + (i + 1 ) + " : " + theFlight.SeatChart[i]);

            }
        }

        private bool IsYes(out int theNumberOfSeats)
        {


            theNumberOfSeats = 0;

            string seat = txtRequestedSeat.Text;

            string passengerName = txtPassengerName.Text;

            if (string.IsNullOrEmpty(passengerName))
            {
                MessageBox.Show("You must enter the passenger name please!", "ERROR");
            }

            if (!int.TryParse(seat, out theNumberOfSeats))
            {


                MessageBox.Show("You must enter the valid number Please!", "ERROR");
                return false;
            }

            

            if (theNumberOfSeats < 1 || theNumberOfSeats > chooseFlight.SeatChart.Length)
            {

                MessageBox.Show("number of seat is out of the range Please", "ERROR");
                return false;
            }

            

            if (chooseFlight.IsFull())
            {

                MessageBox.Show("The flight is already full", "Full flight");
                return false;
            }
            return true;

        }

        private void btnMakeReservation_Click(object sender, EventArgs e)
        {
            int theNumberOfSeats;
           

            if(!IsYes(out theNumberOfSeats))
            {
                return;
            }
            string passengerName = txtPassengerName.Text;

            bool success = chooseFlight.MakeReservation(passengerName, theNumberOfSeats);

            if (success) { MessageBox.Show("Congratilations " + passengerName + "! You made your reservation", "Success"); }
            else
            {
                MessageBox.Show(passengerName + " the seat you chosen is taken by another already", "Seat already Taken");
            }

            flightUpdate(chooseFlight);
        }
       
    }
}
