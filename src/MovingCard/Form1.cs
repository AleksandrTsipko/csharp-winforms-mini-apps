using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment1cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Point s; 
        private Point d;
        bool doDrag1 = false;
        bool doDrag2 = false;

        //drag and drop implementation for two picture boxes
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e) 
        {
            if (doDrag1)
            {
                pictureBox1.Left = pictureBox1.Left + e.X - s.X;
                pictureBox1.Top = pictureBox1.Top + e.Y - s.Y;
            }
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            s = e.Location;
            doDrag1 = true;
        }

        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            doDrag1 = false;
        }


        private void pictureBox2_MouseMove(object sender, MouseEventArgs e)
        {
            if (doDrag2)
            {
                pictureBox2.Left = pictureBox2.Left + e.X - d.X;
                pictureBox2.Top = pictureBox2.Top + e.Y - d.Y;
            }
        }

        private void pictureBox2_MouseDown(object sender, MouseEventArgs e)
        {
            d = e.Location;
            doDrag2 = true;
        }

        private void pictureBox2_MouseUp(object sender, MouseEventArgs e)
        {
            doDrag2 = false;
        }
        //

        private void MoveCard(PictureBox movingcard, PictureBox staticcard)
        {
            Timer animationt = new Timer(); //timer for animation
            animationt.Interval = 20; //declaring milliseconds between steps
            float xdiff = staticcard.Left - movingcard.Left; //counting distance
            float ydiff = staticcard.Top - movingcard.Top;
            int steps = 30;
            float stepx = xdiff / steps; //calculating distance for each step
            float stepy = ydiff / steps;
            int stepcounter = 0;

            animationt.Tick += Animation_Tick; //event assignment
            animationt.Start();

            void Animation_Tick(object sender, EventArgs e)
            {
                if (stepcounter < steps) 
                {
                    movingcard.Left += (int)stepx;
                    movingcard.Top += (int)stepy;
                    stepcounter++;
                }
                else
                {
                    animationt.Stop();
                    animationt.Dispose();
                    movingcard.Left = staticcard.Left;
                    movingcard.Top = staticcard.Top;
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Click(object sender, EventArgs e)
        {
            MoveCard(pictureBox1, pictureBox2);
        }
    }
}
