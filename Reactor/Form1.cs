using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media; // Needed for playing sound

namespace Reactor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); 
        }
                
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        // Button 3 click event - Main meltdown sequence
        private void button3_Click(object sender, EventArgs e)
        {
            // Load sound effects from resources
            SoundPlayer alertPlayer = new SoundPlayer(Properties.Resources.alertSFX);
            SoundPlayer seismicPlayer = new SoundPlayer(Properties.Resources.seismicSFX);
            SoundPlayer yodaPlayer = new SoundPlayer("yodaSFX.wav");


            // Set reactor labels to red and update button text
            reactor1StateLabel.BackColor = Color.Red;
            reactor2StateLabel.BackColor = Color.Red;
            reactorStateButton.Text = "MELTDOWN IMMINENT";

            // Flash the reactor lights 10 times
            for (int i = 0; i < 10; i++)
            {
                Refresh(); // Update UI
                System.Threading.Thread.Sleep(600); // Wait 600 ms

                // Set labels to white and play alert sound
                reactor1StateLabel.BackColor = Color.White;
                reactor2StateLabel.BackColor = Color.White;
                reactorStateButton.BackColor = Color.Red;
                alertPlayer.Play();

                Refresh(); // Update UI again
                System.Threading.Thread.Sleep(600); // Wait 600 ms

                // Reset label colors
                reactor1StateLabel.BackColor = Color.Red;
                reactor2StateLabel.BackColor = Color.Red;
                reactorStateButton.BackColor = Color.White;
            }

            // Flash the form background 7 times
            for (int x = 0; x < 7; x++)
            {
                BackColor = Color.Tan;
                Refresh();
                System.Threading.Thread.Sleep(200); // Wait 200 ms

                BackColor = Color.White;
                Refresh();
                System.Threading.Thread.Sleep(200); // Wait 200 ms

                // Play Yoda sound on the 6th flash
                if (x == 5)
                {
                    yodaPlayer.Play();
                }
            }

            // Final pause and play seismic sound
            Refresh();
            System.Threading.Thread.Sleep(1200); // Wait 1.2 seconds
            BackColor = Color.White; // Reset background color
            seismicPlayer.Play(); // Play seismic sound
        }
    }
}