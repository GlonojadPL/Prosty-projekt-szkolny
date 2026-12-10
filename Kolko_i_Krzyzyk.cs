using System;

public class Game
{
    private string[,] squares;
    private string player1;
    private string player2;

    public Game()
    {
        squares = new string[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                squares[i, j] = " ";
        player1 = "player1";
        player2 = "player2";
    }

    public Game(string p1, string p2)
    {
        squares = new string[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                squares[i, j] = " ";
        player1 = p1;
        player2 = p2;
    }

    public string getPlayer1()
    {
        return player1;
    }

    public string getPlayer2()
    {
        return player2;
    }

    public string getSquare(int a, int b)
    {
        return squares[a, b];
    }

    public void setSquare(int a, int b, int move)
    {
        string m;
        if (move % 2 == 1)
            m = "X";
        else
            m = "O";
        squares[a, b] = m;
    }
}

public class destroyMicroslop
{
    public static void manual()
    {
        Console.WriteLine("\n--------------------------------------------------------------\n");
        Console.WriteLine();
        Console.WriteLine(" X |   |   ");
        Console.WriteLine("---+---+---");
        Console.WriteLine("   |   |   ");
        Console.WriteLine("---+---+---");
        Console.WriteLine("   | O |   ");
        Console.Write("\nkażde pole jest oznaczone dwoma numerami od 1 do 3 , najpierw podaje sie\n" +
            "numer wiersza, a pozniej numer kolumny (np. pole, w ktorym obecnie jest\n" +
            "wstawiony X bedzie sie znajdowalo w wierszu 1 i kolumnie 1,\n" +
            "a O bedzie w wierszu 3 i kolumnie 2) \n\n");
        Console.WriteLine("\n--------------------------------------------------------------\n");
    }

    public static void play()
    {
        Console.WriteLine("\n--------------------------------------------------------------\n");
        Console.WriteLine("podaj nazwe 1 gracza:");
        string p1 = Console.ReadLine();
        Console.WriteLine("podaj nazwe 2 gracza:");
        string p2 = Console.ReadLine();
        Game g = new Game(p1, p2);
        for (int i = 1; i <= 9; i++)
        {
            Console.Write("\nruch: ");
            if (i % 2 == 1)
                Console.Write(g.getPlayer1());
            else
                Console.Write(g.getPlayer2());
            Console.WriteLine();
            Console.WriteLine(" " + g.getSquare(0, 0) + " | " + g.getSquare(0, 1) + " | " + g.getSquare(0, 2) + " ");
            Console.WriteLine("---+---+---");
            Console.WriteLine(" " + g.getSquare(1, 0) + " | " + g.getSquare(1, 1) + " | " + g.getSquare(1, 2) + " ");
            Console.WriteLine("---+---+---");
            Console.WriteLine(" " + g.getSquare(2, 0) + " | " + g.getSquare(2, 1) + " | " + g.getSquare(2, 2) + " ");
            Console.WriteLine("\npodaj numer wiersza: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("\npodaj numer kolumny: ");
            int b = Convert.ToInt32(Console.ReadLine());
            a -= 1;
            b -= 1;
            if (a < 0 || b < 0 || a >= 3 || b >= 3)
            {
                Console.WriteLine("niepoprawna pozycja");
                i--;
                continue;
            }
            if (g.getSquare(a, b) == "X" || g.getSquare(a, b) == "O")
            {
                Console.WriteLine("to miejsce jest juz zajete");
                i--;
                continue;
            }
            g.setSquare(a, b, i);
            bool win = false;
            string whoWon = "";
            if (i >= 5)
            {
                string player;
                if (i % 2 == 1)
                    player = g.getPlayer1();
                else
                    player = g.getPlayer2();
                for (int j = 0; j < 3; j++)
                {
                    if (g.getSquare(0, j) == "X" || g.getSquare(0, j) == "O")
                        if (g.getSquare(0, j) == g.getSquare(1, j) && g.getSquare(1, j) == g.getSquare(2, j))
                        {
                            Console.WriteLine("wygral " + player + "!");
                            win = true;
                            whoWon = player;
                            break;
                        }
                    if (g.getSquare(j, 0) == "X" || g.getSquare(j, 0) == "O")
                        if (g.getSquare(j, 0) == g.getSquare(j, 1) && g.getSquare(j, 1) == g.getSquare(j, 2))
                        {
                            Console.WriteLine("wygral " + player + "!");
                            win = true;
                            whoWon = player;
                            break;
                        }
                    if (g.getSquare(1, 1) == "X" || g.getSquare(1, 1) == "O")
                    {
                        if (g.getSquare(0, 0) == g.getSquare(1, 1) && g.getSquare(1, 1) == g.getSquare(2, 2))
                        {
                            Console.WriteLine("wygral " + player + "!");
                            win = true;
                            whoWon = player;
                            break;
                        }
                        if (g.getSquare(2, 0) == g.getSquare(1, 1) && g.getSquare(1, 1) == g.getSquare(0, 2))
                        {
                            Console.WriteLine("wygral " + player + "!");
                            win = true;
                            whoWon = player;
                            break;
                        }
                    }
                }
            }
            if (i == 9 && !win)
            {
                Console.WriteLine("remis");
                whoWon = "remis";
            }
            if (win)
            {
                Console.WriteLine();
                Console.WriteLine(" " + g.getSquare(0, 0) + " | " + g.getSquare(0, 1) + " | " + g.getSquare(0, 2) + " ");
                Console.WriteLine("---+---+---");
                Console.WriteLine(" " + g.getSquare(1, 0) + " | " + g.getSquare(1, 1) + " | " + g.getSquare(1, 2) + " ");
                Console.WriteLine("---+---+---");
                Console.WriteLine(" " + g.getSquare(2, 0) + " | " + g.getSquare(2, 1) + " | " + g.getSquare(2, 2) + " ");
            }
            if (win || i == 9)
            {
                int toFile = 2;
                do
                {
                    Console.WriteLine("\nchcesz zapisac wynik do pliku?\n0 - nie\n1 - tak");
                    toFile = Convert.ToInt32(Console.ReadLine());
                    if (toFile == 0) break;
                    else if (toFile == 1)
                    {
                        Console.WriteLine("podaj nazwe pliku");
                        string file = Console.ReadLine();
                        using (StreamWriter wt = new StreamWriter(file + ".txt"))
                        {
                            wt.WriteLine("--------------------------------------------------------------\n");
                            wt.WriteLine("partia: ");
                            wt.WriteLine(g.getPlayer1() + " vs " + g.getPlayer2() + "\n");
                            if (whoWon == "remis")
                                wt.WriteLine("REMIS\n");
                            else
                                wt.WriteLine("WYGRAL " + whoWon + "!\n");
                            wt.WriteLine(" " + g.getSquare(0, 0) + " | " + g.getSquare(0, 1) + " | " + g.getSquare(0, 2) + " ");
                            wt.WriteLine("---+---+---");
                            wt.WriteLine(" " + g.getSquare(1, 0) + " | " + g.getSquare(1, 1) + " | " + g.getSquare(1, 2) + " ");
                            wt.WriteLine("---+---+---");
                            wt.WriteLine(" " + g.getSquare(2, 0) + " | " + g.getSquare(2, 1) + " | " + g.getSquare(2, 2) + " ");
                            wt.WriteLine("\n--------------------------------------------------------------");
                        }
                        break;
                    }
                } while (toFile != 0 || toFile != 1);
                break;
            }
        }
        Console.WriteLine("\n--------------------------------------------------------------\n");
    }

    public static void Main(string[] args)
    {
        int a = 0;
        do
        {
            Console.Write("0 - wylacz program\n1 - graj\n2 - instrukcja\n");
            a = Convert.ToInt32(Console.ReadLine());
            switch (a)
            {
                case 0: break;
                case 1:
                    play();
                    break;
                case 2:
                    manual();
                    break;
                default:
                    a = 1;
                    Console.WriteLine("\nNieznana komenda\n");
                    break;
                    // 3 - ranking
            }
        } while (a != 0);
    }
}
