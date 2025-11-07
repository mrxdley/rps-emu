using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RPS
{
    public partial class RPSMain : Form
    {
        Random rnd = new Random(); //no seed needed on this scale
        int computerChoice; //stores computer choice as an index, not a string

        bool cheating;
        int roundCount;

        int winCount, lossCount; //keep score

        SettingsForm settingsForm = new SettingsForm(); //gives us access to the other menu

        List<string> choices = new List<string> { "Rock", "Paper", "Scissors" }; //self explanatory
        string playerChoice;

        public RPSMain()
        {
            InitializeComponent();
        }

        private async void beginGameBtn_Click(object sender, EventArgs e)
        {
            roundCount = settingsForm.numberOfRounds(); //grabs number of rounds
            if (roundCount == 1 )
            {
                beginGameBtn.Text = "Round 1" + (roundCount).ToString();
            }

            for (int r = 0; r < roundCount; r++) //"chuck it all in a massive for loop, why not? what could possibly go wrong"
            {
                beginGameBtn.Text = "Round " + (r+1).ToString();
                for (int i = 0; i < this.Controls.Count; i++) //iterates through all button controls
                {
                    if (this.Controls[i] is Button)
                    {
                        this.Controls[i].Enabled = false; //disables them to prevent user changing settings mid game
                    }
                }

                resultText.Text = null;
                playerChoice = null;

                gameText.Text = (" - READY? - ");
                Update();
                Thread.Sleep(1000); //aesthetic - suspense - UX

                for (int i = 0; i < choices.Count; i++)
                {
                    gameText.Text = choices[i] + "... "; //more suspense
                    Update();
                    Thread.Sleep(500);
                }

                computerChoice = rnd.Next(2); //picks a item

                cheating = settingsForm.cheating(); //checks if the user is cheating
                if (cheating)
                {
                    gameText.Text = choices[computerChoice];
                    Update();
                }
                else
                {
                    gameText.Text = "SHOOT: ";
                    Update();
                }

                rockBtn.Enabled = true;
                paperBtn.Enabled = true;
                scissorsBtn.Enabled = true;

                await Task.Run(() => playerInput()); //waits for the user to pick
                                                     //this is asynchronous because otherwise, UI freezes up.
                                                     //how are you meant to wait for a user that can't give us a input? 
                                                     //this is likely overcomplicating.

                gameText.Text = "The computer chose " + choices[computerChoice] + "!";
                Update();

                decideWinner(); //long list of if statements. dont want to clog up main loop
                //could make the function return a "win"/"loss" by means of true or false but hey, its easier to search the string
                if (resultText.Text.Contains("Win")) //win scenario
                {
                    winCount++;
                }
                if (resultText.Text.Contains("Lose"))
                {
                    lossCount++;
                }
                else
                {
                    //win/loss doesn't change with draws
                }

                beginGameBtn.Enabled = true;
                if (roundCount == 1) 
                {
                    beginGameBtn.Text = "RESET?";
                }
                else
                {
                    beginGameBtn.Text = "NEXT ROUND";
                    //wait until the next button press
                    await Task.Delay(10000); //gives the user 10 seconds
                                             //lazy code - i didnt know how to get it to wait until the button press without crossthreading
                }
            }

            if (winCount > lossCount)
            {
                resultText.Text = ("You won " + winCount.ToString() + " out of " + roundCount.ToString() + " rounds! ");
            }
            else
            {
                resultText.Text = "Uh oh! You LOST!";
            }
            settingsBtn.Enabled = true;
            statsBtn.Enabled = true;
            Update(); //better safe than sorry
        }

        private void playerInput()
        {
            while (playerChoice == null)
            {
                //hurry up and pick, user
            }
        }

        private void decideWinner()
        {
            if (playerChoice == choices[computerChoice])
            {
                resultText.Text = "Draw!"; //checks for a draw first - saves me writing out 3 more if statements
            }
            else
            { //how to shorten this logic sequence?
                if (playerChoice == "Rock" && choices[computerChoice] == "Scissors")
                {
                    resultText.Text = "You Win!";
                }
                if (playerChoice == "Paper" && choices[computerChoice] == "Scissors")
                {
                    resultText.Text = "You Lose!";
                }
                if (playerChoice == "Rock" && choices[computerChoice] == "Paper")
                {
                    resultText.Text = "You Lose!";
                }
                if (playerChoice == "Scissors" && choices[computerChoice] == "Paper")
                {
                    resultText.Text = "You Win!";
                }
                if (playerChoice == "Scissors" && choices[computerChoice] == "Rock")
                {
                    resultText.Text = "You Lose!";
                }
                if (playerChoice == "Paper" && choices[computerChoice] == "Rock")
                {
                    resultText.Text = "You Win!";
                }
            } 
        }


        //BUTTONS
        private void rockBtn_Click(object sender, EventArgs e)
        {
            playerChoice = "Rock";
        }

        private void paperBtn_Click(object sender, EventArgs e)
        {
            playerChoice = "Paper";
        }

        private void scissorsBtn_Click(object sender, EventArgs e)
        {
            playerChoice = "Scissors";
        }

        private void settingsBtn_Click(object sender, EventArgs e)
        {
            settingsForm.Show();
        }
        
    }
}
