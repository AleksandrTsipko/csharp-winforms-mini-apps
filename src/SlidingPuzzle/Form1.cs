//Programmer: Aleksandr Tsipko
//Date: 26/04/2023
//ID: U234N0222
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ass2
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }

        //Declaring 2 arrays for winning and int sum for counting moves
        int[,] array2 = new int[3, 3];
        int sum=0;
        int[,] arrayForWin1 = new int[3, 3]
            { { 1, 2, 3 },
              { 4, 5, 6 },
              { 7, 8, 0 } };
        int[,] arrayForWin2 = new int[3, 3]
            { { 1, 2, 3 },
              { 8, 0, 4 },
              { 7, 6, 5 } };

        //Function to launch the new game
        private void NewGame()
        {
            tdarr();

            sum = 0;
            label1.Text = "Move# " + sum;

            if (array2[0, 0] == 0)
            {
                button1.Text = "";
            }
            else
            {
                button1.Text = array2[0, 0].ToString();
            }

            if (array2[0, 1] == 0)
            {
                button2.Text = "";
            }
            else
            {
                button2.Text = array2[0, 1].ToString();
            }

            if (array2[0, 2] == 0)
            {
                button3.Text = "";
            }
            else
            {
                button3.Text = array2[0, 2].ToString();
            }

            if (array2[1, 0] == 0)
            {
                button4.Text = "";
            }
            else
            {
                button4.Text = array2[1, 0].ToString();
            }

            if (array2[1, 1] == 0)
            {
                button5.Text = "";
            }
            else
            {
                button5.Text = array2[1, 1].ToString();
            }

            if (array2[1, 2] == 0)
            {
                button6.Text = "";
            }
            else
            {
                button6.Text = array2[1, 2].ToString();
            }

            if (array2[2, 0] == 0)
            {
                button7.Text = "";
            }
            else
            {
                button7.Text = array2[2, 0].ToString();
            }

            if (array2[2, 1] == 0)
            {
                button8.Text = "";
            }
            else
            {
                button8.Text = array2[2, 1].ToString();
            }

            if (array2[2, 2] == 0)
            {
                button9.Text = "";
            }
            else
            {
                button9.Text = array2[2, 2].ToString();
            }
        }

        //function for checking if user win
        private void solved(int[,]arr)
        {
            int counter = 0;
            for(int i=0;i<3;i++)
            {
                for(int j=0;j<3;j++)
                {
                    if(array2[i, j]==arrayForWin1[i, j] || array2[i, j] == arrayForWin2[i, j])
                    {
                        counter++;
                    }
                }
            }
            
            if(counter==9)
            {
                MessageBox.Show("Congratulations - You Win");
                pictureBox1.Visible = true;
            }
        }
 
        //function for counting moves
        private void countOfMoves()
        {
            sum++;
            label1.Text = "Move# ";
            label1.Text += sum;
        }

        //function for randomly insert numbers in 3x3 matrix
        private void tdarr()
        {
            int j = 0;
            int[] array = new int[9];
            
            for (int i = 0; i <= 8; i++)
            {
                array[j] = i;
                j++;
            }
            
            Random random = new Random();
            int r;
            int counter = 0;
            int x = 0, y = 0;

            do
            {
                r = random.Next(0, 9);
                
                if(array[r]!=9)
                {
                    array2[x, y] = array[r];
                    array[r] = 9;
                    counter++;
                    if(y<2)
                    {
                        y++;
                    }
                    else
                    {
                        y = 0;
                        x++;
                    }
                }

            } while (counter != 9);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NewGame();
        }

        private void beginnerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            advanceToolStripMenuItem.Checked = false;
        }

        private void advanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            beginnerToolStripMenuItem.Checked = false;
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Programmer: Aleksandr Tsipko");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void redToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor=Color.Red;
        }

        private void greenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Green;
        }

        private void blueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.BackColor = Color.Blue;
        }

        private void otherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                this.BackColor = colorDialog1.Color;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[0, 1] == 0) //statement to check if empty cell is near with this button
            {
                button1.Text = "";
                button2.Text = array2[0, 0].ToString();
                temp = array2[0, 0];
                array2[0, 0] = array2[0, 1];
                array2[0, 1] = temp;
                countOfMoves();
            }
            else if (array2[1, 0] == 0) //statement to check if empty cell is near with this button
            {
                button1.Text = "";
                button4.Text = array2[0, 0].ToString();
                temp = array2[0, 0];
                array2[0, 0] = array2[1, 0];
                array2[1, 0] = temp;
                countOfMoves();
            }
            solved(array2); //check if solved after changing the position of the numbers
        }

        private void button9_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[1, 2] == 0)
            {
                button6.Text = array2[2, 2].ToString();
                button9.Text = "";
                temp = array2[2, 2];
                array2[2, 2] = array2[1, 2];
                array2[1, 2] = temp;
                countOfMoves();
            }
            else if (array2[2, 1] == 0)
            {
                button8.Text = array2[2, 2].ToString();
                button9.Text = "";
                temp = array2[2, 2];
                array2[2, 2] = array2[2, 1];
                array2[2, 1] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            int temp;
            if(array2[2,2]==0)
            {
                button8.Text = "";
                button9.Text = array2[2, 1].ToString();
                temp = array2[2, 2];
                array2[2, 2] = array2[2, 1];
                array2[2, 1] = temp;
                countOfMoves();
            }
            else if(array2[1, 1] == 0)
            {
                button8.Text = "";
                button5.Text = array2[2, 1].ToString();
                temp = array2[1, 1];
                array2[1, 1] = array2[2, 1];
                array2[2, 1] = temp;
                countOfMoves();
            }
            else if(array2[2, 0] == 0)
            {
                button8.Text = "";
                button7.Text = array2[2, 1].ToString();
                temp = array2[2, 0];
                array2[2, 0] = array2[2, 1];
                array2[2, 1] = temp;
                countOfMoves();
            }
            solved(array2);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[0, 0] == 0)
            {
                button2.Text = "";
                button1.Text = array2[0, 1].ToString();
                temp = array2[0, 0];
                array2[0, 0] = array2[0, 1];
                array2[0, 1] = temp;
                countOfMoves();
            }
            else if (array2[0, 2] == 0)
            {
                button2.Text = "";
                button3.Text = array2[0, 1].ToString();
                temp = array2[0, 2];
                array2[0, 2] = array2[0, 1];
                array2[0, 1] = temp;
                countOfMoves();
            }
            else if (array2[1, 1] == 0)
            {
                button2.Text = "";
                button5.Text = array2[0, 1].ToString();
                temp = array2[1, 1];
                array2[1, 1] = array2[0, 1];
                array2[0, 1] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[2, 1] == 0)
            {
                button7.Text = "";
                button8.Text = array2[2, 0].ToString();
                temp = array2[2, 1];
                array2[2, 1] = array2[2, 0];
                array2[2, 0] = temp;
                countOfMoves();
            }
            else if (array2[1, 0] == 0)
            {
                button7.Text = "";
                button4.Text = array2[2, 0].ToString();
                temp = array2[1, 0];
                array2[1, 0] = array2[2, 0];
                array2[2, 0] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[0, 2] == 0)
            {
                button6.Text = "";
                button3.Text = array2[1, 2].ToString();
                temp = array2[0, 2];
                array2[0, 2] = array2[1, 2];
                array2[1, 2] = temp;
                countOfMoves();
            }
            else if (array2[1, 1] == 0)
            {
                button6.Text = "";
                button5.Text = array2[1, 2].ToString();
                temp = array2[1, 1];
                array2[1, 1] = array2[1, 2];
                array2[1, 2] = temp;
                countOfMoves();
            }
            else if (array2[2, 2] == 0)
            {
                button6.Text = "";
                button9.Text = array2[1, 2].ToString();
                temp = array2[2, 2];
                array2[2, 2] = array2[1, 2];
                array2[1, 2] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[1, 2] == 0)
            {
                button5.Text = "";
                button6.Text = array2[1, 1].ToString();
                temp = array2[1, 2];
                array2[1, 2] = array2[1, 1];
                array2[1, 1] = temp;
                countOfMoves();
            }
            else if (array2[1, 0] == 0)
            {
                button5.Text = "";
                button4.Text = array2[1, 1].ToString();
                temp = array2[1, 0];
                array2[1, 0] = array2[1, 1];
                array2[1, 1] = temp;
                countOfMoves();
            }
            else if (array2[0, 1] == 0)
            {
                button5.Text = "";
                button2.Text = array2[1, 1].ToString();
                temp = array2[0, 1];
                array2[0, 1] = array2[1, 1];
                array2[1, 1] = temp;
                countOfMoves();
            }
            else if(array2[2,1]==0)
            {
                button5.Text = "";
                button8.Text = array2[1, 1].ToString();
                temp = array2[2, 1];
                array2[2, 1] = array2[1, 1];
                array2[1, 1] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[0, 0] == 0)
            {
                button4.Text = "";
                button1.Text = array2[1, 0].ToString();
                temp = array2[0, 0];
                array2[0, 0] = array2[1, 0];
                array2[1, 0] = temp;
                countOfMoves();
            }
            else if (array2[1, 1] == 0)
            {
                button4.Text = "";
                button5.Text = array2[1, 0].ToString();
                temp = array2[1, 1];
                array2[1, 1] = array2[1, 0];
                array2[1, 0] = temp;
                countOfMoves();
            }
            else if (array2[2, 0] == 0)
            {
                button4.Text = "";
                button7.Text = array2[1, 0].ToString();
                temp = array2[2, 0];
                array2[2, 0] = array2[1, 0];
                array2[1, 0] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int temp;
            if (array2[0, 1] == 0)
            {
                button3.Text = "";
                button2.Text = array2[0, 2].ToString();
                temp = array2[0, 1];
                array2[0, 1] = array2[0, 2];
                array2[0, 2] = temp;
                countOfMoves();
            }
            else if (array2[1, 2] == 0)
            {
                button3.Text = "";
                button6.Text = array2[0, 2].ToString();
                temp = array2[1, 2];
                array2[1, 2] = array2[0, 2];
                array2[0, 2] = temp;
                countOfMoves();
            }
            solved(array2);
        }

        //function for picturebox which will be like a button new game
        private void pictureBox2_Click(object sender, EventArgs e) 
        {
            NewGame();
            pictureBox1.Visible = false;
        }

        //function for menu item new game
        private void newGameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            NewGame();
            pictureBox1.Visible = false;
        }
    }
}
