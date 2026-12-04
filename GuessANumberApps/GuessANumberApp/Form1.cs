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
            int userGuess = int.Parse(txtGuess.Text);
            guesses++;
            lblGuesses.Text = "Number of guesses: " + guesses;

            if (userGuess == secretNumber)
            {
                picFeedback.BackColor = Color.Green; 
                MessageBox.Show("You guessed it!");
                guesses = 0;
                picFeedback.BackColor = Color.Transparent;
                lblGuesses.Text = "Number of guesses: " + guesses;
                secretNumber = rnd.Next(0, 10);
            }
            else if (userGuess < secretNumber)
            {
                picFeedback.BackColor = Color.Red;  
                MessageBox.Show("Too low! Try higher.");
            }
            else
            {
                picFeedback.BackColor = Color.Red; 
                MessageBox.Show("Too high! Try lower.");
            }

            txtGuess.Clear();
            txtGuess.Focus();
        }

    }
}
