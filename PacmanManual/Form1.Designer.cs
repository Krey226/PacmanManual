namespace PacmanManual
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.labelScore = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.ghost1 = new System.Windows.Forms.PictureBox();
            this.ghost2 = new System.Windows.Forms.PictureBox();
            this.ghost4 = new System.Windows.Forms.PictureBox();
            this.ghost3 = new System.Windows.Forms.PictureBox();
            this.pictureBoxMaze = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ghost1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ghost2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ghost4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ghost3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMaze)).BeginInit();
            this.SuspendLayout();
            // 
            // labelScore
            // 
            this.labelScore.AutoSize = true;
            this.labelScore.BackColor = System.Drawing.Color.Black;
            this.labelScore.Font = new System.Drawing.Font("MS PGothic", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelScore.ForeColor = System.Drawing.Color.Lavender;
            this.labelScore.Location = new System.Drawing.Point(5, 5);
            this.labelScore.Name = "labelScore";
            this.labelScore.Size = new System.Drawing.Size(86, 20);
            this.labelScore.TabIndex = 6;
            this.labelScore.Text = "Score: 0";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 120;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ghost1
            // 
            this.ghost1.BackColor = System.Drawing.Color.Transparent;
            this.ghost1.Image = global::PacmanManual.Properties.Resources.inky;
            this.ghost1.Location = new System.Drawing.Point(346, 274);
            this.ghost1.Name = "ghost1";
            this.ghost1.Size = new System.Drawing.Size(20, 20);
            this.ghost1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ghost1.TabIndex = 5;
            this.ghost1.TabStop = false;
            // 
            // ghost2
            // 
            this.ghost2.BackColor = System.Drawing.Color.Transparent;
            this.ghost2.Image = global::PacmanManual.Properties.Resources.pinky;
            this.ghost2.Location = new System.Drawing.Point(279, 274);
            this.ghost2.Name = "ghost2";
            this.ghost2.Size = new System.Drawing.Size(20, 20);
            this.ghost2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ghost2.TabIndex = 4;
            this.ghost2.TabStop = false;
            // 
            // ghost4
            // 
            this.ghost4.BackColor = System.Drawing.Color.Transparent;
            this.ghost4.Image = global::PacmanManual.Properties.Resources.clyde;
            this.ghost4.Location = new System.Drawing.Point(196, 274);
            this.ghost4.Name = "ghost4";
            this.ghost4.Size = new System.Drawing.Size(20, 20);
            this.ghost4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ghost4.TabIndex = 3;
            this.ghost4.TabStop = false;
            // 
            // ghost3
            // 
            this.ghost3.BackColor = System.Drawing.Color.Transparent;
            this.ghost3.Image = global::PacmanManual.Properties.Resources.blinky;
            this.ghost3.Location = new System.Drawing.Point(138, 274);
            this.ghost3.Name = "ghost3";
            this.ghost3.Size = new System.Drawing.Size(20, 20);
            this.ghost3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ghost3.TabIndex = 2;
            this.ghost3.TabStop = false;
            // 
            // pictureBoxMaze
            // 
            this.pictureBoxMaze.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxMaze.Location = new System.Drawing.Point(-5, 44);
            this.pictureBoxMaze.Name = "pictureBoxMaze";
            this.pictureBoxMaze.Size = new System.Drawing.Size(896, 992);
            this.pictureBoxMaze.TabIndex = 0;
            this.pictureBoxMaze.TabStop = false;
            this.pictureBoxMaze.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBoxMaze_Paint);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(880, 881);
            this.Controls.Add(this.labelScore);
            this.Controls.Add(this.ghost1);
            this.Controls.Add(this.ghost2);
            this.Controls.Add(this.ghost4);
            this.Controls.Add(this.ghost3);
            this.Controls.Add(this.pictureBoxMaze);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pac-Man";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form1_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.ghost1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ghost2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ghost4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ghost3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMaze)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxMaze;
        private System.Windows.Forms.PictureBox ghost3;
        private System.Windows.Forms.PictureBox ghost4;
        private System.Windows.Forms.PictureBox ghost2;
        private System.Windows.Forms.PictureBox ghost1;
        private System.Windows.Forms.Label labelScore;
        private System.Windows.Forms.Timer timer1;
    }
}

