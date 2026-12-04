using System;
using System.Drawing;
using System.Windows.Forms;

namespace GuessANumberApp
{
    public partial class GuessANumberR : Form
    {
        Random rnd = new Random();
        int secretNumber;
        int guesses = 0;
        public GuessANumberR()
        {
            InitializeComponent();
            secretNumber = rnd.Next(0, 10);
        }
        private void btnCheck_Click(object sender, EventArgs e)
        {
             int userGuess;
            if (!int.TryParse(txtGuess.Text, out userGuess))
            {
                MessageBox.Show("Please enter a valid number.");
                txtGuess.Clear();
                txtGuess.Focus();
                return;
            }
            if (userGuess < 0 || userGuess > 9)
            {
                MessageBox.Show("Please enter a number between 0 and 9.");
                txtGuess.Clear();
                txtGuess.Focus();
                return;
            }
            guesses++;
            lblGuesses.Text = "Number of guesses: " + guesses;
            if (userGuess == secretNumber)
            {
                rtxtLog.BackColor = Color.LightGreen;
                MessageBox.Show("You guessed it!");
                rtxtLog.AppendText("WIN: You guessed " + secretNumber + " in " + guesses + " guesses!\n");
                rtxtLog.AppendText("----------------------------------------\n");
                guesses = 0;
                lblGuesses.Text = "Number of guesses: 0";
                rtxtLog.BackColor = Color.White;
                secretNumber = rnd.Next(0, 10);
            }
            else if (userGuess < secretNumber)
            {
                rtxtLog.BackColor = Color.LightCoral;
                MessageBox.Show("Too low! Try higher.");
                rtxtLog.AppendText(userGuess + " is too low.\n");
            }
            else
            {
                rtxtLog.BackColor = Color.LightCoral;
                MessageBox.Show("Too high! Try lower.");
                rtxtLog.AppendText(userGuess + " is too high.\n");
            }
            txtGuess.Clear();
            txtGuess.Focus();
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            guesses = 0;
            secretNumber = rnd.Next(0, 10);
            lblGuesses.Text = "Number of guesses: 0";
            rtxtLog.Clear();
            rtxtLog.BackColor = Color.White;
            txtGuess.Focus();
        }
    }
}
