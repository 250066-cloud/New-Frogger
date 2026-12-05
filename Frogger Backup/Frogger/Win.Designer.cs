namespace Frogger
{
    partial class Win
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.butPlayAgain = new System.Windows.Forms.Button();
            this.butSaveScore = new System.Windows.Forms.Button();
            this.butQuitGame = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // butPlayAgain
            // 
            this.butPlayAgain.Location = new System.Drawing.Point(134, 321);
            this.butPlayAgain.Name = "butPlayAgain";
            this.butPlayAgain.Size = new System.Drawing.Size(358, 50);
            this.butPlayAgain.TabIndex = 0;
            this.butPlayAgain.UseVisualStyleBackColor = true;
            this.butPlayAgain.Click += new System.EventHandler(this.butPlayAgain_Click);
            // 
            // butSaveScore
            // 
            this.butSaveScore.Location = new System.Drawing.Point(96, 407);
            this.butSaveScore.Name = "butSaveScore";
            this.butSaveScore.Size = new System.Drawing.Size(427, 50);
            this.butSaveScore.TabIndex = 1;
            this.butSaveScore.UseVisualStyleBackColor = true;
            this.butSaveScore.Click += new System.EventHandler(this.butSaveScore_Click);
            // 
            // butQuitGame
            // 
            this.butQuitGame.Location = new System.Drawing.Point(137, 494);
            this.butQuitGame.Name = "butQuitGame";
            this.butQuitGame.Size = new System.Drawing.Size(339, 50);
            this.butQuitGame.TabIndex = 2;
            this.butQuitGame.UseVisualStyleBackColor = true;
            this.butQuitGame.Click += new System.EventHandler(this.butQuitGame_Click);
            // 
            // Win
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Frogger.Properties.Resources.frogger_background__2___2_;
            this.ClientSize = new System.Drawing.Size(600, 761);
            this.Controls.Add(this.butQuitGame);
            this.Controls.Add(this.butSaveScore);
            this.Controls.Add(this.butPlayAgain);
            this.Name = "Win";
            this.Text = "Frogger (Win)";
            this.Load += new System.EventHandler(this.Win_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button butPlayAgain;
        private System.Windows.Forms.Button butSaveScore;
        private System.Windows.Forms.Button butQuitGame;
    }
}