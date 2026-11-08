using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Text_adventure
{
    public class Equpment
    {
        public string Name { get; set; }
        public int[] Damage { get; set; }
        public string[] Use {  get; set; }
        public Equpment(string name, int[] damage, string[] use)
        {
            Name = name;
            Damage = damage;
            Use = use; 
        }
    }
    public class Caracter
    {
        static string Name {  get; set; }
        static int Hp { get; set; }
        static int Coziness { get; set; }
        static int Level { get; set; }
        public Equpment[] Equpment { get; set; }
        public Caracter(string name, int hp, int coziness, int level, Equpment[] equpment)
        {
            Name = name;
            Hp = hp;
            Coziness = coziness;
            Level = level;
            Equpment = equpment;
        }
        public int Use()
        {
            int ret = 0;
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"{i}) {Equpment[i]}");
            }
            Console.Write("> ");
            int v = Convert.ToInt32(Console.ReadLine());
            switch(v)
            {
                case 1:
                    {
                        Console.WriteLine();
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine($"{i}) {Equpment[1].Use[i]}");
                        }
                        Console.Write("> ");
                        int b = Convert.ToInt32(Console.ReadLine());
                        switch(b)
                        {
                            case 1:
                                {
                                    ret = Equpment[1].Damage[1];
                                    break;
                                }
                            case 2:
                                {
                                    ret = Equpment[1].Damage[2];
                                    break;
                                }
                            case 3:
                                {
                                    ret = Equpment[1].Damage[3];
                                    break;
                                }
                        }
                        break;  
                    }
                case 2:
                    {
                        Console.WriteLine();
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine($"{i}) {Equpment[2].Use[i]}");
                        }
                        Console.Write("> ");
                        int b = Convert.ToInt32(Console.ReadLine());
                        switch (b)
                        {
                            case 1:
                                {
                                    ret = Equpment[2].Damage[1];
                                    break;
                                }
                            case 2:
                                {
                                    ret = Equpment[2].Damage[2];
                                    break;
                                }
                            case 3:
                                {
                                    ret = Equpment[2].Damage[3];
                                    break;
                                }
                        }
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine();
                        for (int i = 0; i < 3; i++)
                        {
                            Console.WriteLine($"{i}) {Equpment[3].Use[i]}");
                        }
                        Console.Write("> ");
                        int b = Convert.ToInt32(Console.ReadLine());
                        switch (b)
                        {
                            case 1:
                                {
                                    ret = Equpment[3].Damage[1];
                                    break;
                                }
                            case 2:
                                {
                                    ret = Equpment[3].Damage[2];
                                    break;
                                }
                            case 3:
                                {
                                    ret = Equpment[3].Damage[3];
                                    break;
                                }
                        }
                        break;
                    }
            }
            return 1;
        }
    }
    public class Enemy
    {
        static string Name { get; set; }
        static int Hp { get; set; }
        static int Level { get; set; }
        static string Type { get; set; }
        public Enemy(string name, int hp, int level, string type)
        {
            Name = name;
            Hp = hp;
            Level = level;
            Type = type;
        }
        public string Tame()
        {
            string a = "";
            if (Hp <= 0)
            {
                a = "frendly";
            }
            return a;
        }
    }
    internal class Program
    {
        static Caracter You {  get; set; }

        static void Batle(Enemy eny)
        {
            Console.Clear();
            Console.WriteLine("What tool do you wnat to do?");
            
        }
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
                                Equpment[] eq = new Equpment[] { new Equpment("Hand", new int[] { 2, 3, 4 }, new string[] { "Pet", "Hug", "Ticle" }), new Equpment("Hand", new int[] { 2, 3, 4 }, new string[] { "Pet", "Hug", "Ticle" }), new Equpment("Hand", new int[] { 2, 3, 4 }, new string[] { "Pet", "Hug", "Ticle" }) };
                                You = new Caracter(CaracterCreation(), 10, 20, 0, eq);
                                You.Use();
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
