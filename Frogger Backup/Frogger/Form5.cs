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

    public partial class skinSelect : Form
    {
        private string next = "Leave";
        public skinSelect()
        {
            InitializeComponent();

            butDefault.FlatStyle = FlatStyle.Flat;
            butDefault.FlatAppearance.BorderSize = 0;
            butDefault.BackColor = Color.Transparent;
            butDefault.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butDefault.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butRed.FlatStyle = FlatStyle.Flat;
            butRed.FlatAppearance.BorderSize = 0;
            butRed.BackColor = Color.Transparent;
            butRed.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butRed.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butBlue.FlatStyle = FlatStyle.Flat;
            butBlue.FlatAppearance.BorderSize = 0;
            butBlue.BackColor = Color.Transparent;
            butBlue.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butBlue.FlatAppearance.MouseDownBackColor = Color.Transparent;

            butOrange.FlatStyle = FlatStyle.Flat;
            butOrange.FlatAppearance.BorderSize = 0;
            butOrange.BackColor = Color.Transparent;
            butOrange.FlatAppearance.MouseOverBackColor = Color.Transparent;
            butOrange.FlatAppearance.MouseDownBackColor = Color.Transparent;

        }
        public string getNext()
        {
            return next;
        }

        private void butRed_Click(object sender, EventArgs e)
        {
            next = "Game";
            Skins.frogSkin = "red";
            Close();
        }

        private void butDefault_Click(object sender, EventArgs e)
        {
            next = "Game";
            Skins.frogSkin = "default";
            Close();
        }

        private void butBlue_Click(object sender, EventArgs e)
        {
            next = "Game";
            Skins.frogSkin = "blue";
            Close();
        }

        private void butOrange_Click(object sender, EventArgs e)
        {
            next = "Game";
            Skins.frogSkin = "orange";
            Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            next = "Game";
            Skins.frogSkin = "darryn";
            Close();
        }

        private void skinSelect_Load(object sender, EventArgs e)
        {

        }
    }
}




