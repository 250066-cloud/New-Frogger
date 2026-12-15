using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Frogger
{
    public partial class Frogger_Leaderboard : Form
    {
        private string next = "Leave";


        public Frogger_Leaderboard()
        {
            InitializeComponent();

            butPlay.FlatStyle = FlatStyle.Flat;
            butPlay.FlatAppearance.BorderSize = 0;
            butPlay.BackColor = Color.Transparent;
            butPlay.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butPlay.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }
        public string getNext()
        {
            return next;
        }
        private void Frogger_Leaderboard_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            next = "MainMenu";
            Close();
        }
    }
}
