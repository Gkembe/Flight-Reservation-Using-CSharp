namespace ReservationApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rdoDenver = new RadioButton();
            rdoKansasCity = new RadioButton();
            lstSeats = new ListBox();
            lblAirlineSeatingChart = new Label();
            txtPlanType = new TextBox();
            txtDepartureTime = new TextBox();
            txtDestination = new TextBox();
            txtPassengerName = new TextBox();
            txtRequestedSeat = new TextBox();
            lblPlanType = new Label();
            lblDestination = new Label();
            lblDeparture = new Label();
            lblPassengerName = new Label();
            lblRequestedSeat = new Label();
            btnMakeReservation = new Button();
            SuspendLayout();
            // 
            // rdoDenver
            // 
            rdoDenver.AutoSize = true;
            rdoDenver.Location = new Point(97, 40);
            rdoDenver.Name = "rdoDenver";
            rdoDenver.Size = new Size(122, 36);
            rdoDenver.TabIndex = 0;
            rdoDenver.TabStop = true;
            rdoDenver.Text = "Denver";
            rdoDenver.UseVisualStyleBackColor = true;
            rdoDenver.CheckedChanged += rdoDenver_CheckedChanged;
            // 
            // rdoKansasCity
            // 
            rdoKansasCity.AutoSize = true;
            rdoKansasCity.Location = new Point(97, 120);
            rdoKansasCity.Name = "rdoKansasCity";
            rdoKansasCity.Size = new Size(165, 36);
            rdoKansasCity.TabIndex = 1;
            rdoKansasCity.TabStop = true;
            rdoKansasCity.Text = "Kansas City";
            rdoKansasCity.UseVisualStyleBackColor = true;
            rdoKansasCity.CheckedChanged += rdoKansasCity_CheckedChanged;
            // 
            // lstSeats
            // 
            lstSeats.FormattingEnabled = true;
            lstSeats.Location = new Point(97, 320);
            lstSeats.Name = "lstSeats";
            lstSeats.Size = new Size(350, 484);
            lstSeats.TabIndex = 2;
            // 
            // lblAirlineSeatingChart
            // 
            lblAirlineSeatingChart.AutoSize = true;
            lblAirlineSeatingChart.Location = new Point(152, 262);
            lblAirlineSeatingChart.Name = "lblAirlineSeatingChart";
            lblAirlineSeatingChart.Size = new Size(233, 32);
            lblAirlineSeatingChart.TabIndex = 3;
            lblAirlineSeatingChart.Text = "Airline Seating Chart";
            // 
            // txtPlanType
            // 
            txtPlanType.Location = new Point(979, 72);
            txtPlanType.Name = "txtPlanType";
            txtPlanType.Size = new Size(200, 39);
            txtPlanType.TabIndex = 4;
            // 
            // txtDepartureTime
            // 
            txtDepartureTime.Location = new Point(988, 271);
            txtDepartureTime.Name = "txtDepartureTime";
            txtDepartureTime.Size = new Size(200, 39);
            txtDepartureTime.TabIndex = 5;
            // 
            // txtDestination
            // 
            txtDestination.Location = new Point(979, 166);
            txtDestination.Name = "txtDestination";
            txtDestination.Size = new Size(200, 39);
            txtDestination.TabIndex = 6;
            // 
            // txtPassengerName
            // 
            txtPassengerName.Location = new Point(1075, 433);
            txtPassengerName.Name = "txtPassengerName";
            txtPassengerName.Size = new Size(200, 39);
            txtPassengerName.TabIndex = 7;
            // 
            // txtRequestedSeat
            // 
            txtRequestedSeat.Location = new Point(1075, 535);
            txtRequestedSeat.Name = "txtRequestedSeat";
            txtRequestedSeat.Size = new Size(200, 39);
            txtRequestedSeat.TabIndex = 8;
            // 
            // lblPlanType
            // 
            lblPlanType.AutoSize = true;
            lblPlanType.Location = new Point(787, 72);
            lblPlanType.Name = "lblPlanType";
            lblPlanType.Size = new Size(117, 32);
            lblPlanType.TabIndex = 10;
            lblPlanType.Text = "Plan Type";
            // 
            // lblDestination
            // 
            lblDestination.AutoSize = true;
            lblDestination.Location = new Point(795, 172);
            lblDestination.Name = "lblDestination";
            lblDestination.Size = new Size(136, 32);
            lblDestination.TabIndex = 11;
            lblDestination.Text = "Destination";
            // 
            // lblDeparture
            // 
            lblDeparture.AutoSize = true;
            lblDeparture.Location = new Point(771, 278);
            lblDeparture.Name = "lblDeparture";
            lblDeparture.Size = new Size(181, 32);
            lblDeparture.TabIndex = 12;
            lblDeparture.Text = "Departure Time";
            // 
            // lblPassengerName
            // 
            lblPassengerName.AutoSize = true;
            lblPassengerName.Location = new Point(828, 433);
            lblPassengerName.Name = "lblPassengerName";
            lblPassengerName.Size = new Size(191, 32);
            lblPassengerName.TabIndex = 13;
            lblPassengerName.Text = "Passenger Name";
            // 
            // lblRequestedSeat
            // 
            lblRequestedSeat.AutoSize = true;
            lblRequestedSeat.Location = new Point(828, 535);
            lblRequestedSeat.Name = "lblRequestedSeat";
            lblRequestedSeat.Size = new Size(179, 32);
            lblRequestedSeat.TabIndex = 14;
            lblRequestedSeat.Text = "Requested Seat";
            // 
            // btnMakeReservation
            // 
            btnMakeReservation.Location = new Point(901, 636);
            btnMakeReservation.Name = "btnMakeReservation";
            btnMakeReservation.Size = new Size(305, 46);
            btnMakeReservation.TabIndex = 15;
            btnMakeReservation.Text = "Make Reservation";
            btnMakeReservation.UseVisualStyleBackColor = true;
            btnMakeReservation.Click += btnMakeReservation_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1340, 841);
            Controls.Add(btnMakeReservation);
            Controls.Add(lblRequestedSeat);
            Controls.Add(lblPassengerName);
            Controls.Add(lblDeparture);
            Controls.Add(lblDestination);
            Controls.Add(lblPlanType);
            Controls.Add(txtRequestedSeat);
            Controls.Add(txtPassengerName);
            Controls.Add(txtDestination);
            Controls.Add(txtDepartureTime);
            Controls.Add(txtPlanType);
            Controls.Add(lblAirlineSeatingChart);
            Controls.Add(lstSeats);
            Controls.Add(rdoKansasCity);
            Controls.Add(rdoDenver);
            Name = "Form1";
            Text = "SCC Airline Reservation";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoDenver;
        private RadioButton rdoKansasCity;
        private ListBox lstSeats;
        private Label lblAirlineSeatingChart;
        private TextBox txtPlanType;
        private TextBox txtDepartureTime;
        private TextBox txtDestination;
        private TextBox txtPassengerName;
        private TextBox txtRequestedSeat;
        private Label lblPlanType;
        private Label lblDestination;
        private Label lblDeparture;
        private Label lblPassengerName;
        private Label lblRequestedSeat;
        private Button btnMakeReservation;
    }
}
