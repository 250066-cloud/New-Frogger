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
    public partial class MainMenu : Form
    {
        private string next = "Leave";
        public MainMenu()
        {
            InitializeComponent();

            butPlay.FlatStyle = FlatStyle.Flat;
            butPlay.FlatAppearance.BorderSize = 0;
            butPlay.BackColor = Color.Transparent;
            butPlay.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butPlay.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butLeaderboard.FlatStyle = FlatStyle.Flat;
            butLeaderboard.FlatAppearance.BorderSize = 0;
            butLeaderboard.BackColor = Color.Transparent;
            butLeaderboard.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butLeaderboard.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butChooseSkin.FlatStyle = FlatStyle.Flat;
            butChooseSkin.FlatAppearance.BorderSize = 0;
            butChooseSkin.BackColor = Color.Transparent;
            butChooseSkin.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butChooseSkin.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butExit.FlatStyle = FlatStyle.Flat;
            butExit.FlatAppearance.BorderSize = 0;
            butExit.BackColor = Color.Transparent;
            butExit.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butExit.FlatAppearance.MouseDownBackColor = Color.Transparent;
        }
        public string getNext()
        {
            return next;
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {

        }

        private void butPlay_Click(object sender, EventArgs e)
        {
            next = "Game";
            Skins.frogSkin = "default";
            Close();
        }

        private void butChooseSkin_Click(object sender, EventArgs e)
        {
            next = "SkinSelectMenu";
            Close();
        }

        private void butExit_Click(object sender, EventArgs e)
        {
            next = "Leave";
            Close();
            
        }

        private void butLeaderboard_Click(object sender, EventArgs e)
        {
            next = "leaderboard";
            Close();
        }
    }
}
