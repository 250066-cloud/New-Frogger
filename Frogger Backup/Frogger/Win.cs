using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace Frogger
{
    public partial class Win : Form
    {
        private string next = "Leave";
        public Win()
        {
            InitializeComponent();

            butPlayAgain.FlatStyle = FlatStyle.Flat;
            butPlayAgain.FlatAppearance.BorderSize = 0;
            butPlayAgain.BackColor = Color.Transparent;
            butPlayAgain.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butPlayAgain.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butQuitGame.FlatStyle = FlatStyle.Flat;
            butQuitGame.FlatAppearance.BorderSize = 0;
            butQuitGame.BackColor = Color.Transparent;
            butQuitGame.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butQuitGame.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butSaveScore.FlatStyle = FlatStyle.Flat;
            butSaveScore.FlatAppearance.BorderSize = 0;
            butSaveScore.BackColor = Color.Transparent;
            butSaveScore.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butSaveScore.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }

        private void Win_Load(object sender, EventArgs e)
        {

        }
        public string getNext()
        {
            return next;
        }
        private void butPlayAgain_Click(object sender, EventArgs e)
        {
            next = "MainMenu";
            Close();
        }

        private void butQuitGame_Click(object sender, EventArgs e)
        {
            next = "Leave";
            Close();
        }

        private void butSaveScore_Click(object sender, EventArgs e)
        {

        }
    }
}
