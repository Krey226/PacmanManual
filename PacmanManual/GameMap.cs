using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PacmanManual
{
    public class GameMap
    {
        // Увеличили масштаб до 32 пикселей
        public const int CELL = 32;
        public const int COLS = 28;
        public const int ROWS = 31;

        public char[,] Cells = new char[ROWS, COLS];
        public int DotsLeft = 0;

        public void Load(int levelNumber)
        {
            // Загружаем текстовый файл уровня
            string path = Path.Combine(Application.StartupPath, "Levels", "level" + (levelNumber + 1) + ".txt");
            string[] lines = File.ReadAllLines(path);

            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    if (c < lines[r].Length) Cells[r, c] = lines[r][c];
                    else Cells[r, c] = ' ';
                }
            }

            // Очищаем клетки под стартовыми позициями, чтобы никто не застрял в стене
            Cells[22, 13] = ' ';
            Cells[14, 12] = ' ';
            Cells[14, 15] = ' ';
            Cells[15, 12] = ' ';
            Cells[15, 15] = ' ';

            // Считаем оставшиеся точки
            DotsLeft = 0;
            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    if (Cells[r, c] == '.') DotsLeft++;
                }
            }
        }

        public bool IsWall(int r, int c)
        {
            if (r < 0 || r >= ROWS || c < 0 || c >= COLS) return true;
            if (Cells[r, c] == '#') return true;
            return false;
        }

        public bool IsDot(int r, int c)
        {
            if (Cells[r, c] == '.') return true;
            return false;
        }

        public void EatDot(int r, int c)
        {
            Cells[r, c] = ' ';
            DotsLeft--;
        }

        // Стилизованное рисование лабиринта
        public void Draw(Graphics g)
        {
            // Кисть для стен (толщина 3 пикселя, синий неон)
            Pen wallPen = new Pen(Color.FromArgb(0, 100, 255), 3);

            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    int x = c * CELL;
                    int y = r * CELL;

                    if (Cells[r, c] == '#')
                    {
                        // Рисуем только внешние границы стен (эффект "труб")
                        if (r == 0 || Cells[r - 1, c] != '#') g.DrawLine(wallPen, x, y, x + CELL, y);
                        if (r == ROWS - 1 || Cells[r + 1, c] != '#') g.DrawLine(wallPen, x, y + CELL, x + CELL, y + CELL);
                        if (c == 0 || Cells[r, c - 1] != '#') g.DrawLine(wallPen, x, y, x, y + CELL);
                        if (c == COLS - 1 || Cells[r, c + 1] != '#') g.DrawLine(wallPen, x + CELL, y, x + CELL, y + CELL);
                    }
                    else if (Cells[r, c] == '.')
                    {
                        // Рисуем точки по центру клетки (32x32)
                        g.FillEllipse(Brushes.Yellow, x + 12, y + 12, 8, 8);
                    }
                }
            }
        }
    }
}