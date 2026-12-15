using MySql.Data.MySqlClient;
using Org.BouncyCastle.Cms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Transactions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace Frogger
{


    public partial class GameMenu : Form
    {

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED
                return cp;
            }
        }

        //player 
        string next = "Leave";
        int playerPosX = 0;
        int playerPosY = 0;
        int maxXRowReached = 0;
        bool hasAdvanced = false;
        int lives = 3;
        bool riding = true;
        bool underwater = false;
        int score;
        int timeLeft = 30;
        //Lilypad
        Image landedLilypadDefault, landedLilypadRed, landedLilypadBlue, landedLilypadOrange, landedLilypadDarryn;
        
        int timesHitLilypad1 = 0;
        int timesHitLilypad2 = 0;
        int timesHitLilypad3 = 0;
        int timesHitLilypad4 = 0;
        int timesHitLilypad5 = 0;
        bool hasReachedLilyPad;
        int lilyPadsReached = 0;
        Image turtleUp, turtleHalf, turtleSunk;

        //default frog skin
        Image frogDefaultUp, frogDefaultRight, frogDefaultDown, frogDefaultLeft;
        //default red skin
        Image frogRedUp, frogRedRight, frogRedDown, frogRedLeft;
        //default orange skin
        Image frogOrangeUp, frogOrangeRight, frogOrangeDown, frogOrangeLeft;
        //default blue skin
        Image frogBlueUp, frogBlueRight, frogBlueDown, frogBlueLeft;
        Image frogDarrynUp, frogDarrynRight, frogDarrynDown, frogDarrynLeft;




        //vehicles

        //ROW 1
        //vehicle 1
        int vehicle1Row1PosX = 0;
        //vehicle 2
        int vehicle2Row1PosX = 0;
        //vehicle 3
        int vehicle3Row1PosX = 0;
        //vehicle 4
        int vehicle4Row1PosX = 0;

        //ROW 2
        //vehicle 1
        int vehicle1Row2PosX = 0;
        //vehicle 2
        int vehicle2Row2PosX = 0;
        //vehicle 3
        int vehicle3Row2PosX = 0;
        //vehicle 4
        int vehicle4Row2PosX = 0;

        //ROW 3
        //vehicle 1
        int vehicle1Row3PosX = 0;
        //vehicle 2
        int vehicle2Row3PosX = 0;
        //vehicle 3
        int vehicle3Row3PosX = 0;
        //vehicle 4
        int vehicle4Row3PosX = 0;
        //ROW 4
        //vehicle 1
        int vehicle1Row4PosX = 0;
        //vehicle 2
        int vehicle2Row4PosX = 0;
        //vehicle 3
        int vehicle3Row4PosX = 0;
        //vehicle 4
        int vehicle4Row4PosX = 0;

        //ROW 5
        //vehicle 1
        int vehicle1Row5PosX = 0;
        //vehicle 2
        int vehicle2Row5PosX = 0;
        //vehicle 3
        int vehicle3Row5PosX = 0;
        //vehicle 4
        int vehicle4Row5PosX = 0;

        //Turtles

        //ROW1
        //turtle 1
        int turtle1Row1PosX = 0;
        //turtle 2
        int turtle2Row1PosX = 0;
        //turtle 3
        int turtle3Row1PosX = 0;
        //turtle 4
        int turtle4Row1PosX = 0;
        //turtle 5
        int turtle5Row1PosX = 0;
        //turtle 6
        int turtle6Row1PosX = 0;
        //turtle 7
        int turtle7Row1PosX = 0;
        //turtle 8
        int turtle8Row1PosX = 0;
        //turtle 9
        int turtle9Row1PosX = 0;

        //ROW 2 
        //Turtle 1
        int turtle1Row2PosX = 0;
        //Turtle 2
        int turtle2Row2PosX = 0;
        //Turtle 3
        int turtle3Row2PosX = 0;
        //Turtle 4
        int turtle4Row2PosX = 0;
        //Turtle 5
        int turtle5Row2PosX = 0;
        //Turtle 6
        int turtle6Row2PosX = 0;
        //Turtle 7
        int turtle7Row2PosX = 0;
        //Turtle 8
        int turtle8Row2PosX = 0;

        //Logs
        //Row 1

        //Log 1
        int log1Row1PosX = 0;
        //Log 2
        int log2Row1PosX = 0;
        //Log 3
        int log3Row1PosX = 0;

        //Row 2
        //Log 1
        int log1Row2PosX = 0;
        //Log 2
        int log2Row2PosX = 0;

        System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();

        public GameMenu()
        {



            InitializeComponent();

            // Hide the entities
            //player
            picFrog.Visible = false;

            //Logs
            picLog1Row1.Visible = false;
            picLog2Row1.Visible = false;
            picLog3Row1.Visible = false;
            picLog1Row2.Visible = false;
            picLog2Row2.Visible = false;

            //Turtles
            picTurtle1Row1.Visible = false;
            picTurtle2Row1.Visible = false;
            picTurtle3Row1.Visible = false;
            picTurtle4Row1Water.Visible = false;
            picTurtle5Row1Water.Visible = false;
            picTurtle6Row1Water.Visible = false;
            picTurtle7Row1.Visible = false;
            picTurtle8Row1.Visible = false;
            picTurtle9Row1.Visible = false;
            picTurtle1Row2.Visible = false;
            picTurtle2Row2.Visible = false;
            picTurtle3Row2.Visible = false;
            picTurtle4Row2.Visible = false;
            picTurtle5Row2.Visible = false;
            picTurtle6Row2.Visible = false;
            picTurtle7Row2.Visible = false;
            picTurtle8Row2.Visible = false;

            //
            labFiveHundred1.Visible = false;
            labFiveHundred2.Visible = false; 
            labFiveHundred3.Visible = false; 
            labFiveHundred4.Visible = false;
            labFiveHundred5.Visible = false;


            timeLeft = 30;
            timerGameTimer.Start();
            timerGameTimer.Interval = 2000;
            timerGameTimer.Tick += timerGameTimer_Tick;
            picFrog.Anchor = AnchorStyles.None;

            this.DoubleBuffered = true;

            turtleUp = new Bitmap(Properties.Resources.Turtle___Frogger_29___10_removebg_preview);
            turtleHalf = new Bitmap(Properties.Resources.Screenshot_2026_11_27_225809121_removebg_preview__1__removebg_preview);
            turtleSunk = new Bitmap(Properties.Resources.Screenshot_2026_11_27_223232_removebg_preview__1__removebg_preview);

            //default frog skin

            frogDefaultUp = new Bitmap(Properties.Resources.New_Project__3__removebg_preview13);
            frogDefaultRight = (Image)frogDefaultUp.Clone(); frogDefaultRight.RotateFlip(RotateFlipType.Rotate90FlipNone);
            frogDefaultDown = (Image)frogDefaultUp.Clone(); frogDefaultDown.RotateFlip(RotateFlipType.Rotate180FlipNone);
            frogDefaultLeft = (Image)frogDefaultUp.Clone(); frogDefaultLeft.RotateFlip(RotateFlipType.Rotate270FlipNone);

            //red frog skin

            frogRedUp = new Bitmap(Properties.Resources.red1);
            frogRedRight = (Image)frogRedUp.Clone(); frogRedRight.RotateFlip(RotateFlipType.Rotate90FlipNone);
            frogRedDown = (Image)frogRedUp.Clone(); frogRedDown.RotateFlip(RotateFlipType.Rotate180FlipNone);
            frogRedLeft = (Image)frogRedUp.Clone(); frogRedLeft.RotateFlip(RotateFlipType.Rotate270FlipNone);

            //blue frog skin

            frogBlueUp = new Bitmap(Properties.Resources.pink1);
            frogBlueRight = (Image)frogBlueUp.Clone(); frogBlueRight.RotateFlip(RotateFlipType.Rotate90FlipNone);
            frogBlueDown = (Image)frogBlueUp.Clone(); frogBlueDown.RotateFlip(RotateFlipType.Rotate180FlipNone);
            frogBlueLeft = (Image)frogBlueUp.Clone(); frogBlueLeft.RotateFlip(RotateFlipType.Rotate270FlipNone);

            //orange frog skin

            frogOrangeUp = new Bitmap(Properties.Resources.blue2);
            frogOrangeRight = (Image)frogOrangeUp.Clone(); frogOrangeRight.RotateFlip(RotateFlipType.Rotate90FlipNone);
            frogOrangeDown = (Image)frogOrangeUp.Clone(); frogOrangeDown.RotateFlip(RotateFlipType.Rotate180FlipNone);
            frogOrangeLeft = (Image)frogOrangeUp.Clone(); frogOrangeLeft.RotateFlip(RotateFlipType.Rotate270FlipNone);


            //darryn frog skin

            frogDarrynUp = new Bitmap(Properties.Resources.images__6_);
            frogDarrynRight = (Image)frogDarrynUp.Clone(); frogDarrynRight.RotateFlip(RotateFlipType.Rotate90FlipNone);
            frogDarrynDown = (Image)frogDarrynUp.Clone(); frogDarrynDown.RotateFlip(RotateFlipType.Rotate180FlipNone);
            frogDarrynLeft = (Image)frogDarrynUp.Clone(); frogDarrynLeft.RotateFlip(RotateFlipType.Rotate270FlipNone);






            landedLilypadDefault = new Bitmap(Properties.Resources.New_Project__3__removebg_preview11);
            landedLilypadRed = new Bitmap(Properties.Resources.red___Copy);
            landedLilypadBlue = new Bitmap(Properties.Resources.pink___Copy);
            landedLilypadOrange = new Bitmap(Properties.Resources.blue___Copy);
            landedLilypadDarryn = new Bitmap(Properties.Resources.images_big_6_);

            //hide lives cover up

            picLife1.Hide();
            picLife2.Hide();
            picLife3.Hide();

            setSkin();
            //game tick controlling looping events

            t.Tick += (s, e) =>
            {
                moveCar();
                moveTurtle();
                moveLog();
                isTouching();
                ride();
                fellOff();
                Drown();
                reachedLilyPad();
                setScore();
                checkHitGrass();
                checkWin();

                this.Invalidate();


                //Thread.Sleep(1);
            };
            t.Interval = 16;
            t.Start();

        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);


            // Draw Logs 
            DrawSprite(e.Graphics, picLog1Row1);
            DrawSprite(e.Graphics, picLog2Row1);
            DrawSprite(e.Graphics, picLog3Row1);
            DrawSprite(e.Graphics, picLog1Row2);
            DrawSprite(e.Graphics, picLog2Row2);

            // Draw Turtles (Bottom layer)
            DrawSprite(e.Graphics, picTurtle1Row1);
            DrawSprite(e.Graphics, picTurtle2Row1);
            DrawSprite(e.Graphics, picTurtle3Row1);

            // Only draw diving turtles when they aren't submerged
            if (!underwater)
            {
                DrawSprite(e.Graphics, picTurtle4Row1Water);
                DrawSprite(e.Graphics, picTurtle5Row1Water);
                DrawSprite(e.Graphics, picTurtle6Row1Water);
            }

            DrawSprite(e.Graphics, picTurtle7Row1);
            DrawSprite(e.Graphics, picTurtle8Row1);
            DrawSprite(e.Graphics, picTurtle9Row1);

            // Draw 2nd row of Turtles
            DrawSprite(e.Graphics, picTurtle1Row2);
            DrawSprite(e.Graphics, picTurtle2Row2);
            DrawSprite(e.Graphics, picTurtle3Row2);
            DrawSprite(e.Graphics, picTurtle4Row2);
            DrawSprite(e.Graphics, picTurtle5Row2);
            DrawSprite(e.Graphics, picTurtle6Row2);
            DrawSprite(e.Graphics, picTurtle7Row2);
            DrawSprite(e.Graphics, picTurtle8Row2);




            // 3. Draw the Frog LAST so it renders transparently over logs & turtles
            DrawSprite(e.Graphics, picFrog);
        }

        // Helper method to draw any PictureBox's image at its current hitbox position/size
        private void DrawSprite(Graphics g, PictureBox pb)
        {
            if (pb != null && pb.Image != null)
            {
                g.DrawImage(pb.Image, pb.Bounds);
            }
        }
        void setSkin()
        {
            Console.WriteLine(Skins.frogSkin);
            switch (Skins.frogSkin)
            {
                case "red":
                    picFrog.Image = frogRedUp;
                    pictureBox1.Image = frogRedUp;
                    pictureBox2.Image = frogRedUp;
                    pictureBox3.Image = frogRedUp;

                    break;
                case "blue":
                    picFrog.Image = frogBlueUp;
                    pictureBox1.Image = frogBlueUp;
                    pictureBox2.Image = frogBlueUp;
                    pictureBox3.Image = frogBlueUp;
                    break;
                case "orange":
                    picFrog.Image = frogOrangeUp;
                    pictureBox1.Image= frogOrangeUp;
                    pictureBox2.Image= frogOrangeUp;
                    pictureBox3.Image= frogOrangeUp;
                    break;
                case "darryn":
                    picFrog.Image = frogDarrynUp;
                    pictureBox1.Image = frogDarrynUp;
                    pictureBox2.Image = frogDarrynUp;
                    pictureBox3.Image = frogDarrynUp;
                    break;
                default:
                    picFrog.Image = frogDefaultUp;
                    pictureBox1.Image = frogDefaultUp;
                    pictureBox2.Image = frogDefaultUp;
                    pictureBox3.Image = frogDefaultUp;
                    break;

            }
        }
        void fellOff()
        {
            //turtles
            //row 1 

            //turtle 1
            if (picFrog.Bounds.IntersectsWith(picTurtle1Row1.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 2
            else if (picFrog.Bounds.IntersectsWith(picTurtle2Row1.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 3
            else if (picFrog.Bounds.IntersectsWith(picTurtle3Row1.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 4
            else if (picFrog.Bounds.IntersectsWith(picTurtle4Row1Water.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 5
            else if (picFrog.Bounds.IntersectsWith(picTurtle5Row1Water.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 6
            else if (picFrog.Bounds.IntersectsWith(picTurtle6Row1Water.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 7
            else if (picFrog.Bounds.IntersectsWith(picTurtle7Row1.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 8
            else if (picFrog.Bounds.IntersectsWith(picTurtle8Row1.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 9
            else if (picFrog.Bounds.IntersectsWith(picTurtle9Row1.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }

            //row 2 

            //turtle 1
            else if (picFrog.Bounds.IntersectsWith(picTurtle1Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 2
            else if (picFrog.Bounds.IntersectsWith(picTurtle2Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 3
            else if (picFrog.Bounds.IntersectsWith(picTurtle3Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 4
            else if (picFrog.Bounds.IntersectsWith(picTurtle4Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 5
            else if (picFrog.Bounds.IntersectsWith(picTurtle5Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 6
            else if (picFrog.Bounds.IntersectsWith(picTurtle6Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 7
            else if (picFrog.Bounds.IntersectsWith(picTurtle7Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }
            //turtle 8
            else if (picFrog.Bounds.IntersectsWith(picTurtle8Row2.Bounds) && picFrog.Left <= 0)
            {
                updateLives();
            }

            //Logs

            //Row1

            //Log1
            else if (picFrog.Bounds.IntersectsWith(picLog1Row1.Bounds) && picFrog.Right >= this.ClientSize.Width)
            {
                updateLives();
            }
            //Log 2
            else if (picFrog.Bounds.IntersectsWith(picLog2Row1.Bounds) && picFrog.Right >= this.ClientSize.Width)
            {
                updateLives();
            }
            //Log3
            else if (picFrog.Bounds.IntersectsWith(picLog3Row1.Bounds) && picFrog.Right >= this.ClientSize.Width)
            {
                updateLives();
            }

            // Row2

            //Log1
            else if (picFrog.Bounds.IntersectsWith(picLog1Row2.Bounds) && picFrog.Right<= 0)
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picLog2Row2.Bounds) && picFrog.Right <= 0)
            {
                updateLives();
            }
        }

        void ride()
        {
            //turles
            //row 1
            if (picFrog.Bounds.IntersectsWith(picTurtle1Row1.Bounds))
            {
                riding = true;
                picFrog.Left -= 10; ;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle2Row1.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;

            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle3Row1.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle4Row1Water.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle5Row1Water.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle6Row1Water.Bounds))
            {
                riding = true;
                picFrog.Left -= 10; ;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle7Row1.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle8Row1.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle9Row1.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }

            //row 2
            else if (picFrog.Bounds.IntersectsWith(picTurtle1Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;

            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle2Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle3Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle4Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle5Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle6Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle7Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picTurtle8Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 10;
            }

            //logs

            //row 1

            else if (picFrog.Bounds.IntersectsWith(picLog1Row1.Bounds))
            {
                riding = true;
                picFrog.Left += 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picLog2Row1.Bounds))
            {
                riding = true;
                picFrog.Left += 10;
            }
            else if (picFrog.Bounds.IntersectsWith(picLog3Row1.Bounds))
            {
                riding = true;
                picFrog.Left += 10;
            }

            //row 2
            else if (picFrog.Bounds.IntersectsWith(picLog1Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 5;
            }
            else if (picFrog.Bounds.IntersectsWith(picLog2Row2.Bounds))
            {
                riding = true;
                picFrog.Left -= 5;
            }
            else { riding = false; }


        }

        void moveCar()
        {

            //ROW 1

            //car 1
            //if (vehicle1Row1PosX >= -120)
            {
                picVehicle1Row1.Left -= 5;
                vehicle1Row1PosX -= 1;

            }
            if (vehicle1Row1PosX <= -120)
            {
                picVehicle1Row1.Left = 1136;
                vehicle1Row1PosX = 120;
            }
            //car 2

            //if (vehicle2Row1PosX >= -120)
            {
                picVehicle2Row1.Left -= 5;
                vehicle2Row1PosX -= 1;
            }
            if (vehicle2Row1PosX <= -120)
            {
                picVehicle2Row1.Left = 781;
                vehicle2Row1PosX = 120;
            }

            //car 3

            //if (vehicle3Row1PosX >= -120)
            {
                picVehicle3Row1.Left -= 5;
                vehicle3Row1PosX -= 1;
            }
            if (vehicle3Row1PosX <= -120)
            {
                picVehicle3Row1.Left = 961;
                vehicle3Row1PosX = 120;
            }

            //car 4

            //if (vehicle4Row1PosX >= -120)
            {
                picVehicle4Row1.Left -= 5;
                vehicle4Row1PosX -= 1;
            }
            if (vehicle4Row1PosX <= -120)
            {
                picVehicle4Row1.Left = 600;
                vehicle4Row1PosX = 120;
            }


            //ROW 2

            //car 1

            //if (vehicle1Row2PosX <= 120)
            {
                picVehicle1Row2.Left += 5;
                vehicle1Row2PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle1Row2PosX >= 120)
            {
                picVehicle1Row2.Left = -513;
                vehicle1Row2PosX = -120;
            }

            //car 2

            //if (vehicle2Row2PosX <= 120)
            {
                picVehicle2Row2.Left += 5;
                vehicle2Row2PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle2Row2PosX >= 120)
            {
                picVehicle2Row2.Left = -361;
                vehicle2Row2PosX = -120;
            }

            //car 3

            //if (vehicle3Row2PosX <= 120)
            {
                picVehicle3Row2.Left += 5;
                vehicle3Row2PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle3Row2PosX >= 120)
            {
                picVehicle3Row2.Left = -181;
                vehicle3Row2PosX = -120;
            }

            //car 4

            //if (vehicle4Row2PosX <= 120)
            {
                picVehicle4Row2.Left += 5;
                vehicle4Row2PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle4Row2PosX >= 120)
            {
                picVehicle4Row2.Left = 0;
                vehicle4Row2PosX = -120;
            }

            //ROW 3

            //car 1
            //if (vehicle1Row3PosX >= -120)
            {
                picVehicle1Row3.Left -= 5;
                vehicle1Row3PosX -= 1;

            }
            if (vehicle1Row3PosX <= -120)
            {
                picVehicle1Row3.Left = 1136;
                vehicle1Row3PosX = 120;
            }
            //car 2

            //if (vehicle2Row1PosX >= -120)
            {
                picVehicle2Row3.Left -= 5;
                vehicle2Row3PosX -= 1;
            }
            if (vehicle2Row3PosX <= -120)
            {
                picVehicle2Row3.Left = 781;
                vehicle2Row3PosX = 120;
            }

            //car 3

            //if (vehicle3Row1PosX >= -120)
            {
                picVehicle3Row3.Left -= 5;
                vehicle3Row3PosX -= 1; ;
            }
            if (vehicle3Row3PosX <= -120)
            {
                picVehicle3Row3.Left = 961;
                vehicle3Row3PosX = 120;
            }

            //car 4

            //if (vehicle4Row1PosX >= -120)
            {
                picVehicle4Row3.Left -= 5;
                vehicle4Row3PosX -= 1;
            }
            if (vehicle4Row3PosX <= -120)
            {
                picVehicle4Row3.Left = 600;
                vehicle4Row3PosX = 120;
            }

            //ROW 4

            //car 1

            //if (vehicle1Row4PosX <= 120)
            {
                picVehicle1Row4.Left += 5;
                vehicle1Row4PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle1Row4PosX >= 120)
            {
                picVehicle1Row4.Left = -513;
                vehicle1Row4PosX = -120;
            }

            //car 2

            //if (vehicle2Row4PosX <= 120)
            {
                picVehicle2Row4.Left += 5;
                vehicle2Row4PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle2Row4PosX >= 120)
            {
                picVehicle2Row4.Left = -361;
                vehicle2Row4PosX = -120;
            }

            //car 3

            //if (vehicle3Row4PosX <= 120)
            {
                picVehicle3Row4.Left += 5;
                vehicle3Row4PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle3Row4PosX >= 120)
            {
                picVehicle3Row4.Left = -181;
                vehicle3Row4PosX = -120;
            }

            //car 4

            //if (vehicle4Row4PosX <= 120)
            {
                picVehicle4Row4.Left += 5;
                vehicle4Row4PosX += 1;
                //Console.WriteLine("Vehicle X Pos: " + vehicle2PosX);
            }
            if (vehicle4Row4PosX >= 120)
            {
                picVehicle4Row4.Left = 0;
                vehicle4Row4PosX = -120;
            }

            //ROW 5

            //car 1
            //if (vehicle1Row5PosX >= -120)
            {
                picVehicle1Row5.Left -= 5;
                vehicle1Row5PosX -= 1;

            }
            if (vehicle1Row5PosX <= -120)
            {
                picVehicle1Row5.Left = 1136;
                vehicle1Row5PosX = 120;
            }
            //car 2

            //if (vehicle2Row5PosX >= -120)
            {
                picVehicle2Row5.Left -= 5;
                vehicle2Row5PosX -= 1;
            }
            if (vehicle2Row5PosX <= -120)
            {
                picVehicle2Row5.Left = 781;
                vehicle2Row5PosX = 120;
            }

            //car 3

            //if (vehicle3Row5PosX >= -120)
            {
                picVehicle3Row5.Left -= 5;
                vehicle3Row5PosX -= 1;
            }
            if (vehicle3Row5PosX <= -120)
            {
                picVehicle3Row5.Left = 961;
                vehicle3Row5PosX = 120;
            }

            //car 4

            //if (vehicle4Row1PosX >= -120)
            {
                picVehicle4Row5.Left -= 5;
                vehicle4Row5PosX -= 1;
            }
            if (vehicle4Row5PosX <= -120)
            {
                picVehicle4Row5.Left = 600;
                vehicle4Row5PosX = 120;
            }
        }



        void moveTurtle()
        {
            //ROW 1
            //Turle 1

            //if (turtle1Row1PosX >= -120)
            {
                picTurtle1Row1.Left -= 10;
                turtle1Row1PosX -= 2;
            }
            if (turtle1Row1PosX <= -120)
            {
                picTurtle1Row1.Left = 1136;
                turtle1Row1PosX = 120;
            }

            //Turle 2

            //if (turtle2Row1PosX >= -120)
            {
                picTurtle2Row1.Left -= 10;
                turtle2Row1PosX -= 2;
            }
            if (turtle2Row1PosX <= -120)
            {
                picTurtle2Row1.Left = 1086;
                turtle2Row1PosX = 120;
            }

            //Turle 3

            //if (turtle3Row1PosX >= -120)
            {
                picTurtle3Row1.Left -= 10;
                turtle3Row1PosX -= 2;
            }
            if (turtle3Row1PosX <= -120)
            {
                picTurtle3Row1.Left = 1036;
                turtle3Row1PosX = 120;
            }

            //Turle 4

            //if (turtle4Row1PosX >= -120)
            {
                picTurtle4Row1Water.Left -= 10;
                turtle4Row1PosX -= 2;

                //go underwater
                if (turtle4Row1PosX == -10 || turtle4Row1PosX == 50)
                {
                    picTurtle4Row1Water.Image = turtleSunk;
                }
                if (turtle4Row1PosX == -14 || turtle4Row1PosX == 46)
                {
                    picTurtle4Row1Water.Image = turtleHalf;
                }
                if (turtle4Row1PosX == -18 || turtle4Row1PosX == 42)
                {
                    underwater = true;
                    picTurtle4Row1Water.Visible = false;
                }
                if (turtle4Row1PosX == -24 || turtle4Row1PosX == 36)
                {
                    picTurtle4Row1Water.Visible = true;
                }
                if (turtle4Row1PosX == -28 || turtle4Row1PosX == 32)
                {
                    underwater = false;
                    picTurtle4Row1Water.Image = turtleSunk;
                }
                if (turtle4Row1PosX == -32 || turtle4Row1PosX == 28)
                {
                    picTurtle4Row1Water.Image = turtleUp;
                }
            }
            if (turtle4Row1PosX <= -120)
            {
                picTurtle4Row1Water.Left = 936;
                turtle4Row1PosX = 120;
            }

            //Turle 5

            //if (turtle5Row1PosX >= -120)
            {
                picTurtle5Row1Water.Left -= 10;
                turtle5Row1PosX -= 2;

                //go underwater
                if (turtle5Row1PosX == -10 || turtle5Row1PosX == 50)
                {
                    picTurtle5Row1Water.Image = turtleSunk;
                }
                if (turtle5Row1PosX == -14 || turtle5Row1PosX == 46)
                {
                    picTurtle5Row1Water.Image = turtleHalf;
                }
                if (turtle5Row1PosX == -18 || turtle5Row1PosX == 42)
                {
                    underwater = true;
                    picTurtle5Row1Water.Visible = false;
                }
                if (turtle5Row1PosX == -24 || turtle5Row1PosX == 36)
                {
                    picTurtle5Row1Water.Visible = true;
                }
                if (turtle5Row1PosX == -28 || turtle5Row1PosX == 32)
                {
                    picTurtle5Row1Water.Image = turtleSunk; ;
                    underwater = false;
                }
                if (turtle5Row1PosX == -32 || turtle5Row1PosX == 28)
                {
                    picTurtle5Row1Water.Image = turtleUp;
                }
            }
            if (turtle5Row1PosX <= -120)
            {
                picTurtle5Row1Water.Left = 886;
                turtle5Row1PosX = 120;
            }

            //Turle 6

            //if (turtle6Row1PosX >= -120)
            {
                picTurtle6Row1Water.Left -= 10;
                turtle6Row1PosX -= 2;

                //go underwater
                if (turtle6Row1PosX == -10 || turtle6Row1PosX == 50)
                {
                    picTurtle6Row1Water.Image = turtleSunk;
                }
                if (turtle6Row1PosX == -14 || turtle6Row1PosX == 46)
                {
                    picTurtle6Row1Water.Image = turtleHalf;
                }
                if (turtle6Row1PosX == -18 || turtle6Row1PosX == 42)
                {
                    underwater = true;
                    picTurtle6Row1Water.Visible = false;
                }
                if (turtle6Row1PosX == -24 || turtle6Row1PosX == 36)
                {
                    picTurtle6Row1Water.Visible = true;
                }
                if (turtle6Row1PosX == -28 || turtle6Row1PosX == 32)
                {
                    underwater = false;
                    picTurtle6Row1Water.Image = turtleSunk;
                }
                if (turtle6Row1PosX == -32 || turtle6Row1PosX == 28)
                {
                    picTurtle6Row1Water.Image = turtleUp; ;
                }
            }
            if (turtle6Row1PosX <= -120)
            {
                picTurtle6Row1Water.Left = 836;
                turtle6Row1PosX = 120;
            }

            //Turle 7

            //if (turtle7Row1PosX >= -120)
            {
                picTurtle7Row1.Left -= 10;
                turtle7Row1PosX -= 2;
            }
            if (turtle7Row1PosX <= -120)
            {
                picTurtle7Row1.Left = 736;
                turtle7Row1PosX = 120;
            }

            //Turle 8

            //if (turtle8Row1PosX >= -120)
            {
                picTurtle8Row1.Left -= 10;
                turtle8Row1PosX -= 2;
            }
            if (turtle8Row1PosX <= -120)
            {
                picTurtle8Row1.Left = 686;
                turtle8Row1PosX = 120;
            }

            //Turle 9

            //if (turtle8Row1PosX >= -120)
            {
                picTurtle9Row1.Left -= 10;
                turtle9Row1PosX -= 2;
            }
            if (turtle9Row1PosX <= -120)
            {
                picTurtle9Row1.Left = 636;
                turtle9Row1PosX = 120;
            }

            //ROW 2

            //Turle 1

            //if (turtle28Row2PosX >= -120)
            {
                picTurtle1Row2.Left -= 10;
                turtle1Row2PosX -= 2;
            }
            if (turtle1Row2PosX <= -120)
            {
                picTurtle1Row2.Left = 1136;
                turtle1Row2PosX = 120;
            }

            //Turle 2

            //if (turtle2Row2PosX >= -120)
            {
                picTurtle2Row2.Left -= 10;
                turtle2Row2PosX -= 2;
            }
            if (turtle2Row2PosX <= -120)
            {
                picTurtle2Row2.Left = 1086;
                turtle2Row2PosX = 120;
            }

            //Turle 3

            //if (turtle3Row2PosX >= -120)
            {
                picTurtle3Row2.Left -= 10;
                turtle3Row2PosX -= 2;
            }
            if (turtle3Row2PosX <= -120)
            {
                picTurtle3Row2.Left = 986;
                turtle3Row2PosX = 120;
            }
            //Turle 4

            //if (turtle4Row2PosX >= -120)
            {
                picTurtle4Row2.Left -= 10;
                turtle4Row2PosX -= 2;
            }
            if (turtle4Row2PosX <= -120)
            {
                picTurtle4Row2.Left = 936;
                turtle4Row2PosX = 120;
            }
            //Turle 5

            //if (turtle5Row2PosX >= -120)
            {
                picTurtle5Row2.Left -= 10;
                turtle5Row2PosX -= 2;
            }
            if (turtle5Row2PosX <= -120)
            {
                picTurtle5Row2.Left = 836;
                turtle5Row2PosX = 120;
            }

            //Turle 6

            //if (turtle6Row2PosX >= -120)
            {
                picTurtle6Row2.Left -= 10;
                turtle6Row2PosX -= 2;
            }
            if (turtle6Row2PosX <= -120)
            {
                picTurtle6Row2.Left = 786;
                turtle6Row2PosX = 120;
            }

            //Turle 7

            //if (turtle7Row2PosX >= -120)
            {
                picTurtle7Row2.Left -= 10;
                turtle7Row2PosX -= 2;
            }
            if (turtle7Row2PosX <= -120)
            {
                picTurtle7Row2.Left = 686;
                turtle7Row2PosX = 120;
            }

            //Turle 8

            //if (turtle8Row2PosX >= -120)
            {
                picTurtle8Row2.Left -= 10;
                turtle8Row2PosX -= 2;
            }
            if (turtle8Row2PosX <= -120)
            {
                picTurtle8Row2.Left = 636;
                turtle8Row2PosX = 120;
            }
        }

        void moveLog()
        {
            //ROW 1

            //Log 1

            //if (log1Row1PosX >= -120)
            {
                picLog1Row1.Left += 10;
                log1Row1PosX += 2;
            }
            if (log1Row1PosX >= 120)
            {
                picLog1Row1.Left = -401;
                log1Row1PosX = -120;
            }

            //Log 2

            //if (log1Row1PosX >= -120)
            {
                picLog2Row1.Left += 10;
                log2Row1PosX += 2;
            }
            if (log2Row1PosX >= 120)
            {
                picLog2Row1.Left = -201;
                log2Row1PosX = -120;
            }

            //Log 3

            //if (log3Row1PosX >= -120)
            {
                picLog3Row1.Left += 10;
                log3Row1PosX += 2;
            }
            if (log3Row1PosX >= 120)
            {
                picLog3Row1.Left = 0;
                log3Row1PosX = -120;
            }

            //ROW 2

            //Log 1
            //if (log1Row2PosX >= -120)
            {
                picLog1Row2.Left -= 5;
                log1Row2PosX -= 1;
            }
            if (log1Row2PosX <= -120)
            {
                picLog1Row2.Left = 497;
                log1Row2PosX = 120;
            }

            //Log 2
            //if (log2Row2PosX >= -120)
            {
                picLog2Row2.Left -= 5;
                log2Row2PosX -= 1;
            }
            if (log2Row2PosX <= -120)
            {
                picLog2Row2.Left = 968;
                log2Row2PosX = 120;
            }

        }

        void gameover()
        {
            timerGameTimer.Stop();
            next = "GameOverMenu";
            t.Stop();
            Close();
        }

        public string getNext()
        {
            return next;
        }

        void updateLives()
        {
            if (lives > 1)
            {

                //reset player's position
                maxXRowReached = 0;
                lives -= 1;
                resetGamePos();
                Console.Beep();

                if (lives == 2)
                {
                    picLife3.Visible = true;
                }
                else if (lives == 1)
                {
                    picLife2.Visible = true;
                    picLife3.Visible = true;
                }
            }

            else
            {
                Console.Beep();
                picLife1.Visible = true;
                picLife2.Visible = true;
                picLife3.Visible = true;

                picFrog.Left = 267;
                picFrog.Top = 603;
                playerPosX = 0;
                playerPosY = 0;
                setAimTarget(0);
                gameover();

            }

        }
        void isTouching()
        {

            riding = false;

            // row 1
            if (picFrog.Bounds.IntersectsWith(picVehicle1Row1.Bounds))
            {
                updateLives();

            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle2Row1.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle3Row1.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle4Row1.Bounds))
            {
                updateLives();
            }

            //row 2

            else if (picFrog.Bounds.IntersectsWith(picVehicle1Row2.Bounds))
            {
                updateLives();

            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle2Row2.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle3Row2.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle4Row2.Bounds))
            {
                updateLives();
            }

            //row 3

            else if (picFrog.Bounds.IntersectsWith(picVehicle1Row3.Bounds))
            {
                updateLives();

            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle2Row3.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle3Row3.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle4Row3.Bounds))
            {
                updateLives();
            }

            //row 4

            else if (picFrog.Bounds.IntersectsWith(picVehicle1Row4.Bounds))
            {
                updateLives();

            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle2Row4.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle3Row4.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle4Row4.Bounds))
            {
                updateLives();
            }

            //row 5

            else if (picFrog.Bounds.IntersectsWith(picVehicle1Row5.Bounds))
            {
                updateLives();

            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle2Row5.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle3Row5.Bounds))
            {
                updateLives();
            }
            else if (picFrog.Bounds.IntersectsWith(picVehicle4Row5.Bounds))
            {
                updateLives();
            }

        }

        void Drown()
        {
            if ((riding == false && picFrog.Bounds.IntersectsWith(panWater.Bounds)) || (riding && underwater && (picFrog.Bounds.IntersectsWith(picTurtle4Row1Water.Bounds) || picFrog.Bounds.IntersectsWith(picTurtle5Row1Water.Bounds) || picFrog.Bounds.IntersectsWith(picTurtle6Row1Water.Bounds))))
            {
                updateLives();
            }
        }
        void setScore()
        {

            if (hasAdvanced)
            {
                score += 10;
                hasAdvanced = false;
            }
            else if (hasReachedLilyPad)
            {
                score += 490;
                hasReachedLilyPad = false;
                maxXRowReached = 0;
            }
            score_label.Text = "Score   " + score;
        }

        void reachedLilyPad()
        {
            Console.WriteLine(lilyPadsReached);
            if (picFrog.Bounds.IntersectsWith(picLilyPad1.Bounds))
            {
                if (timesHitLilypad1 >= 1)
                {
                    lilyPadsReached -= 1;
                    updateLives();
                    score -= 500;
                }
                timesHitLilypad1 += 1;
                hasReachedLilyPad = true;
                resetGamePos();

                //show 500 label for a second
                labFiveHundred1.Visible = true;
                var hide = new System.Windows.Forms.Timer { Interval = 500 };
                hide.Tick += (s, e) => { labFiveHundred1.Visible = false; hide.Stop(); hide.Dispose(); };
                hide.Start();

                switch (Skins.frogSkin)
                {
                    case "red":
                        picLilyPad1.Image = landedLilypadRed;
                        break;
                    case "blue":
                        picLilyPad1.Image = landedLilypadBlue;
                        break;
                    case "orange":
                        picLilyPad1.Image = landedLilypadOrange;
                        break;
                    case "darryn":
                        picLilyPad1.Image = landedLilypadDarryn;
                        break;
                    default:
                        picLilyPad1.Image = landedLilypadDefault;
                        break;
                }
                
                hasAdvanced = false;
                lilyPadsReached += 1;
            }
            else if (picFrog.Bounds.IntersectsWith(picLilyPad2.Bounds))
            {
                if (timesHitLilypad2 >= 1)
                {
                    lilyPadsReached -= 1;
                    updateLives();
                    score -= 500;
                }
                
                timesHitLilypad2 += 1;
                
                hasReachedLilyPad = true;
                
                resetGamePos();

                //show 500 label for a second
                labFiveHundred2.Visible = true;
                var hide = new System.Windows.Forms.Timer { Interval = 500 };
                hide.Tick += (s, e) => { labFiveHundred2.Visible = false; hide.Stop(); hide.Dispose(); };
                hide.Start();

                switch (Skins.frogSkin)
                {
                    case "red":
                        picLilyPad2.Image = landedLilypadRed;
                        break;
                    case "blue":
                        picLilyPad2.Image = landedLilypadBlue;
                        break;
                    case "orange":
                        picLilyPad2.Image = landedLilypadOrange;
                        break;
                    case "darryn":
                        picLilyPad2.Image = landedLilypadDarryn;
                        break;
                    default:
                        picLilyPad2.Image = landedLilypadDefault;
                        break;
                }
                hasAdvanced = false;
                lilyPadsReached += 1;
            }
            else if (picFrog.Bounds.IntersectsWith(picLilyPad3.Bounds))
            {
                if (timesHitLilypad3 >= 1)
                {
                    lilyPadsReached -= 1;
                    updateLives();
                    score -= 500;
                }
                timesHitLilypad3 += 1;
                hasReachedLilyPad = true;
                

                resetGamePos();

                //show 500 label for a second
                labFiveHundred3.Visible = true;
                var hide = new System.Windows.Forms.Timer { Interval = 500 };
                hide.Tick += (s, e) => { labFiveHundred3.Visible = false; hide.Stop(); hide.Dispose(); };
                hide.Start();

                switch (Skins.frogSkin)
                {
                    case "red":
                        picLilyPad3.Image = landedLilypadRed;
                        break;
                    case "blue":
                        picLilyPad3.Image = landedLilypadBlue;
                        break;
                    case "orange":
                        picLilyPad3.Image = landedLilypadOrange;
                        break;
                    case "darryn":
                        picLilyPad3.Image = landedLilypadDarryn;
                        break;
                    default:
                        picLilyPad3.Image = landedLilypadDefault;
                        break;
                }
                hasAdvanced = false;
                lilyPadsReached += 1;
                
            }
            else if (picFrog.Bounds.IntersectsWith(picLilyPad4.Bounds))
            {
                if (timesHitLilypad4 >= 1)
                {
                    lilyPadsReached -= 1;
                    updateLives();
                    score -= 500;
                }
                labFiveHundred4.Visible = true;
                timesHitLilypad4 += 1;
                hasReachedLilyPad = true;

                //show 500 label for a second
                
                labFiveHundred4.Visible = true;
                var hide = new System.Windows.Forms.Timer { Interval = 500 };
                hide.Tick += (s, e) => { labFiveHundred4.Visible = false; hide.Stop(); hide.Dispose(); };
                hide.Start();


                resetGamePos();
                switch (Skins.frogSkin)
                {
                    case "red":
                        picLilyPad4.Image = landedLilypadRed;
                        break;
                    case "blue":
                        picLilyPad4.Image = landedLilypadBlue;
                        break;
                    case "orange":
                        picLilyPad4.Image = landedLilypadOrange;
                        break;
                    case "darryn":
                        picLilyPad4.Image = landedLilypadDarryn;
                        break;
                    default:
                        picLilyPad4.Image = landedLilypadDefault;
                        break;
                }
                hasAdvanced = false;
                lilyPadsReached += 1;
                
            }
            else if (picFrog.Bounds.IntersectsWith(picLilyPad5.Bounds))
            {
                if (timesHitLilypad5 >= 1)
                {
                    lilyPadsReached -= 1;
                    updateLives();
                    score -= 500;
                }
                labFiveHundred5.Visible = true; 
                timesHitLilypad5 += 1;
                hasReachedLilyPad = true;
                
                
                resetGamePos();

                //show 500 label for a second
                labFiveHundred5.Visible = true;
                var hide = new System.Windows.Forms.Timer { Interval = 500 };
                hide.Tick += (s, e) => { labFiveHundred5.Visible = false; hide.Stop(); hide.Dispose(); };
                hide.Start();

                switch (Skins.frogSkin)
                {
                    case "red":
                        picLilyPad5.Image = landedLilypadRed;
                        break;
                    case "blue":
                        picLilyPad5.Image = landedLilypadBlue;
                        break;
                    case "orange":
                        picLilyPad5.Image = landedLilypadOrange;
                        break;
                    case "darryn":
                        picLilyPad5.Image = landedLilypadDarryn;
                        break;
                    default:
                        picLilyPad5.Image = landedLilypadDefault;
                        break;
                }
                hasAdvanced = false;
                lilyPadsReached += 1;
                
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void labFiveHundred4_Click(object sender, EventArgs e)
        {

        }

        private void picLife3_Click(object sender, EventArgs e)
        {

        }

        private void labFiveHundred5_Click(object sender, EventArgs e)
        {

        }

        private void labFiveHundred2_Click(object sender, EventArgs e)
        {

        }

        private void labFiveHundred1_Click(object sender, EventArgs e)
        {

        }

        void checkWin()
        {
            if (lilyPadsReached == 5)
            {
                Win();
            }
        }

        void Win()
        {
            timerGameTimer.Stop();
            next = "WinMenu";
            t.Stop();
            Close();
        }
        void checkHitGrass()
        {
            if (playerPosY == 11 && hasReachedLilyPad == false)
            {
                updateLives();
            }
        }
        void resetGamePos()
        {
            

            //reset timer
            timeLeft = 30;
            probarTimer.Value = timeLeft;


            //labFiveHundred1.Visible = false;

            ////reset player's position
            picFrog.Left = 308;
            picFrog.Top = 653;
            playerPosX = 0;
            playerPosY = 0;
            setAimTarget(0);


            //reset row 1 vehicle's position
            picVehicle1Row1.Left = 535;
            vehicle1Row1PosX = 0;

            picVehicle2Row1.Left = 354;
            vehicle2Row1PosX = 0;

            picVehicle3Row1.Left = 174;
            vehicle3Row1PosX = 0;

            picVehicle4Row1.Left = 12;
            vehicle4Row1PosX = 0;

            //reset row 2 vehicle's position
            picVehicle1Row2.Left = 12;
            vehicle1Row2PosX = 0;

            picVehicle2Row2.Left = 174;
            vehicle2Row2PosX = 0;

            picVehicle3Row2.Left = 354;
            vehicle3Row2PosX = 0;

            picVehicle4Row2.Left = 535;
            vehicle4Row2PosX = 0;

            //reset row 3 vehicle's position
            picVehicle1Row3.Left = 535;
            vehicle1Row3PosX = 0;

            picVehicle2Row3.Left = 354;
            vehicle2Row3PosX = 0;

            picVehicle3Row3.Left = 174;
            vehicle3Row3PosX = 0;

            picVehicle4Row3.Left = 12;
            vehicle4Row3PosX = 0;

            //reset row 4 vehicle's position
            picVehicle1Row4.Left = 12;
            vehicle1Row4PosX = 0;

            picVehicle2Row4.Left = 174;
            vehicle2Row4PosX = 0;

            picVehicle3Row4.Left = 354;
            vehicle3Row4PosX = 0;

            picVehicle4Row4.Left = 535;
            vehicle4Row4PosX = 0;

            //reset row 5 vehicle's position
            picVehicle1Row5.Left = 535;
            vehicle1Row5PosX = 0;

            picVehicle2Row5.Left = 354;
            vehicle2Row5PosX = 0;

            picVehicle3Row5.Left = 174;
            vehicle3Row5PosX = 0;

            picVehicle4Row5.Left = 12;
            vehicle4Row5PosX = 0;

            //reset row 1 turtle's position
            picTurtle1Row1.Left = 535;
            turtle1Row1PosX = 0;

            picTurtle2Row1.Left = 484;
            turtle2Row1PosX = 0;

            picTurtle3Row1.Left = 433;
            turtle3Row1PosX = 0;

            picTurtle4Row1Water.Left = 335;
            turtle4Row1PosX = 0;

            picTurtle5Row1Water.Left = 284;
            turtle5Row1PosX = 0;

            picTurtle6Row1Water.Left = 233;
            turtle6Row1PosX = 0;

            picTurtle7Row1.Left = 134;
            turtle7Row1PosX = 0;

            picTurtle8Row1.Left = 83;
            turtle8Row1PosX = 0;

            picTurtle9Row1.Left = 32;
            turtle9Row1PosX = 0;

            //reset row 2 turtle's position
            picTurtle1Row2.Left = 534;
            turtle1Row2PosX = 0;

            picTurtle2Row2.Left = 483;
            turtle2Row2PosX = 0;

            picTurtle3Row2.Left = 384;
            turtle3Row2PosX = 0;

            picTurtle4Row2.Left = 333;
            turtle4Row2PosX = 0;

            picTurtle5Row2.Left = 233;
            turtle5Row2PosX = 0;

            picTurtle6Row2.Left = 182;
            turtle6Row2PosX = 0;

            picTurtle7Row2.Left = 83;
            turtle7Row2PosX = 0;

            picTurtle8Row2.Left = 32;
            turtle8Row2PosX = 0;
        }

        void setAimTarget(int direction)
        {
            switch (Skins.frogSkin)
            {
                case "red":
                    switch (direction)
                    {
                        case 90: picFrog.Image = frogRedRight; break;
                        case 180: picFrog.Image = frogRedDown; break;
                        case 270: picFrog.Image = frogRedLeft; break;
                        default: picFrog.Image = frogRedUp; break;
                    }
                    break;
                case "blue":
                    switch (direction)
                    {
                        case 90: picFrog.Image = frogBlueRight; break;
                        case 180: picFrog.Image = frogBlueDown; break;
                        case 270: picFrog.Image = frogBlueLeft; break;
                        default: picFrog.Image = frogBlueUp; break;
                    }
                    break;
                case "orange":
                    switch (direction)
                    {
                        case 90: picFrog.Image = frogOrangeRight; break;
                        case 180: picFrog.Image = frogOrangeDown; break;
                        case 270: picFrog.Image = frogOrangeLeft; break;
                        default: picFrog.Image = frogOrangeUp; break;
                    }
                    break;
                case "darryn":
                    switch (direction)
                    {
                        case 90: picFrog.Image = frogDarrynRight; break;
                        case 180: picFrog.Image = frogDarrynDown; break;
                        case 270: picFrog.Image = frogDarrynLeft; break;
                        default: picFrog.Image = frogDarrynUp; break;
                    }
                    break;
                default:
                    switch (direction)
                    {
                        case 90: picFrog.Image = frogDefaultRight; break;
                        case 180: picFrog.Image = frogDefaultDown; break;
                        case 270: picFrog.Image = frogDefaultLeft; break;
                        default: picFrog.Image = frogDefaultUp; break;
                    }
                    break;
            }
        
        }

        
        private void onKeyPress(object sender, KeyEventArgs e)
        {
            //player movement

            switch (e.KeyCode)
            {
                case Keys.W:
                    if (playerPosY == 10)
                    {
                        picFrog.Top -= 50;
                        playerPosY += 1;
                        setAimTarget(0);
                    }
                    else if (playerPosY >= 7)
                    {
                        picFrog.Top -= 70;
                        playerPosY += 1;
                        setAimTarget(0);
                    }
                    else
                    {
                        picFrog.Top -= 50;
                        playerPosY += 1;
                        setAimTarget(0);
                    }
                    break;

                case Keys.Up:
                    if (playerPosY == 10)
                    {
                        picFrog.Top -= 50;
                        playerPosY += 1;
                        setAimTarget(0);
                    }
                    else if (playerPosY >= 7)
                    {
                        picFrog.Top -= 70;
                        playerPosY += 1;
                        setAimTarget(0);
                    }
                    else
                    {
                        picFrog.Top -= 50;
                        playerPosY += 1;
                        setAimTarget(0);
                    }
                    break;

                //move down
                case Keys.S:
                    if (playerPosY > 7)
                    {
                        picFrog.Top += 70;
                        playerPosY -= 1;
                        hasAdvanced = false;
                        setAimTarget(180);
                    }
                    else if (playerPosY > 0)
                    {
                        picFrog.Top += 50;
                        playerPosY -= 1;
                        hasAdvanced = false;
                        setAimTarget(180);
                    }

                    break;

                case Keys.Down:
                    if (playerPosY > 7)
                    {
                        picFrog.Top += 70;
                        playerPosY -= 1;
                        hasAdvanced = false;
                        setAimTarget(180);
                    }
                    else if (playerPosY > 0)
                    {
                        picFrog.Top += 50;
                        playerPosY -= 1;
                        hasAdvanced = false;
                        setAimTarget(180);
                    }
                    break;
                //move right
                case Keys.D:
                    if (picFrog.Right <= this.ClientSize.Width)
                    {
                        picFrog.Left += picFrog.Width;
                        playerPosX += 1;
                        setAimTarget(90);
                    }
                    break;


                case Keys.Right:
                    if (picFrog.Right <= this.ClientSize.Width)
                    {
                        picFrog.Left += picFrog.Width;
                        playerPosX += 1;
                        setAimTarget(90);
                    }
                    break;

                //move left
                case Keys.A:
                    if (picFrog.Left >= 0)
                    {
                        picFrog.Left -= picFrog.Width;
                        playerPosX -= 1;
                        setAimTarget(270);
                    }
                    break;

                case Keys.Left:
                    if (picFrog.Left >= 0)
                    {
                        picFrog.Left -= picFrog.Width;
                        playerPosX -= 1;
                        setAimTarget(270);
                    }
                    break;
            }

            //setting the  max row reached

            if (playerPosY > maxXRowReached)
            {
                hasAdvanced = true;
                maxXRowReached = playerPosY;
            }
            //setting the score

            setScore();
            //Console.WriteLine("X: " + playerPosX + "\nY: " + playerPosY + "\nMax: " + maxXRowReached + "\nadvanced: " + hasAdvanced + "\nscore: " + maxXRowReached * 10);

        }

        private void picLife2_Click(object sender, EventArgs e)
        {

        }

        private void picTurtle1Row2_Click(object sender, EventArgs e)
        {

        }

        private void timerGameTimer_Tick(object sender, EventArgs e)
        {

            timeLeft--;
            probarTimer.Value = timeLeft;
            if (timeLeft <= 0)
            {
                timeLeft = 30;
                updateLives();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void picFrog_Click(object sender, EventArgs e)
        {

        }

        private void picLog1Row2_Click(object sender, EventArgs e)
        {

        }

        private void picLog2Row2_Click(object sender, EventArgs e)
        {

        }
    }
}