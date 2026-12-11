using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PacmanManual
{
    public class Ghost
    {
        public int Row;
        public int Col;
        public PictureBox Picture;
        public int Id; // 0-Красный, 1-Розовый, 2-Голубой, 3-Оранжевый
        public int LastDir = 0; // 1-вверх, 2-вниз, 3-влево, 4-вправо

        public Ghost(int id, int row, int col, PictureBox picture)
        {
            Id = id;
            Row = row;
            Col = col;
            Picture = picture;
        }

        public void Move(GameMap map, Random rnd, int pacRow, int pacCol, int pacDir)
        {
            // Массивы смещений для 4 направлений
            int[] dr = { -1, 1, 0, 0 };
            int[] dc = { 0, 0, -1, 1 };

            int targetR = pacRow;
            int targetC = pacCol;

            // --- ВЫБОР ЦЕЛИ В ЗАВИСИМОСТИ ОТ ХАРАКТЕРА ---
            if (Id == 0) // Красный (Преследователь) - идет прямо на Пакмана
            {
                targetR = pacRow;
                targetC = pacCol;
            }
            else if (Id == 1) // Розовый (Засада) - целится на 4 клетки впереди Пакмана
            {
                targetR = pacRow; targetC = pacCol;
                if (pacDir == 1) targetR -= 4;
                if (pacDir == 2) targetR += 4;
                if (pacDir == 3) targetC -= 4;
                if (pacDir == 4) targetC += 4;
            }
            else if (Id == 2) // Голубой (Хитрый) - блуждает вокруг Пакмана
            {
                targetR = pacRow + rnd.Next(-4, 5);
                targetC = pacCol + rnd.Next(-4, 5);
            }
            else if (Id == 3) // Оранжевый (Трус) - если близко, убегает в угол
            {
                int dist = Math.Abs(Row - pacRow) + Math.Abs(Col - pacCol);
                if (dist < 8)
                {
                    if (Row > pacRow) targetR = 29; else targetR = 1;
                    if (Col > pacCol) targetC = 26; else targetC = 1;
                }
                else
                {
                    targetR = pacRow;
                    targetC = pacCol;
                }
            }

            // --- ПОИСК ЛУЧШЕГО ПУТИ ---
            int bestDir = LastDir;
            int minDistance = int.MaxValue;

            for (int d = 0; d < 4; d++)
            {
                int newR = Row + dr[d];
                int newC = Col + dc[d];

                if (map.IsWall(newR, newC)) continue;

                // Запрет на резкий разворот (нельзя идти назад)
                if ((d == 0 && LastDir == 2) || (d == 1 && LastDir == 1) ||
                    (d == 2 && LastDir == 4) || (d == 3 && LastDir == 3)) continue;

                // Считаем расстояние до цели (Манхэттенское расстояние)
                int dist = Math.Abs(newR - targetR) + Math.Abs(newC - targetC);

                if (dist < minDistance)
                {
                    minDistance = dist;
                    bestDir = d + 1;
                }
            }

            // Если призрак в тупике (все пути ведут назад)
            if (minDistance == int.MaxValue)
            {
                for (int d = 0; d < 4; d++)
                {
                    if (!map.IsWall(Row + dr[d], Col + dc[d]))
                    {
                        bestDir = d + 1;
                        break;
                    }
                }
            }

            // Применяем движение
            LastDir = bestDir;
            Row += dr[bestDir - 1];
            Col += dc[bestDir - 1];
        }

        public void UpdatePicture(int offset)
        {
            // Центрируем картинку призрака в клетке 32x32
            Picture.Location = new Point(Col * GameMap.CELL + 6, Row * GameMap.CELL + offset + 6);
        }
    }
}