using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Text_adventure
{
    public class Caracter
    {
        static string Name {  get; set; }
        static int Hp { get; set; }
        static int Coziness { get; set; }
        static int Level { get; set; }
        static List<string> Equpment { get; set; }
        public Caracter(string name, int hp, int coziness, int level, List<string> equpment)
        {
            Name = name;
            Hp = hp;
            Coziness = coziness;
            Level = level;
            Equpment = equpment;
        }
    }
    internal class Program
    {
        
        static int MainMenu()
        {
            Console.Clear();
            Console.WriteLine("$$$$$$$$\\                    $$\\                           $$\\                                 $$\\                                   \r\n\\__$$  __|                   $$ |                          $$ |                                $$ |                                  \r\n   $$ | $$$$$$\\  $$\\   $$\\ $$$$$$\\          $$$$$$\\   $$$$$$$ |$$\\    $$\\  $$$$$$\\  $$$$$$$\\ $$$$$$\\   $$\\   $$\\  $$$$$$\\   $$$$$$\\  \r\n   $$ |$$  __$$\\ \\$$\\ $$  |\\_$$  _|         \\____$$\\ $$  __$$ |\\$$\\  $$  |$$  __$$\\ $$  __$$\\\\_$$  _|  $$ |  $$ |$$  __$$\\ $$  __$$\\ \r\n   $$ |$$$$$$$$ | \\$$$$  /   $$ |           $$$$$$$ |$$ /  $$ | \\$$\\$$  / $$$$$$$$ |$$ |  $$ | $$ |    $$ |  $$ |$$ |  \\__|$$$$$$$$ |\r\n   $$ |$$   ____| $$  $$<    $$ |$$\\       $$  __$$ |$$ |  $$ |  \\$$$  /  $$   ____|$$ |  $$ | $$ |$$\\ $$ |  $$ |$$ |      $$   ____|\r\n   $$ |\\$$$$$$$\\ $$  /\\$$\\   \\$$$$  |      \\$$$$$$$ |\\$$$$$$$ |   \\$  /   \\$$$$$$$\\ $$ |  $$ | \\$$$$  |\\$$$$$$  |$$ |      \\$$$$$$$\\ \r\n   \\__| \\_______|\\__/  \\__|   \\____/        \\_______| \\_______|    \\_/     \\_______|\\__|  \\__|  \\____/  \\______/ \\__|       \\_______|\r\n                                                                                                                                     ");
            Console.WriteLine("1) Start");
            Console.WriteLine("2) Load");
            Console.WriteLine("3) Setings");
            Console.WriteLine("4) Exit");
            Console.Write("> ");
            return Convert.ToInt32(Console.ReadLine());
        }
        static void Setting()
        {
            Console.Clear();
            Console.WriteLine("Wecome to settings. I hope you found what you need.");
            Console.WriteLine("1) Sound");
            Console.WriteLine("2) Style");
            Console.WriteLine("3) Light");
        }
        static string CaracterCreation()
        {
            Console.Clear();
            Console.WriteLine("Oh. You are awake. Can you tell me your name?");
            Console.Write("> ");
            string name = Console.ReadLine();
            Console.WriteLine($"Welcome {name}. I don't know where you came from but you were knocked out when I foundyou.");
            Console.WriteLine("I brougth you to my litle home. We are in the forest of Safe Haven. I hope I anserd all of your questions.");
            return name;       
        }
        
        static void Main(string[] args)
        {
            bool run = true;

            do
            {
                try
                {
                    switch(MainMenu())
                    {
                        case 1:
                            {
                                List<string> eq = new List<string>();
                                eq.Add("hand");
                                Caracter you = new Caracter(CaracterCreation(), 10, 20, 0, eq);
                                break;
                            }
                        case 3:
                            {
                                Setting();
                                break;
                            }
                        case 4:
                            {
                                Console.WriteLine("I hope you will return. By....");
                                run = false;
                                break;
                            }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("Try using a valid nunber.");
                }
                Console.ReadLine();
            }
            while (run);
            
        }
    }
}
