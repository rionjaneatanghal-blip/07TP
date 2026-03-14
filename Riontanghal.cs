using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TanghalRion
{
    public partial class Form1 : Form
    {
        private string correctWord = "flowers"; 



        public Form1()
        {
            InitializeComponent();
            lblGuess.Text = CreateHint(correctWord);
        }


        private string CreateHint(string word)
        {
            StringBuilder hint = new StringBuilder();

            for (int i = 0; i < word.Length; i++)
            {

                if (i == 0 || i == 4 || i == 6)
                {
                    hint.Append(char.ToUpper(word[i]));
                }
                else
                {
                    hint.Append("?");
                }
            }

            return hint.ToString();
        }




       

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userGuess = txtboxGuess.Text.Trim().ToLower();

            if (userGuess == "")
            {
                MessageBox.Show("Please enter a word.");
                return;
            }


            if (userGuess == correctWord)
            {
                lblGuess.Text = "Correct! The word is: " + correctWord;
                MessageBox.Show("You guessed it!");
            }
            else
            {
                lstWrongGuesses.Items.Add(userGuess);
                MessageBox.Show("Incorrect, try again.");
            }

            txtboxGuess.Clear();
            txtboxGuess.Focus();
        }


    }
}
        
        
    
