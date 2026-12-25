using System;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Dynamic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace Proje_2
{
    public class Program
    {
        static void Main(string[] args)
        {
            bool gamemode = true;
            string color = "Piece";
            Console.CursorVisible = false; // Konsol üzerinde gözüken imleci kapatmak.
            int currentcursor = 1, cursorcounter = 0, valid = 0, collision = 0;
            int counter = 0;
            int[] board_saved_poses = new int[3];
            int board_x_pos = 11, board_y_pos = 12, board_z_pos = 13;
            int puzzle_x_pos = 11, puzzle_y_pos = 12, puzzle_z_pos = 13;
            int cursor_x_pos = 11, cursor_y_pos = 12, cursor_z_pos = 13;
            int[,,] cursor_in_board = new int[5, 5, 5];
            int[,,] saved_board = new int[5, 5, 5];
            int[,,] hidden_board = new int[5, 5, 5];
            int[,,] saved_hidden = new int[5, 5, 5];
            int[,,] board = new int[5, 5, 5];
            int[,,] cursor = new int[,,]
            {
                { { 0, 0, 0 }, { 1, 0, 0 }, { 1, 1, 0 } },
                { { 0, 0, 0 }, { 0, 0, 0 }, { 0, 0, 0 } },
                { { 0, 0, 0 }, { 0, 0, 0 }, { 0, 0, 0 } }
            };
            string[] satirlar1 = File.ReadAllLines(@"C:\Users\Lenovo\Desktop\Proje2Dosyaları\pieces1.txt");
            int dortBoyut = (satirlar1.Length + 1) / 5;
            int[,,,] pieces = new int[dortBoyut, 3, 3, 3];
            for (int a = 0; a < dortBoyut; a++)
            {
                for (int y = 0; y < 3; y++)
                {
                    string okunanSatir = satirlar1[5 * a + 1 + y];
                    int okunanHarf = 0;
                    for (int x = 0; x < 3; x++)
                    {
                        for (int z = 0; z < 3; z++)
                        {
                            if (okunanSatir[okunanHarf] == 'X')
                                pieces[a, x, y, z] = a + 1;
                            else
                                pieces[a, x, y, z] = 0;
                            okunanHarf++;
                        }
                        okunanHarf++;
                    }
                }
            }
            string[] satirlar2 = File.ReadAllLines(@"C:\Users\Lenovo\Desktop\Proje2Dosyaları\puzzle1.txt");
            int[,,] puzzle = new int[5, 5, 5];
            for (int y = 0; y < 5; y++)
            {
                string okunanSatir = satirlar2[y];
                int harfSirasi = 0;
                for (int x = 0; x < 5; x++)
                {
                    for (int z = 0; z < 5; z++)
                    {
                        if (okunanSatir[harfSirasi] == 'X')
                            puzzle[x, y, z] = 1;
                        else
                            puzzle[x, y, z] = 0;
                        harfSirasi++;
                    }
                    harfSirasi++;
                }
            }
            int[,] cursor_moves = new int[dortBoyut, 3];
            int[,,] board_rotate = new int[5, 5, 5];
            int[,,] puzzle_rotate = new int[5, 5, 5];
            int[,,] cursor_rotate = new int[3, 3, 3];
            int[,,] hidden_rotate = new int[5, 5, 5];

            //-------------------------------------------------
            // Oyunu Oynatma
            //-------------------------------------------------

            while (gamemode == true)
            {
                //-------------------------------------------------
                // Oyun Sonu Kontrolü
                //-------------------------------------------------

                bool control = true, control1;
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            if (board[i, j, k] == 0 && puzzle[i, j, k] != 0)
                                control = false;
                        }
                    }
                }
                if (control == true && color == "Layer")
                    gamemode = false;
                if (gamemode == false)
                    break;

                //-------------------------------------------------
                // Board Yazdırma
                //-------------------------------------------------

                Console.SetCursorPosition(10, 0);
                Console.Write(".");
                Console.SetCursorPosition(40, 0);
                Console.Write(".");
                Console.SetCursorPosition(0, 10);
                Console.Write(".");
                Console.SetCursorPosition(30, 10);
                Console.Write(".");
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(10 + i * 6, 15);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(8 + i * 6, 17);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(6 + i * 6, 19);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(4 + i * 6, 21);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(2 + i * 6, 23);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(i * 6, 25);
                    Console.Write(".");
                }
                for (int i = 0; i < board.GetLength(1); i++) // Satır Döngüsü
                {
                    for (int j = 0; j < board.GetLength(0); j++) // Yüz Döngüsü
                    {
                        for (int k = 0; k < board.GetLength(2); k++) // Sütun Döngüsü
                        {
                            if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] > 0)
                            {
                                if (color == "Piece")
                                {
                                    if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == 1)
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                    else if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == 2)
                                        Console.ForegroundColor = ConsoleColor.Green;
                                    else if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == 3)
                                        Console.ForegroundColor = ConsoleColor.Red;
                                    else if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == 4)
                                        Console.ForegroundColor = ConsoleColor.Magenta;
                                    else if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == 5)
                                        Console.ForegroundColor = ConsoleColor.Blue;
                                    else if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == 6)
                                        Console.ForegroundColor = ConsoleColor.DarkGray;
                                    else
                                        Console.ForegroundColor = ConsoleColor.White;
                                }
                                else
                                {
                                    if (board.GetLength(0) - 1 - j == 0)
                                        Console.ForegroundColor = ConsoleColor.White;
                                    else if (board.GetLength(0) - 1 - j == 1)
                                        Console.ForegroundColor = ConsoleColor.Yellow;
                                    else if (board.GetLength(0) - 1 - j == 2)
                                        Console.ForegroundColor = ConsoleColor.Green;
                                    else if (board.GetLength(0) - 1 - j == 3)
                                        Console.ForegroundColor = ConsoleColor.Red;
                                    else
                                        Console.ForegroundColor = ConsoleColor.Magenta;
                                }
                                Console.SetCursorPosition(2 + (board.GetLength(1) - 1 + 3 * k - j) * 2, (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                                Console.SetCursorPosition(1 + (board.GetLength(1) - 1 + 3 * k - j) * 2, 1 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("/     /|");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 2 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+ |");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 3 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| " + board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] + " " + board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] + " | +");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 4 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| " + board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] + " " + board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] + " |/");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 5 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                            else if (board[board.GetLength(0) - 1 - j, board.GetLength(1) - 1 - i, k] == -1)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.SetCursorPosition(2 + (board.GetLength(1) - 1 + 3 * k - j) * 2, (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                                Console.SetCursorPosition(1 + (board.GetLength(1) - 1 + 3 * k - j) * 2, 1 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("/     /|");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 2 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+ |");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 3 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| X X | +");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 4 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| X X |/");
                                Console.SetCursorPosition((board.GetLength(1) - 1 + 3 * k - j) * 2, 5 + (board.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                        }
                    }
                }
                Console.ForegroundColor = ConsoleColor.White;
                for (int i = 0; i < board.GetLength(0); i++) // Yüz Döngüsü
                {
                    Console.SetCursorPosition(44 + i * 7, 0);
                    for (int j = 0; j < board.GetLength(1); j++) // Satır Döngüsü
                    {
                        for (int k = 0; k < board.GetLength(2); k++) // Sütun Döngüsü
                        {
                            if (board[i, j, k] == 0)
                                Console.Write(".");
                            else if (board[i, j, k] == -1)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.Write("X");
                                Console.ForegroundColor = ConsoleColor.White;
                            }
                            else
                                Console.Write(board[i, j, k]);
                        }
                        Console.SetCursorPosition(44 + i * 7, j + 1);
                    }
                }
                Console.SetCursorPosition(44, 6);
                Console.Write("x:");
                if (board_x_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (board_x_pos % 10 == 1)
                    Console.Write("x");
                else if (board_x_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(44, 7);
                Console.Write("y:");
                if (board_y_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (board_y_pos % 10 == 1)
                    Console.Write("x");
                else if (board_y_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(44, 8);
                Console.Write("z:");
                if (board_z_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (board_z_pos % 10 == 1)
                    Console.Write("x");
                else if (board_z_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(52, 6);
                Console.Write("Color: " + color);
                Console.SetCursorPosition(0, 26);
                Console.Write("------------------------------------------------------------------------------------------------------------------------");

                //-------------------------------------------------
                // Puzzle Yazdırma
                //-------------------------------------------------

                Console.SetCursorPosition(10, 27);
                Console.Write(".");
                Console.SetCursorPosition(40, 27);
                Console.Write(".");
                Console.SetCursorPosition(0, 37);
                Console.Write(".");
                Console.SetCursorPosition(30, 37);
                Console.Write(".");
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(10 + i * 6, 42);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(8 + i * 6, 44);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(6 + i * 6, 46);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(4 + i * 6, 48);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(2 + i * 6, 50);
                    Console.Write(".");
                }
                for (int i = 0; i < 6; i++)
                {
                    Console.SetCursorPosition(i * 6, 52);
                    Console.Write(".");
                }
                for (int i = 0; i < puzzle.GetLength(1); i++) // Satır Döngüsü
                {
                    for (int j = 0; j < puzzle.GetLength(0); j++) // Yüz Döngüsü
                    {
                        for (int k = 0; k < puzzle.GetLength(2); k++) // Sütun Döngüsü
                        {
                            if (puzzle[puzzle.GetLength(0) - 1 - j, puzzle.GetLength(1) - 1 - i, k] != 0)
                            {
                                if (puzzle.GetLength(0) - 1 - j == 0)
                                    Console.ForegroundColor = ConsoleColor.White;
                                else if (puzzle.GetLength(0) - 1 - j == 1)
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                else if (puzzle.GetLength(0) - 1 - j == 2)
                                    Console.ForegroundColor = ConsoleColor.Green;
                                else if (puzzle.GetLength(0) - 1 - j == 3)
                                    Console.ForegroundColor = ConsoleColor.Red;
                                else
                                    Console.ForegroundColor = ConsoleColor.Magenta;
                                Console.SetCursorPosition(2 + (puzzle.GetLength(1) - 1 + 3 * k - j) * 2, 27 + (puzzle.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                                Console.SetCursorPosition(1 + (puzzle.GetLength(1) - 1 + 3 * k - j) * 2, 28 + (puzzle.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("/     /|");
                                Console.SetCursorPosition((puzzle.GetLength(1) - 1 + 3 * k - j) * 2, 29 + (puzzle.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+ |");
                                Console.SetCursorPosition((puzzle.GetLength(1) - 1 + 3 * k - j) * 2, 30 + (puzzle.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| " + puzzle[puzzle.GetLength(0) - 1 - j, puzzle.GetLength(1) - 1 - i, k] + " " + puzzle[puzzle.GetLength(0) - 1 - j, puzzle.GetLength(1) - 1 - i, k] + " | +");
                                Console.SetCursorPosition((puzzle.GetLength(1) - 1 + 3 * k - j) * 2, 31 + (puzzle.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| " + puzzle[puzzle.GetLength(0) - 1 - j, puzzle.GetLength(1) - 1 - i, k] + " " + puzzle[puzzle.GetLength(0) - 1 - j, puzzle.GetLength(1) - 1 - i, k] + " |/");
                                Console.SetCursorPosition((puzzle.GetLength(1) - 1 + 3 * k - j) * 2, 32 + (puzzle.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                            }
                        }
                    }
                }
                Console.ForegroundColor = ConsoleColor.White;
                for (int i = 0; i < puzzle.GetLength(0); i++) // Yüz Döngüsü
                {
                    Console.SetCursorPosition(44 + i * 7, 27);
                    for (int j = 0; j < puzzle.GetLength(1); j++) // Satır Döngüsü
                    {
                        for (int k = 0; k < puzzle.GetLength(2); k++) // Sütun Döngüsü
                        {
                            if (puzzle[i, j, k] == 0)
                                Console.Write(".");
                            else
                                Console.Write(puzzle[i, j, k]);
                        }
                        Console.SetCursorPosition(44 + i * 7, j + 28);
                    }
                }
                Console.SetCursorPosition(44, 33);
                Console.Write("x:");
                if (puzzle_x_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (puzzle_x_pos % 10 == 1)
                    Console.Write("x");
                else if (puzzle_x_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(44, 34);
                Console.Write("y:");
                if (puzzle_y_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (puzzle_y_pos % 10 == 1)
                    Console.Write("x");
                else if (puzzle_y_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(44, 35);
                Console.Write("z:");
                if (puzzle_z_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (puzzle_z_pos % 10 == 1)
                    Console.Write("x");
                else if (puzzle_z_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");

                //-------------------------------------------------
                // Cursor Yazdırma
                //-------------------------------------------------

                Console.SetCursorPosition(61, 10);
                Console.Write(".");
                Console.SetCursorPosition(79, 10);
                Console.Write(".");
                Console.SetCursorPosition(55, 16);
                Console.Write(".");
                Console.SetCursorPosition(73, 16);
                Console.Write(".");
                for (int i = 0; i < 4; i++)
                {
                    Console.SetCursorPosition(61 + i * 6, 19);
                    Console.Write(".");
                }
                for (int i = 0; i < 4; i++)
                {
                    Console.SetCursorPosition(59 + i * 6, 21);
                    Console.Write(".");
                }
                for (int i = 0; i < 4; i++)
                {
                    Console.SetCursorPosition(57 + i * 6, 23);
                    Console.Write(".");
                }
                for (int i = 0; i < 4; i++)
                {
                    Console.SetCursorPosition(55 + i * 6, 25);
                    Console.Write(".");
                }
                for (int i = 0; i < cursor.GetLength(1); i++) // Satır Döngüsü
                {
                    for (int j = 0; j < cursor.GetLength(0); j++) // Yüz Döngüsü
                    {
                        for (int k = 0; k < cursor.GetLength(2); k++) // Sütun Döngüsü
                        {
                            if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] != 0)
                            {
                                if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] == 1)
                                    Console.ForegroundColor = ConsoleColor.Yellow;
                                else if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] == 2)
                                    Console.ForegroundColor = ConsoleColor.Green;
                                else if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] == 3)
                                    Console.ForegroundColor = ConsoleColor.Red;
                                else if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] == 4)
                                    Console.ForegroundColor = ConsoleColor.Magenta;
                                else if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] == 5)
                                    Console.ForegroundColor = ConsoleColor.Blue;
                                else if (cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] == 6)
                                    Console.ForegroundColor = ConsoleColor.DarkGray;
                                else
                                    Console.ForegroundColor = ConsoleColor.White;
                                Console.SetCursorPosition(57 + (cursor.GetLength(1) - 1 + 3 * k - j) * 2, 10 + (cursor.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                                Console.SetCursorPosition(56 + (cursor.GetLength(1) - 1 + 3 * k - j) * 2, 11 + (cursor.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("/     /|");
                                Console.SetCursorPosition(55 + (cursor.GetLength(1) - 1 + 3 * k - j) * 2, 12 + (cursor.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+ |");
                                Console.SetCursorPosition(55 + (cursor.GetLength(1) - 1 + 3 * k - j) * 2, 13 + (cursor.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| " + cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] + " " + cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] + " | +");
                                Console.SetCursorPosition(55 + (cursor.GetLength(1) - 1 + 3 * k - j) * 2, 14 + (cursor.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("| " + cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] + " " + cursor[cursor.GetLength(0) - 1 - j, cursor.GetLength(1) - 1 - i, k] + " |/");
                                Console.SetCursorPosition(55 + (cursor.GetLength(1) - 1 + 3 * k - j) * 2, 15 + (cursor.GetLength(0) - 1 + j - i) * 3 - j);
                                Console.Write("+-----+");
                            }
                        }
                    }
                }
                Console.ForegroundColor = ConsoleColor.White;
                for (int i = 0; i < cursor.GetLength(0); i++) // Yüz Döngüsü
                {
                    Console.SetCursorPosition(83 + i * 5, 10);
                    for (int j = 0; j < cursor.GetLength(1); j++) // Satır Döngüsü
                    {
                        for (int k = 0; k < cursor.GetLength(2); k++) // Sütun Döngüsü
                        {
                            if (cursor[i, j, k] == 0)
                                Console.Write(".");
                            else
                            {
                                cursorcounter++;
                                Console.Write(cursor[i, j, k]);
                            }
                        }
                        Console.SetCursorPosition(83 + i * 5, j + 11);
                    }
                }
                Console.SetCursorPosition(83, 14);
                Console.Write("x:");
                if (cursor_x_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (cursor_x_pos % 10 == 1)
                    Console.Write("x");
                else if (cursor_x_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(83, 15);
                Console.Write("y:");
                if (cursor_y_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (cursor_y_pos % 10 == 1)
                    Console.Write("x");
                else if (cursor_y_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(83, 16);
                Console.Write("z:");
                if (cursor_z_pos / 10 == 1)
                    Console.Write("+");
                else
                    Console.Write("-");
                if (cursor_z_pos % 10 == 1)
                    Console.Write("x");
                else if (cursor_z_pos % 10 == 2)
                    Console.Write("y");
                else
                    Console.Write("z");
                Console.SetCursorPosition(98, 10);
                Console.Write("Piece:");
                Console.SetCursorPosition(98, 11);
                Console.Write("x:" + cursor_moves[currentcursor - 1, 0]);
                Console.SetCursorPosition(98, 12);
                Console.Write("y:" + cursor_moves[currentcursor - 1, 1]);
                Console.SetCursorPosition(98, 13);
                Console.Write("z:" + cursor_moves[currentcursor - 1, 2]);
                Console.SetCursorPosition(98, 14);
                Console.Write("coll:" + collision);
                Console.SetCursorPosition(98, 15);
                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        for (int k = 0; k < 5; k++)
                        {
                            if (cursor_in_board[i, j, k] != 0)
                                valid = cursorcounter - collision;
                        }
                    }
                }
                Console.Write("cube:" + valid + "/" + cursorcounter);
                cursorcounter = 0;
                collision = 0;
                valid = 0;
                Console.SetCursorPosition(111, 10);
                Console.Write("Pieces:");
                for (int i = 1; i <= dortBoyut; i++)
                {
                    control = false;
                    for (int a = 0; a < hidden_board.GetLength(0); a++)
                    {
                        for (int b = 0; b < hidden_board.GetLength(1); b++)
                        {
                            for (int c = 0; c < hidden_board.GetLength(2); c++)
                            {
                                if (hidden_board[a,b,c] == i)
                                {
                                    Console.SetCursorPosition(111, 10 + i);
                                    Console.Write("-");
                                }
                            }
                        }
                    }
                    Console.SetCursorPosition(112, 10 + i);
                    Console.Write(i + ":0");
                }
                for (int i = 0; i < board.GetLength(0); i++)
                {
                    for (int j = 0; j < board.GetLength(1); j++)
                    {
                        for (int k = 0; k < board.GetLength(2); k++)
                        {
                            if (board[i, j, k] != 0)
                            {
                                Console.SetCursorPosition(114, 10 + board[i, j, k]);
                                Console.Write("1");
                            }
                        }
                    }
                }
                Console.SetCursorPosition(116, 10 + currentcursor);
                Console.Write("<-");
                control = false;
                for (int i = 0; i < board.GetLength(0); i++)
                {
                    for (int j = 0; j < board.GetLength(1); j++)
                    {
                        for (int k = 0; k < board.GetLength(2); k++)
                        {
                            if (hidden_board[i, j, k] == currentcursor)
                                control = true;
                        }
                    }
                }
                if (control == true)
                    Console.Write("H");

                //-------------------------------------------------
                // Board'ı Yedekleme
                //-------------------------------------------------

                for (int i = 0; i < board.GetLength(0); i++)
                {
                    for (int j = 0; j < board.GetLength(1); j++)
                    {
                        for (int k = 0; k < board.GetLength(2); k++)
                        {
                            board_rotate[i, j, k] = board[i, j, k];
                        }
                    }
                }

                //-------------------------------------------------
                // Puzzle'ı Yedekleme
                //-------------------------------------------------

                for (int i = 0; i < puzzle.GetLength(0); i++)
                {
                    for (int j = 0; j < puzzle.GetLength(1); j++)
                    {
                        for (int k = 0; k < puzzle.GetLength(2); k++)
                        {
                            puzzle_rotate[i, j, k] = puzzle[i, j, k];
                        }
                    }
                }

                //-------------------------------------------------
                // Cursor'u Yedekleme
                //-------------------------------------------------

                for (int i = 0; i < cursor.GetLength(0); i++)
                {
                    for (int j = 0; j < cursor.GetLength(1); j++)
                    {
                        for (int k = 0; k < cursor.GetLength(2); k++)
                        {
                            cursor_rotate[i, j, k] = cursor[i, j, k];
                        }
                    }
                }

                //-------------------------------------------------
                // Hidden Board'ı Yedekleme
                //-------------------------------------------------

                for (int i = 0; i < hidden_board.GetLength(0); i++)
                {
                    for (int j = 0; j < hidden_board.GetLength(1); j++)
                    {
                        for (int k = 0; k < hidden_board.GetLength(2); k++)
                        {
                            hidden_rotate[i, j, k] = hidden_board[i, j, k];
                        }
                    }
                }

                //-------------------------------------------------
                // Rotasyonlar
                //-------------------------------------------------

                ConsoleKeyInfo tus = Console.ReadKey();
                switch (tus.Key)
                {
                    //-------------------------------------------------
                    // Board Rotasyonları
                    //-------------------------------------------------

                    case ConsoleKey.Y: // Board'ın ön yüzünü sola döndürme
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[4 - k, j, i] = board_rotate[i, j, k];
                                }
                            }
                        }
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    hidden_board[4 - k, j, i] = hidden_rotate[i, j, k];
                                }
                            }
                        }
                        if (board_x_pos % 10 == 2)
                            leftmove(ref board_y_pos, ref board_z_pos);
                        else if (board_y_pos % 10 == 2)
                            leftmove(ref board_x_pos, ref board_z_pos);
                        else
                            leftmove(ref board_x_pos, ref board_y_pos);
                        //changingplaces(ref board, ref hidden_board, ref cursor_moves, ref dortBoyut);
                        break;
                    case ConsoleKey.R: // Board'ın ön yüzünü sağa döndürme
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[k, j, 4 - i] = board_rotate[i, j, k];
                                }
                            }
                        }
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    hidden_board[k, j, 4 - i] = hidden_rotate[i, j, k];
                                }
                            }
                        }
                        if (board_x_pos % 10 == 2)
                            rightmove(ref board_y_pos, ref board_z_pos);
                        else if (board_y_pos % 10 == 2)
                            rightmove(ref board_x_pos, ref board_z_pos);
                        else
                            rightmove(ref board_x_pos, ref board_y_pos);
                        //changingplaces(ref board, ref hidden_board, ref cursor_moves, ref dortBoyut);
                        break;
                    case ConsoleKey.T: // Board'ın ön yüzünü yukarıya döndürme
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[4 - j, i, k] = board_rotate[i, j, k];
                                }
                            }
                        }
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    hidden_board[4 - j, i, k] = hidden_rotate[i, j, k];
                                }
                            }
                        }
                        if (board_x_pos % 10 == 1)
                            upmove(ref board_y_pos, ref board_z_pos);
                        else if (board_y_pos % 10 == 1)
                            upmove(ref board_x_pos, ref board_z_pos);
                        else
                            upmove(ref board_x_pos, ref board_y_pos);
                        //changingplaces(ref board, ref hidden_board, ref cursor_moves, ref dortBoyut);
                        break;
                    case ConsoleKey.G: // Board'ın ön yüzünü aşağıya döndürme
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[j, 4 - i, k] = board_rotate[i, j, k];
                                }
                            }
                        }
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    hidden_board[j, 4 - i, k] = hidden_rotate[i, j, k];
                                }
                            }
                        }
                        if (board_x_pos % 10 == 1)
                            downmove(ref board_y_pos, ref board_z_pos);
                        else if (board_y_pos % 10 == 1)
                            downmove(ref board_x_pos, ref board_z_pos);
                        else
                            downmove(ref board_x_pos, ref board_y_pos);
                        //changingplaces(ref board, ref hidden_board, ref cursor_moves, ref dortBoyut);
                        break;
                    case ConsoleKey.F: // Board'ın ön yüzünü saat yönünün tersine döndürme
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[i, 4 - k, j] = board_rotate[i, j, k];
                                }
                            }
                        }
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    hidden_board[i, 4 - k, j] = hidden_rotate[i, j, k];
                                }
                            }
                        }
                        if (board_x_pos % 10 == 3)
                            countermove(ref board_y_pos, ref board_z_pos);
                        else if (board_y_pos % 10 == 3)
                            countermove(ref board_x_pos, ref board_z_pos);
                        else
                            countermove(ref board_x_pos, ref board_y_pos);
                        //changingplaces(ref board, ref hidden_board, ref cursor_moves, ref dortBoyut);
                        break;
                    case ConsoleKey.H: // Board'ın ön yüzünü saat yönünde döndürme
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[i, k, 4 - j] = board_rotate[i, j, k];
                                }
                            }
                        }
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    hidden_board[i, k, 4 - j] = hidden_rotate[i, j, k];
                                }
                            }
                        }
                        if (board_x_pos % 10 == 3)
                            clockmove(ref board_y_pos, ref board_z_pos);
                        else if (board_y_pos % 10 == 3)
                            clockmove(ref board_x_pos, ref board_z_pos);
                        else
                            clockmove(ref board_x_pos, ref board_y_pos);
                        //changingplaces(ref board, ref hidden_board, ref cursor_moves, ref dortBoyut);
                        break;

                    //-------------------------------------------------
                    // Puzzle Rotasyonları
                    //-------------------------------------------------

                    case ConsoleKey.C: // Puzzle'ın ön yüzünü sola döndürme
                        for (int i = 0; i < puzzle.GetLength(0); i++)
                        {
                            for (int j = 0; j < puzzle.GetLength(1); j++)
                            {
                                for (int k = 0; k < puzzle.GetLength(2); k++)
                                {
                                    puzzle[4 - k, j, i] = puzzle_rotate[i, j, k];
                                }
                            }
                        }
                        if (puzzle_x_pos % 10 == 2)
                            leftmove(ref puzzle_y_pos, ref puzzle_z_pos);
                        else if (puzzle_y_pos % 10 == 2)
                            leftmove(ref puzzle_x_pos, ref puzzle_z_pos);
                        else
                            leftmove(ref puzzle_x_pos, ref puzzle_y_pos);
                        break;
                    case ConsoleKey.Z: // Puzzle'ın ön yüzünü sağa döndürme
                        for (int i = 0; i < puzzle.GetLength(0); i++)
                        {
                            for (int j = 0; j < puzzle.GetLength(1); j++)
                            {
                                for (int k = 0; k < puzzle.GetLength(2); k++)
                                {
                                    puzzle[k, j, 4 - i] = puzzle_rotate[i, j, k];
                                }
                            }
                        }
                        if (puzzle_x_pos % 10 == 2)
                            rightmove(ref puzzle_y_pos, ref puzzle_z_pos);
                        else if (puzzle_y_pos % 10 == 2)
                            rightmove(ref puzzle_x_pos, ref puzzle_z_pos);
                        else
                            rightmove(ref puzzle_x_pos, ref puzzle_y_pos);
                        break;
                    case ConsoleKey.X: // Puzzle'ın ön yüzünü yukarıya döndürme
                        for (int i = 0; i < puzzle.GetLength(0); i++)
                        {
                            for (int j = 0; j < puzzle.GetLength(1); j++)
                            {
                                for (int k = 0; k < puzzle.GetLength(2); k++)
                                {
                                    puzzle[4 - j, i, k] = puzzle_rotate[i, j, k];
                                }
                            }
                        }
                        if (puzzle_x_pos % 10 == 1)
                            upmove(ref puzzle_y_pos, ref puzzle_z_pos);
                        else if (puzzle_y_pos % 10 == 1)
                            upmove(ref puzzle_x_pos, ref puzzle_z_pos);
                        else
                            upmove(ref puzzle_x_pos, ref puzzle_y_pos);
                        break;
                    case ConsoleKey.B: // Puzzle'ın ön yüzünü aşağıya döndürme
                        for (int i = 0; i < puzzle.GetLength(0); i++)
                        {
                            for (int j = 0; j < puzzle.GetLength(1); j++)
                            {
                                for (int k = 0; k < puzzle.GetLength(2); k++)
                                {
                                    puzzle[j, 4 - i, k] = puzzle_rotate[i, j, k];
                                }
                            }
                        }
                        if (puzzle_x_pos % 10 == 1)
                            downmove(ref puzzle_y_pos, ref puzzle_z_pos);
                        else if (puzzle_y_pos % 10 == 1)
                            downmove(ref puzzle_x_pos, ref puzzle_z_pos);
                        else
                            downmove(ref puzzle_x_pos, ref puzzle_y_pos);
                        break;
                    case ConsoleKey.V: // Puzzle'ın ön yüzünü saat yönünün tersine döndürme
                        for (int i = 0; i < puzzle.GetLength(0); i++)
                        {
                            for (int j = 0; j < puzzle.GetLength(1); j++)
                            {
                                for (int k = 0; k < puzzle.GetLength(2); k++)
                                {
                                    puzzle[i, 4 - k, j] = puzzle_rotate[i, j, k];
                                }
                            }
                        }
                        if (puzzle_x_pos % 10 == 3)
                            countermove(ref puzzle_y_pos, ref puzzle_z_pos);
                        else if (puzzle_y_pos % 10 == 3)
                            countermove(ref puzzle_x_pos, ref puzzle_z_pos);
                        else
                            countermove(ref puzzle_x_pos, ref puzzle_y_pos);
                        break;
                    case ConsoleKey.N: // Puzzle'ın ön yüzünü saat yönünde döndürme
                        for (int i = 0; i < puzzle.GetLength(0); i++)
                        {
                            for (int j = 0; j < puzzle.GetLength(1); j++)
                            {
                                for (int k = 0; k < puzzle.GetLength(2); k++)
                                {
                                    puzzle[i, k, 4 - j] = puzzle_rotate[i, j, k];
                                }
                            }
                        }
                        if (puzzle_x_pos % 10 == 3)
                            clockmove(ref puzzle_y_pos, ref puzzle_z_pos);
                        else if (puzzle_y_pos % 10 == 3)
                            clockmove(ref puzzle_x_pos, ref puzzle_z_pos);
                        else
                            clockmove(ref puzzle_x_pos, ref puzzle_y_pos);
                        break;

                    //-------------------------------------------------
                    // Cursor Rotasyonları
                    //-------------------------------------------------

                    case ConsoleKey.E: // Cursor'ın ön yüzünü sola döndürme
                        for (int i = 0; i < cursor.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor.GetLength(2); k++)
                                {
                                    cursor[2 - k, j, i] = cursor_rotate[i, j, k];
                                }
                            }
                        }
                        if (cursor_x_pos % 10 == 2)
                            leftmove(ref cursor_y_pos, ref cursor_z_pos);
                        else if (cursor_y_pos % 10 == 2)
                            leftmove(ref cursor_x_pos, ref cursor_z_pos);
                        else
                            leftmove(ref cursor_x_pos, ref cursor_y_pos);
                        normalisation(ref cursor);
                        break;
                    case ConsoleKey.Q: // Cursor'ın ön yüzünü sağa döndürme
                        for (int i = 0; i < cursor.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor.GetLength(2); k++)
                                {
                                    cursor[k, j, 2 - i] = cursor_rotate[i, j, k];
                                }
                            }
                        }
                        if (cursor_x_pos % 10 == 2)
                            rightmove(ref cursor_y_pos, ref cursor_z_pos);
                        else if (cursor_y_pos % 10 == 2)
                            rightmove(ref cursor_x_pos, ref cursor_z_pos);
                        else
                            rightmove(ref cursor_x_pos, ref cursor_y_pos);
                        normalisation(ref cursor);
                        break;
                    case ConsoleKey.W: // Cursor'ın ön yüzünü yukarıya döndürme
                        for (int i = 0; i < cursor.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor.GetLength(2); k++)
                                {
                                    cursor[2 - j, i, k] = cursor_rotate[i, j, k];
                                }
                            }
                        }
                        if (cursor_x_pos % 10 == 1)
                            upmove(ref cursor_y_pos, ref cursor_z_pos);
                        else if (cursor_y_pos % 10 == 1)
                            upmove(ref cursor_x_pos, ref cursor_z_pos);
                        else
                            upmove(ref cursor_x_pos, ref cursor_y_pos);
                        normalisation(ref cursor);
                        break;
                    case ConsoleKey.S: // Cursor'ın ön yüzünü aşağıya döndürme
                        for (int i = 0; i < cursor.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor.GetLength(2); k++)
                                {
                                    cursor[j, 2 - i, k] = cursor_rotate[i, j, k];
                                }
                            }
                        }
                        if (cursor_x_pos % 10 == 1)
                            downmove(ref cursor_y_pos, ref cursor_z_pos);
                        else if (cursor_y_pos % 10 == 1)
                            downmove(ref cursor_x_pos, ref cursor_z_pos);
                        else
                            downmove(ref cursor_x_pos, ref cursor_y_pos);
                        normalisation(ref cursor);
                        break;
                    case ConsoleKey.A: // Cursor'ın ön yüzünü saat yönünün tersine döndürme
                        for (int i = 0; i < cursor.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor.GetLength(2); k++)
                                {
                                    cursor[i, 2 - k, j] = cursor_rotate[i, j, k];
                                }
                            }
                        }
                        if (cursor_x_pos % 10 == 3)
                            countermove(ref cursor_y_pos, ref cursor_z_pos);
                        else if (cursor_y_pos % 10 == 3)
                            countermove(ref cursor_x_pos, ref cursor_z_pos);
                        else
                            countermove(ref cursor_x_pos, ref cursor_y_pos);
                        normalisation(ref cursor);
                        break;
                    case ConsoleKey.D: // Cursor'ın ön yüzünü saat yönünde döndürme
                        for (int i = 0; i < cursor.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor.GetLength(2); k++)
                                {
                                    cursor[i, k, 2 - j] = cursor_rotate[i, j, k];
                                }
                            }
                        }
                        if (cursor_x_pos % 10 == 3)
                            clockmove(ref cursor_y_pos, ref cursor_z_pos);
                        else if (cursor_y_pos % 10 == 3)
                            clockmove(ref cursor_x_pos, ref cursor_z_pos);
                        else
                            clockmove(ref cursor_x_pos, ref cursor_y_pos);
                        normalisation(ref cursor);
                        break;

                    //-------------------------------------------------
                    // Renk Değiştirme
                    //-------------------------------------------------

                    case ConsoleKey.NumPad5:
                        if (color == "Piece")
                            color = "Layer";
                        else
                            color = "Piece";
                        break;

                    //-------------------------------------------------
                    // Cursor Değiştirme
                    //-------------------------------------------------

                    case ConsoleKey.O:
                        control = true;
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    if (saved_board[i, j, k] == currentcursor)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            for (int i = 0; i < board.GetLength(0); i++)
                            {
                                for (int j = 0; j < board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < board.GetLength(2); k++)
                                    {
                                        if (board[i, j, k] == currentcursor)
                                            board[i, j, k] = 0;
                                    }
                                }
                            }
                        }
                        cursor_in_board = new int[5, 5, 5];
                        control = false;
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    if (saved_board[i, j, k] == currentcursor || hidden_board[i, j, k] == currentcursor)
                                        control = true;
                                }
                            }
                        }
                        if (control == false)
                        {
                            cursor_moves[currentcursor - 1, 0] = 0;
                            cursor_moves[currentcursor - 1, 1] = 0;
                            cursor_moves[currentcursor - 1, 2] = 0;
                        }
                        cursor_x_pos = 11; cursor_y_pos = 12; cursor_z_pos = 13;
                        currentcursor--;
                        if (currentcursor == 0)
                            currentcursor = dortBoyut;
                        switch (currentcursor)
                        {
                            case 1:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[0, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 2:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[1, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 3:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[2, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 4:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[3, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 5:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[4, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 6:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[5, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 7:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[6, i, j, k];
                                        }
                                    }
                                }
                                break;
                        }
                        //gettingcursor(ref hidden_board, ref board, ref cursor_in_board, ref cursor, ref currentcursor);
                        break;
                    case ConsoleKey.K:
                        control = true;
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    if (saved_board[i, j, k] == currentcursor)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            for (int i = 0; i < board.GetLength(0); i++)
                            {
                                for (int j = 0; j < board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < board.GetLength(2); k++)
                                    {
                                        if (board[i, j, k] == currentcursor)
                                            board[i, j, k] = 0;
                                    }
                                }
                            }
                        }
                        cursor_in_board = new int[5, 5, 5];
                        control = false;
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    if (saved_board[i, j, k] == currentcursor || hidden_board[i, j, k] == currentcursor)
                                        control = true;
                                }
                            }
                        }
                        if (control == false)
                        {
                            cursor_moves[currentcursor - 1, 0] = 0;
                            cursor_moves[currentcursor - 1, 1] = 0;
                            cursor_moves[currentcursor - 1, 2] = 0;
                        }
                        cursor_x_pos = 11; cursor_y_pos = 12; cursor_z_pos = 13;
                        currentcursor++;
                        if (currentcursor == dortBoyut + 1)
                            currentcursor = 1;
                        switch (currentcursor)
                        {
                            case 1:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[0, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 2:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[1, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 3:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[2, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 4:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[3, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 5:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[4, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 6:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[5, i, j, k];
                                        }
                                    }
                                }
                                break;
                            case 7:
                                for (int i = 0; i < cursor.GetLength(0); i++)
                                {
                                    for (int j = 0; j < cursor.GetLength(1); j++)
                                    {
                                        for (int k = 0; k < cursor.GetLength(2); k++)
                                        {
                                            cursor[i, j, k] = pieces[6, i, j, k];
                                        }
                                    }
                                }
                                break;
                        }
                        //gettingcursor(ref hidden_board, ref board, ref cursor_in_board, ref cursor, ref currentcursor);
                        break;

                    //-------------------------------------------------
                    // Cursor'ın Board İşlemleri
                    //-------------------------------------------------

                    case ConsoleKey.Spacebar:
                        control = false;
                        for (int i = 0; i < saved_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < saved_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < saved_board.GetLength(2); k++)
                                {
                                    if (saved_board[i, j, k] == currentcursor)
                                        control = true;
                                }
                            }
                        }
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] == currentcursor)
                                        control = true;
                                }
                            }
                        }
                        if (control == false)
                        {
                            for (int i = 0; i < cursor.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor.GetLength(2); k++)
                                    {
                                        cursor_in_board[i, 4 - j, k] = cursor[i, 2 - j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                        }
                        break;
                    case ConsoleKey.Backspace:
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                    {
                                        cursor_in_board[i, j, k] = 0;
                                        cursor_moves[currentcursor - 1, 0] = 0;
                                        cursor_moves[currentcursor - 1, 1] = 0;
                                        cursor_moves[currentcursor - 1, 2] = 0;
                                    }
                                    placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                                }
                            }
                        }
                        break;
                    case ConsoleKey.U:
                        control = true;
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    if (board[i, j, k] == -1)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            for (int i = 0; i < board.GetLength(0); i++)
                            {
                                for (int j = 0; j < board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < board.GetLength(2); k++)
                                    {
                                        saved_board[i, j, k] = board[i, j, k];
                                    }
                                }
                            }
                            for (int i = 0; i < board.GetLength(0); i++)
                            {
                                for (int j = 0; j < board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < board.GetLength(2); k++)
                                    {
                                        saved_hidden[i, j, k] = hidden_board[i, j, k];
                                    }
                                }
                            }
                            board_saved_poses[0] = board_x_pos;
                            board_saved_poses[1] = board_y_pos;
                            board_saved_poses[2] = board_z_pos;
                        }
                        break;
                    case ConsoleKey.J:
                        for (int i = 0; i < board.GetLength(0); i++)
                        {
                            for (int j = 0; j < board.GetLength(1); j++)
                            {
                                for (int k = 0; k < board.GetLength(2); k++)
                                {
                                    board[i, j, k] = saved_board[i, j, k];
                                    cursor_in_board[i, j, k] = 0;
                                    hidden_board[i, j, k] = saved_hidden[i, j, k];
                                    cursor_moves[currentcursor - 1, 0] = 0;
                                    cursor_moves[currentcursor - 1, 1] = 0;
                                    cursor_moves[currentcursor - 1, 2] = 0;
                                    board_x_pos = board_saved_poses[0];
                                    board_y_pos = board_saved_poses[1];
                                    board_z_pos = board_saved_poses[2];
                                }
                            }
                        }
                        break;
                    case ConsoleKey.NumPad1:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        control = false;
                                }
                            }
                        }
                        control1 = true;
                        for (int i = 0; i < hidden_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < hidden_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < hidden_board.GetLength(2); k++)
                                {
                                    if (hidden_board[i, j, k] == currentcursor)
                                        control1 = false;
                                }
                            }
                        }
                        if (control == false && control1 == true)
                        {
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        hidden_board[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                        }
                        else if (control1 == false)
                        {
                            for (int i = 0; i < hidden_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < hidden_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < hidden_board.GetLength(2); k++)
                                    {
                                        cursor_in_board[i, j, k] = hidden_board[i, j, k];
                                        if (hidden_board[i, j, k] == currentcursor)
                                            hidden_board[i, j, k] = 0;
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                        }
                        control = true;
                        break;
                    case ConsoleKey.P:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        counter = 1;
                                    if (cursor_in_board[i, j, k] != 0 && i == 4)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            int[,,] cursor_in_board_move = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        cursor_in_board_move[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        if (cursor_in_board_move[i, j, k] != 0)
                                            cursor_in_board[i + 1, j, k] = cursor_in_board_move[i, j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                            if (counter == 1)
                                cursor_moves[currentcursor - 1, 2]++;
                            counter = 0;
                        }
                        break;
                    case ConsoleKey.L:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        counter = 1;
                                    if (cursor_in_board[i, j, k] != 0 && i == 0)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            int[,,] cursor_in_board_move = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        cursor_in_board_move[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        if (cursor_in_board_move[i, j, k] != 0)
                                            cursor_in_board[i - 1, j, k] = cursor_in_board_move[i, j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                            if (counter == 1)
                                cursor_moves[currentcursor - 1, 2]--;
                            counter = 0;
                        }
                        break;
                    case ConsoleKey.LeftArrow:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        counter = 1;
                                    if (cursor_in_board[i, j, k] != 0 && k == 0)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            int[,,] cursor_in_board_move = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        cursor_in_board_move[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        if (cursor_in_board_move[i, j, k] != 0)
                                            cursor_in_board[i, j, k - 1] = cursor_in_board_move[i, j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                            if (counter == 1)
                                cursor_moves[currentcursor - 1, 0]--;
                            counter = 0;
                        }
                        break;
                    case ConsoleKey.RightArrow:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        counter = 1;
                                    if (cursor_in_board[i, j, k] != 0 && k == 4)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            int[,,] cursor_in_board_move = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        cursor_in_board_move[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        if (cursor_in_board_move[i, j, k] != 0)
                                            cursor_in_board[i, j, k + 1] = cursor_in_board_move[i, j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                            if (counter == 1)
                                cursor_moves[currentcursor - 1, 0]++;
                            counter = 0;
                        }
                        break;
                    case ConsoleKey.UpArrow:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        counter = 1;
                                    if (cursor_in_board[i, j, k] != 0 && j == 0)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            int[,,] cursor_in_board_move = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        cursor_in_board_move[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        if (cursor_in_board_move[i, j, k] != 0)
                                            cursor_in_board[i, j - 1, k] = cursor_in_board_move[i, j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                            if (counter == 1)
                                cursor_moves[currentcursor - 1, 1]++;
                            counter = 0;
                        }
                        break;
                    case ConsoleKey.DownArrow:
                        control = true;
                        for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                        {
                            for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                            {
                                for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                {
                                    if (cursor_in_board[i, j, k] != 0)
                                        counter = 1;
                                    if (cursor_in_board[i, j, k] != 0 && j == 4)
                                        control = false;
                                }
                            }
                        }
                        if (control == true)
                        {
                            int[,,] cursor_in_board_move = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        cursor_in_board_move[i, j, k] = cursor_in_board[i, j, k];
                                    }
                                }
                            }
                            cursor_in_board = new int[5, 5, 5];
                            for (int i = 0; i < cursor_in_board.GetLength(0); i++)
                            {
                                for (int j = 0; j < cursor_in_board.GetLength(1); j++)
                                {
                                    for (int k = 0; k < cursor_in_board.GetLength(2); k++)
                                    {
                                        if (cursor_in_board_move[i, j, k] != 0)
                                            cursor_in_board[i, j + 1, k] = cursor_in_board_move[i, j, k];
                                    }
                                }
                            }
                            placinginboard(ref board, ref saved_board, ref cursor_in_board, ref collision);
                            if (counter == 1)
                                cursor_moves[currentcursor - 1, 1]--;
                            counter = 0;
                        }
                        break;
                }
                Console.Clear();
            }
            Console.ReadLine();
        }
        static void upmove(ref int a, ref int b)
        {
            if (a % 10 == 2)
            {
                a++;
                b--;
                if (b > 10)
                    b = b - 10;
                else
                    b = b + 10;
            }
            else
            {
                a--;
                b++;
                if (a > 10)
                    a = a - 10;
                else
                    a = a + 10;
            }
        }
        static void downmove(ref int a, ref int b)
        {
            if (a % 10 == 2)
            {
                a++;
                b--;
                if (a > 10)
                    a = a - 10;
                else
                    a = a + 10;
            }
            else
            {
                a--;
                b++;
                if (b > 10)
                    b = b - 10;
                else
                    b = b + 10;
            }
        }
        static void leftmove(ref int a, ref int b)
        {
            if (a % 10 == 1)
            {
                a = a + 2;
                b = b - 2;
                if (a > 10)
                    a = a - 10;
                else
                    a = a + 10;
            }
            else
            {
                a = a - 2;
                b = b + 2;
                if (b > 10)
                    b = b - 10;
                else
                    b = b + 10;
            }
        }
        static void rightmove(ref int a, ref int b)
        {
            if (a % 10 == 1)
            {
                a = a + 2;
                b = b - 2;
                if (b > 10)
                    b = b - 10;
                else
                    b = b + 10;
            }
            else
            {
                a = a - 2;
                b = b + 2;
                if (a > 10)
                    a = a - 10;
                else
                    a = a + 10;
            }
        }
        static void clockmove(ref int a, ref int b)
        {
            if (a % 10 == 1)
            {
                a++;
                b--;
                if (a > 10)
                    a = a - 10;
                else
                    a = a + 10;
            }
            else
            {
                a--;
                b++;
                if (b > 10)
                    b = b - 10;
                else
                    b = b + 10;
            }
        }
        static void countermove(ref int a, ref int b)
        {
            if (a % 10 == 1)
            {
                a++;
                b--;
                if (b > 10)
                    b = b - 10;
                else
                    b = b + 10;
            }
            else
            {
                a--;
                b++;
                if (a > 10)
                    a = a - 10;
                else
                    a = a + 10;
            }
        }
        static void normalisation(ref int[,,] cursor)
        {
            bool control = false;
            int[,,] cursor_old = new int[3, 3, 3];
            while (control == false)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            cursor_old[i, j, k] = cursor[i, j, k];
                        }
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (cursor[i, j, k] != 0 && j == 2)
                                control = true;
                        }
                    }
                }
                if (control == false)
                {
                    cursor = new int[3, 3, 3];
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            for (int k = 0; k < 3; k++)
                            {
                                if (cursor_old[i, j, k] != 0)
                                    cursor[i, j + 1, k] = cursor_old[i, j, k];
                            }
                        }
                    }
                }
            }
            control = false;
            while (control == false)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            cursor_old[i, j, k] = cursor[i, j, k];
                        }
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (cursor[i, j, k] != 0 && i == 0)
                                control = true;
                        }
                    }
                }
                if (control == false)
                {
                    cursor = new int[3, 3, 3];
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            for (int k = 0; k < 3; k++)
                            {
                                if (cursor_old[i, j, k] != 0)
                                    cursor[i - 1, j, k] = cursor_old[i, j, k];
                            }
                        }
                    }
                }
            }
            control = false;
            while (control == false)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            cursor_old[i, j, k] = cursor[i, j, k];
                        }
                    }
                }
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            if (cursor[i, j, k] != 0 && k == 0)
                                control = true;
                        }
                    }
                }
                if (control == false)
                {
                    cursor = new int[3, 3, 3];
                    for (int i = 0; i < 3; i++)
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            for (int k = 0; k < 3; k++)
                            {
                                if (cursor_old[i, j, k] != 0)
                                    cursor[i, j, k - 1] = cursor_old[i, j, k];
                            }
                        }
                    }
                }
            }
        }
        static void placinginboard(ref int[,,] board, ref int[,,] saved_board, ref int[,,] cursor_in_board, ref int collision)
        {
            board = new int[5, 5, 5];
            for (int i = 0; i < board.GetLength(0); i++)
            {
                for (int j = 0; j < board.GetLength(1); j++)
                {
                    for (int k = 0; k < board.GetLength(2); k++)
                    {
                        if (saved_board[i, j, k] != 0 && cursor_in_board[i, j, k] == 0)
                            board[i, j, k] = saved_board[i, j, k];
                        else if (saved_board[i, j, k] == 0 && cursor_in_board[i, j, k] != 0)
                            board[i, j, k] = cursor_in_board[i, j, k];
                        else if (saved_board[i, j, k] != 0 && cursor_in_board[i, j, k] != 0)
                        {
                            board[i, j, k] = -1;
                            collision++;
                        }
                    }
                }
            }
        }
        //static void changingplaces(ref int[,,] board, ref int[,,] hidden_board, ref int[,] cursor_moves, ref int dortBoyut)
        //{
        //    for (int a = 1; a <= dortBoyut; a++)
        //    {
        //        int originx = 4, originy = 0, originz = 4;
        //        for (int i = 0; i < board.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < board.GetLength(1); j++)
        //            {
        //                for (int k = 0; k < board.GetLength(2); k++)
        //                {
        //                    if (board[i, j, k] == a)
        //                    {
        //                        if (originx > i)
        //                            originx = i;
        //                        if (originy < j)
        //                            originy = j;
        //                        if (originz > k)
        //                            originz = k;
        //                    }
        //                }
        //            }
        //        }
        //        for (int i = 0; i < hidden_board.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < hidden_board.GetLength(1); j++)
        //            {
        //                for (int k = 0; k < hidden_board.GetLength(2); k++)
        //                {
        //                    if (hidden_board[i, j, k] == a)
        //                    {
        //                        if (originx > i)
        //                            originx = i;
        //                        if (originy < j)
        //                            originy = j;
        //                        if (originz > k)
        //                            originz = k;
        //                    }
        //                }
        //            }
        //        }
        //        cursor_moves[a, 0] = originx;
        //        cursor_moves[a, 1] = 4 - originy;
        //        cursor_moves[a, 2] = originz;
        //    }
        //}
        //static void gettingcursor(ref int[,,] hidden_board, ref int[,,] board, ref int[,,] cursor_in_board, ref int[,,] cursor, ref int currentcursor)
        //{
        //    int originx = 4, originy = 0, originz = 4;
        //    bool control1 = true;
        //    for (int i = 0; i < board.GetLength(0); i++)
        //    {
        //        for (int j = 0; j < board.GetLength(1); j++)
        //        {
        //            for (int k = 0; k < board.GetLength(2); k++)
        //            {
        //                if (board[i, j, k] == currentcursor)
        //                    control1 = false;
        //            }
        //        }
        //    }
        //    if (control1 == false)
        //    {
        //        for (int i = 0; i < board.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < board.GetLength(1); j++)
        //            {
        //                for (int k = 0; k < board.GetLength(2); k++)
        //                {
        //                    if (board[i, j, k] == currentcursor)
        //                    {
        //                        cursor_in_board[i, j, k] = board[i, j, k];
        //                        if (originx > i)
        //                            originx = i;
        //                        if (originy < j)
        //                            originy = j;
        //                        if (originz > k)
        //                            originz = k;
        //                    }
        //                }
        //            }
        //        }
        //        for (int i = 0; i < cursor.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < cursor.GetLength(1); j++)
        //            {
        //                for (int k = 0; k < cursor.GetLength(2); k++)
        //                {
        //                    if (cursor_in_board[originx + i, originy + j, originz + k] == currentcursor)
        //                        cursor[i, j, k] = cursor_in_board[originx + i, originy + j, originz + k];
        //                }
        //            }
        //        }
        //    }
        //    bool control2 = true;
        //    for (int i = 0; i < hidden_board.GetLength(0); i++)
        //    {
        //        for (int j = 0; j < hidden_board.GetLength(1); j++)
        //        {
        //            for (int k = 0; k < hidden_board.GetLength(2); k++)
        //            {
        //                if (hidden_board[i, j, k] == currentcursor)
        //                    control2 = false;
        //            }
        //        }
        //    }
        //    if (control2 == false)
        //    {
        //        for (int i = 0; i < hidden_board.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < hidden_board.GetLength(1); j++)
        //            {
        //                for (int k = 0; k < hidden_board.GetLength(2); k++)
        //                {
        //                    if (hidden_board[i, j, k] == currentcursor)
        //                    {
        //                        cursor_in_board[i, j, k] = hidden_board[i, j, k];
        //                        if (originx > i)
        //                            originx = i;
        //                        if (originy < j)
        //                            originy = j;
        //                        if (originz > k)
        //                            originz = k;
        //                    }
        //                }
        //            }
        //        }
        //        for (int i = 0; i < cursor.GetLength(0); i++)
        //        {
        //            for (int j = 0; j < cursor.GetLength(1); j++)
        //            {
        //                for (int k = 0; k < cursor.GetLength(2); k++)
        //                {
        //                    if (hidden_board[originx + i, originy + j, originz + k] == currentcursor)
        //                        cursor[i, j, k] = hidden_board[originx + i, originy + j, originz + k];
        //                }
        //            }
        //        }
        //    }
        //}
    }
}
