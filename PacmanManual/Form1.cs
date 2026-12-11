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
    public partial class Form1 : Form
    {
        const int OFFSET = 44; // Сдвиг вниз под панель счета

        GameMap map = new GameMap();
        Ghost g1, g2, g3, g4;

        int level = 0;
        int score = 0;

        int pr = 22, pc = 13;
        int pacDir = 4;

        // Звуки
        SoundPlayer eatSound, deathSound;

        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            try
            {
                eatSound = new SoundPlayer(Path.Combine(Application.StartupPath, "Sounds", "eat.wav"));
                deathSound = new SoundPlayer(Path.Combine(Application.StartupPath, "Sounds", "death.wav"));
            }
            catch { }

            // Инициализация призраков
            g1 = new Ghost(0, 14, 12, ghost1);
            g2 = new Ghost(1, 14, 15, ghost2);
            g3 = new Ghost(2, 15, 12, ghost3);
            g4 = new Ghost(3, 15, 15, ghost4);

            timer1.Interval = 120; // Скорость игры
            LoadLevel(0);
        }

        void LoadLevel(int n)
        {
            level = n;
            map.Load(n);

            pr = 22; pc = 13; pacDir = 4;

            g1.Row = 14; g1.Col = 12; g1.LastDir = 1;
            g2.Row = 14; g2.Col = 15; g2.LastDir = 1;
            g3.Row = 15; g3.Col = 12; g3.LastDir = 1;
            g4.Row = 15; g4.Col = 15; g4.LastDir = 1;

            g1.UpdatePicture(OFFSET);
            g2.UpdatePicture(OFFSET);
            g3.UpdatePicture(OFFSET);
            g4.UpdatePicture(OFFSET);

            pictureBoxMaze.Invalidate();
            labelScore.Text = "LVL " + (n + 1) + " | SCORE: " + score;
            timer1.Start();
        }

        // Отрисовка Пакмана кодом (решает проблему смещения)
        private void pictureBoxMaze_Paint(object sender, PaintEventArgs e)
        {
            map.Draw(e.Graphics);

            // Рисуем Пакмана
            Graphics g = e.Graphics;
            int px = pc * GameMap.CELL;
            int py = pr * GameMap.CELL + OFFSET;

            // Определяем угол выреза рта в зависимости от направления
            int startAngle = 45;
            if (pacDir == 1) startAngle = 135; // Вверх
            if (pacDir == 2) startAngle = 315; // Вниз
            if (pacDir == 3) startAngle = 225; // Влево
            if (pacDir == 4) startAngle = 45;  // Вправо

            // Рисуем желтый круг с вырезанным ртом
            g.FillPie(Brushes.Yellow, px + 2, py + 2, GameMap.CELL - 4, GameMap.CELL - 4, startAngle, 270);
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up) pacDir = 1;
            if (e.KeyCode == Keys.Down) pacDir = 2;
            if (e.KeyCode == Keys.Left) pacDir = 3;
            if (e.KeyCode == Keys.Right) pacDir = 4;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.IsDisposed || this.Visible == false) { timer1.Stop(); return; }

            // 1. Движение Пакмана
            int nr = pr, nc = pc;
            if (pacDir == 1) nr--;
            if (pacDir == 2) nr++;
            if (pacDir == 3) nc--;
            if (pacDir == 4) nc++;

            if (!map.IsWall(nr, nc))
            {
                pr = nr; pc = nc;
                if (map.IsDot(nr, nc))
                {
                    map.EatDot(nr, nc);
                    score += 10;

                    // Воспроизведение звука (ограничиваем частоту, чтобы не захлебывался)
                    if (eatSound != null && Environment.TickCount % 2 == 0) eatSound.Play();

                    pictureBoxMaze.Invalidate(); // Перерисовать, чтобы съесть точку
                }
            }

            // Перерисовываем Пакмана каждый тик (для смены направления)
            pictureBoxMaze.Invalidate();

            if (CheckCollision()) { GameOver(); return; }

            // 2. Движение призраков
            g1.Move(map, rnd, pr, pc, pacDir);
            if (CheckCollision()) { GameOver(); return; }

            g2.Move(map, rnd, pr, pc, pacDir);
            if (CheckCollision()) { GameOver(); return; }

            g3.Move(map, rnd, pr, pc, pacDir);
            if (CheckCollision()) { GameOver(); return; }

            g4.Move(map, rnd, pr, pc, pacDir);
            if (CheckCollision()) { GameOver(); return; }

            g1.UpdatePicture(OFFSET);
            g2.UpdatePicture(OFFSET);
            g3.UpdatePicture(OFFSET);
            g4.UpdatePicture(OFFSET);

            labelScore.Text = "LVL " + (level + 1) + " | SCORE: " + score;

            // 3. Победа
            if (map.DotsLeft == 0)
            {
                timer1.Stop();
                if (level < 4) LoadLevel(level + 1);
                else Victory();
            }
        }

        private bool CheckCollision()
        {
            if (pr == g1.Row && pc == g1.Col) return true;
            if (pr == g2.Row && pc == g2.Col) return true;
            if (pr == g3.Row && pc == g3.Col) return true;
            if (pr == g4.Row && pc == g4.Col) return true;
            return false;
        }

        private void GameOver()
        {
            timer1.Stop();
            if (deathSound != null) deathSound.PlaySync();

            // Сбрасываем счет
            score = 0;
            level = 0;

            // Показываем форму смерти
            FormGameOver f = new FormGameOver();
            this.Hide();
            f.ShowDialog();
            this.Close(); // Закрываем игру и возвращаемся в главное меню
        }

        private void Victory()
        {
            timer1.Stop();
            FormVictory f = new FormVictory();
            this.Hide();
            f.ShowDialog();
            this.Close();
        }
    }
}