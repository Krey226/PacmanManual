using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PacmanManual
{
    public partial class Form2 : Form
    {
        SoundPlayer menuMusic;
        public Form2()
        {
            InitializeComponent();

            // Загружаем фоновую музыку меню
            try
            {
                string path = Path.Combine(Application.StartupPath, "Sounds", "menu.wav");
                menuMusic = new SoundPlayer(path);
                menuMusic.Load();
            }
            catch
            {
                // Если файла нет, форма просто откроется без музыки
            }
        }

        // Включаем музыку, когда форма загрузилась
        private void Form2_Load(object sender, EventArgs e)
        {
            if (menuMusic != null) menuMusic.PlayLooping();
        }

        // Выключаем музыку, когда форма скрывается (чтобы не играла фоном в игре)
        private void Form2_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible == false)
            {
                if (menuMusic != null) menuMusic.Stop();
            }
            else
            {
                if (menuMusic != null) menuMusic.PlayLooping();
            }
        }

        private void picStartBtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 game = new Form1();
            game.ShowDialog();
            game.Dispose();
            this.Show();
        }

        private void picExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
