namespace Frogger
{
    partial class skinSelect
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
            this.butDefault = new System.Windows.Forms.Button();
            this.butRed = new System.Windows.Forms.Button();
            this.butBlue = new System.Windows.Forms.Button();
            this.butOrange = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // butDefault
            // 
            this.butDefault.Location = new System.Drawing.Point(185, 256);
            this.butDefault.Name = "butDefault";
            this.butDefault.Size = new System.Drawing.Size(300, 52);
            this.butDefault.TabIndex = 0;
            this.butDefault.UseVisualStyleBackColor = true;
            this.butDefault.Click += new System.EventHandler(this.butDefault_Click);
            // 
            // butRed
            // 
            this.butRed.Location = new System.Drawing.Point(185, 389);
            this.butRed.Name = "butRed";
            this.butRed.Size = new System.Drawing.Size(155, 52);
            this.butRed.TabIndex = 1;
            this.butRed.UseVisualStyleBackColor = true;
            this.butRed.Click += new System.EventHandler(this.butRed_Click);
            // 
            // butBlue
            // 
            this.butBlue.Location = new System.Drawing.Point(175, 518);
            this.butBlue.Name = "butBlue";
            this.butBlue.Size = new System.Drawing.Size(181, 52);
            this.butBlue.TabIndex = 2;
            this.butBlue.UseVisualStyleBackColor = true;
            this.butBlue.Click += new System.EventHandler(this.butBlue_Click);
            // 
            // butOrange
            // 
            this.butOrange.Location = new System.Drawing.Point(175, 652);
            this.butOrange.Name = "butOrange";
            this.butOrange.Size = new System.Drawing.Size(275, 52);
            this.butOrange.TabIndex = 3;
            this.butOrange.UseVisualStyleBackColor = true;
            this.butOrange.Click += new System.EventHandler(this.butOrange_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Frogger.Properties.Resources.images_big_6_;
            this.pictureBox1.Location = new System.Drawing.Point(487, 391);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(50, 50);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // skinSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Frogger.Properties.Resources.frogger_background__2___4_;
            this.ClientSize = new System.Drawing.Size(600, 761);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.butOrange);
            this.Controls.Add(this.butBlue);
            this.Controls.Add(this.butRed);
            this.Controls.Add(this.butDefault);
            this.Name = "skinSelect";
            this.Text = "Frogger (Skin Select)";
            this.Load += new System.EventHandler(this.skinSelect_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button butDefault;
        private System.Windows.Forms.Button butRed;
        private System.Windows.Forms.Button butBlue;
        private System.Windows.Forms.Button butOrange;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}