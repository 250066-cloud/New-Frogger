namespace Frogger
{
    partial class Frogger_Leaderboard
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
            this.SuspendLayout();
            // 
            // butPlay
            // 
            this.butPlay.Location = new System.Drawing.Point(221, 136);
            this.butPlay.Name = "butPlay";
            this.butPlay.Size = new System.Drawing.Size(145, 43);
            this.butPlay.TabIndex = 0;
            this.butPlay.UseVisualStyleBackColor = true;
            this.butPlay.Click += new System.EventHandler(this.button1_Click);
            // 
            // Frogger_Leaderboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Frogger.Properties.Resources.New_Project__1_5;
            this.ClientSize = new System.Drawing.Size(600, 761);
            this.Controls.Add(this.butPlay);
            this.Name = "Frogger_Leaderboard";
            this.Text = "Form6";
            this.Load += new System.EventHandler(this.Frogger_Leaderboard_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button butPlay;
    }
}