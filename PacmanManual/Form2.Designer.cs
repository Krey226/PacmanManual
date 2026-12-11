namespace PacmanManual
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.picStartBtn = new System.Windows.Forms.PictureBox();
            this.picExitBtn = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picStartBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picExitBtn)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // picStartBtn
            // 
            this.picStartBtn.BackColor = System.Drawing.Color.Transparent;
            this.picStartBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picStartBtn.Image = global::PacmanManual.Properties.Resources.Press_start;
            this.picStartBtn.Location = new System.Drawing.Point(105, 301);
            this.picStartBtn.Name = "picStartBtn";
            this.picStartBtn.Size = new System.Drawing.Size(332, 105);
            this.picStartBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picStartBtn.TabIndex = 3;
            this.picStartBtn.TabStop = false;
            this.picStartBtn.Click += new System.EventHandler(this.picStartBtn_Click);
            // 
            // picExitBtn
            // 
            this.picExitBtn.BackColor = System.Drawing.Color.Transparent;
            this.picExitBtn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picExitBtn.Image = ((System.Drawing.Image)(resources.GetObject("picExitBtn.Image")));
            this.picExitBtn.Location = new System.Drawing.Point(141, 426);
            this.picExitBtn.Name = "picExitBtn";
            this.picExitBtn.Size = new System.Drawing.Size(261, 74);
            this.picExitBtn.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picExitBtn.TabIndex = 4;
            this.picExitBtn.TabStop = false;
            this.picExitBtn.Click += new System.EventHandler(this.picExitBtn_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(70, 18);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(403, 317);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(544, 573);
            this.Controls.Add(this.picExitBtn);
            this.Controls.Add(this.picStartBtn);
            this.Controls.Add(this.pictureBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pac-Man";
            ((System.ComponentModel.ISupportInitialize)(this.picStartBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picExitBtn)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.PictureBox picStartBtn;
        private System.Windows.Forms.PictureBox picExitBtn;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}