namespace Frogger
{
    partial class MainMenu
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
            this.butPlay = new System.Windows.Forms.Button();
            this.butChooseSkin = new System.Windows.Forms.Button();
            this.butLeaderboard = new System.Windows.Forms.Button();
            this.butExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // butPlay
            // 
            this.butPlay.Location = new System.Drawing.Point(209, 281);
            this.butPlay.Name = "butPlay";
            this.butPlay.Size = new System.Drawing.Size(195, 57);
            this.butPlay.TabIndex = 0;
            this.butPlay.UseVisualStyleBackColor = true;
            this.butPlay.Click += new System.EventHandler(this.butPlay_Click);
            // 
            // butChooseSkin
            // 
            this.butChooseSkin.Location = new System.Drawing.Point(47, 372);
            this.butChooseSkin.Name = "butChooseSkin";
            this.butChooseSkin.Size = new System.Drawing.Size(522, 57);
            this.butChooseSkin.TabIndex = 1;
            this.butChooseSkin.UseVisualStyleBackColor = true;
            this.butChooseSkin.Click += new System.EventHandler(this.butChooseSkin_Click);
            // 
            // butLeaderboard
            // 
            this.butLeaderboard.Location = new System.Drawing.Point(58, 473);
            this.butLeaderboard.Name = "butLeaderboard";
            this.butLeaderboard.Size = new System.Drawing.Size(496, 57);
            this.butLeaderboard.TabIndex = 2;
            this.butLeaderboard.UseVisualStyleBackColor = true;
            this.butLeaderboard.Click += new System.EventHandler(this.butLeaderboard_Click);
            // 
            // butExit
            // 
            this.butExit.Location = new System.Drawing.Point(225, 561);
            this.butExit.Name = "butExit";
            this.butExit.Size = new System.Drawing.Size(164, 57);
            this.butExit.TabIndex = 3;
            this.butExit.UseVisualStyleBackColor = true;
            this.butExit.Click += new System.EventHandler(this.butExit_Click);
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Frogger.Properties.Resources.frogger_background__2___3_;
            this.ClientSize = new System.Drawing.Size(600, 761);
            this.Controls.Add(this.butExit);
            this.Controls.Add(this.butLeaderboard);
            this.Controls.Add(this.butChooseSkin);
            this.Controls.Add(this.butPlay);
            this.Name = "MainMenu";
            this.Text = "Frogger (MainMenu)";
            this.Load += new System.EventHandler(this.MainMenu_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button butPlay;
        private System.Windows.Forms.Button butChooseSkin;
        private System.Windows.Forms.Button butLeaderboard;
        private System.Windows.Forms.Button butExit;
    }
}