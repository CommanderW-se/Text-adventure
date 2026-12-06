using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Newtonsoft.Json;
using System.Security.Cryptography.X509Certificates;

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
    public class Building
    {
        public string Name { get; set; }
        public int Cost { get; set; }
        public string Type { get; set; } // like helaing ect
        public string ForType { get; set; } // like beast and ather tings
        public int Incrument {  get; set; }

        public Building(string name, int cost, string type, string fortype, int incrument)
        {
            Name = name;
            Cost = cost;
            Type = type;
            ForType = fortype;
            Incrument = incrument;
        }
        public void Print()
        {
            Console.WriteLine("==================================");
            Console.WriteLine($"Building name: {Name}");
            Console.WriteLine($"       Cost:{Cost}");
            Console.WriteLine($"       Type:{Type}");
            Console.WriteLine($"Friend type:{ForType}");
            Console.WriteLine($"     Amount:{Incrument}");
            Console.WriteLine("==================================");
        }

    }
    
    public class Caracter
    {
        public string Name {  get; set; }
        public int Hp { get; set; }
        public double Coziness { get; set; }
        public List<Friend> Friends { get; set; }
        public int Level { get; set; }
        public int Xp { get; set; }
        public Equpment[] Equpment { get; set; }
        public List<Building> Built {  get; set; }
        public int Money { get; set; }
        public Caracter(string name, int hp, double coziness, int level, Equpment[] equpment, int xp = 0, List<Building> built = null, int money = 10)
        {
            Name = name;
            Hp = hp;
            Coziness = coziness;
            Level = level;
            Friends = new List<Friend>();
            Equpment = equpment;
            Xp = xp;
            Built = built ?? new List<Building>();
            Money = money;
        }
        static int GetNumber(int min, int max)
        {
            while (true)
            {
                Console.Write("> ");

                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    if (number >= min && number <= max)
                    {
                        return number;
                    }
                }

                Console.WriteLine($"Enter a number between {min} and {max}.");
            }
        }
        public void AddFriend(Friend f)
        {
            if (Built != null)
            {
                foreach (Building b in Built)
                {
                    if (f.Type == b.ForType)
                    {
                        switch (b.Type)
                        {
                            case "healing":
                                {
                                    f.Healing += b.Incrument;
                                    break;
                                }
                        }
                    }
                }
            } 
            Friends.Add(f);
        } 
        public void NewBuilding(Building built)
        {
            bool non = true;
            foreach(Friend friend in Friends)
            {
                if (friend.Type == built.ForType)
                {
                    switch (built.Type)
                    {
                        case "healing":
                            {
                                friend.Healing += built.Incrument;
                                non = false;
                                break;
                            }
                    }
                }
            }
            if (non) Console.WriteLine("No walid friends to upgrade");
            else
            {
                Console.WriteLine("Building built and friends powerd up.");
                Built.Add(built);
            }
        }
        public int Use()
        {
            int ret = 0;
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"{i+1}) {Equpment[i].Name}");
            }
            int v = GetNumber(1, 3);
            
            Console.WriteLine();
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"{i+1}) {Equpment[v-1].Use[i]}");
            }
            int b = GetNumber(1, 3);
            ret = Equpment[v - 1].Damage[b-1]*Level;
            return ret;
            }
        public void LevelUpC()
        {
            if (Xp >= Level*10)
            {
                Xp = 0;
                Level += 1;
                Console.Clear();
                Console.WriteLine($"You leveled up to {Level}. \n Nex level {Xp}/{Level*10} Xp.");
            }
        }
    }
    
    
    public class Enemy
    {
        public string Name { get; set; }
        public int Hp { get; set; }
        public int Level { get; set; }
        public string Type { get; set; }
        public int Damage { get; set; }
        public Enemy(string name, int hp,int damage, int level, string type)
        {
            Name = name;
            Hp = hp;
            Level = level;
            Type = type;
            Damage = damage;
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
    public class Friend
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public string Type { get; set; }
        public int Healing { get; set; }
        public Enemy Usedtobee { get; set; }

        public Friend(string name, int level, string type, int healing ,Enemy usedtobee)
        {
            Name = name;
            Level = level;
            Type = type;
            Healing = healing;
            Usedtobee = usedtobee;
        }
        public void Print()
        {
            Console.WriteLine($" Name: {Name} \n Level: {Level} \n Type: {Type} \n Healing: {Healing} \n Used to bee: {Usedtobee}");
        }
    }
    internal class Program
    {
        static Random random = new Random();
        static List<Enemy> enemys { get; set; }
        static Caracter You { get; set; }
        static int dificulty { get; set;  }
        static List<Building> AwalabelBuildings { get; set; }
        static List<Building> LoadedB {  get; set; }

        static int GetNumber(int min, int max)
        {
            while (true)
            {
                Console.Write("> ");

                if (int.TryParse(Console.ReadLine(), out int number))
                {
                    if (number >= min && number <= max)
                    {
                        return number;
                    }
                }

                Console.WriteLine($"Enter a number between {min} and {max}.");
            }
        }

        static void Batle(List<Enemy> enemys)
        {
            Enemy eny = enemys[random.Next(0,enemys.Count())];
            bool run = true;
            while (run)
            {
                Console.Clear();
                Console.WriteLine($"{You.Name}: {You.Hp} Hp ; {You.Xp}/{You.Level*10} Xp; Money:{You.Money} {eny.Name, 15}: {eny.Hp}");
                Console.WriteLine("What tool do you wnat to use?");
                eny.Hp = eny.Hp - You.Use();
                if ("frendly" == eny.Tame())
                {
                    Console.WriteLine($"The {eny.Name} got tamed.");
                    Friend f = new Friend(eny.Name, eny.Level, eny.Type, eny.Damage, eny);
                    You.AddFriend(f);
                    Console.WriteLine($"You gaine {eny.Level * eny.Damage* You.Coziness} Xp");
                    You.Xp += Convert.ToInt32(eny.Level * eny.Damage * You.Coziness);
                    You.Money += eny.Level * 2;
                    You.LevelUpC();
                    run = false;
                    Console.ReadLine();
                }
                else
                {
                    You.Hp -=  (eny.Damage + dificulty);
                }
                if (You.Hp <= 0)
                {
                    Console.WriteLine("You died.");
                    run = false;
                }
            }
            
        }
        static void Refereshbuilding()
        {
            if (AwalabelBuildings != null) AwalabelBuildings.Clear();
            else AwalabelBuildings = new List<Building>();
            foreach (Building b in LoadedB)
            {
                bool loaded = false;
                if (You.Built != null)
                {
                    foreach (Building built in You.Built)
                    {
                        if (built.Name == b.Name) loaded = true;
                    }
                }
                if (AwalabelBuildings != new List<Building>())
                {
                    foreach (Building built in AwalabelBuildings)
                    {
                        if (built.Type == b.Type && built.ForType == b.ForType) loaded = true;
                    }
                }
                if (!loaded && AwalabelBuildings.Count != 3)
                {
                    AwalabelBuildings.Add(b);
                }
            }
        }
        static void build()
        {
            Refereshbuilding();
            Console.WriteLine($"Money: {You.Money}");
            foreach (Building b in AwalabelBuildings)
            {
                b.Print();
            }
            Console.WriteLine("Wich one do you want to build?(4-none)");
            int v = GetNumber(1,4);
            switch(v)
            {
                case 1:
                    {
                        if (AwalabelBuildings[0].Cost <= You.Money)
                        {
                            You.Money -= AwalabelBuildings[0].Cost;
                            You.NewBuilding(AwalabelBuildings[0]);
                            AwalabelBuildings.Remove(AwalabelBuildings[0]);
                        }
                        else
                        {
                            Console.WriteLine("You dont have the founds to buld this.");
                        }

                        break;
                    }
                case 2:
                    {
                        if (AwalabelBuildings[1].Cost <= You.Money)
                        {
                            You.NewBuilding(AwalabelBuildings[1]);
                            You.Money -= AwalabelBuildings[1].Cost;
                            AwalabelBuildings.Remove(AwalabelBuildings[1]);
                        }
                        else
                        {
                            Console.WriteLine("You dont have the founds to buld this.");
                        }
                        break;
                    }
                case 3:
                    {
                        if (AwalabelBuildings[2].Cost <= You.Money)
                        {
                            You.NewBuilding(AwalabelBuildings[2]);
                            You.Money -= AwalabelBuildings[2].Cost;
                            AwalabelBuildings.Remove(AwalabelBuildings[2]);
                        }
                        else
                        {
                            Console.WriteLine("You dont have the founds to buld this.");
                        }
                        break;
                    }
            }
            Console.ReadLine();
        }
        static void Camp()
        {
            Console.Clear();
            Console.WriteLine("Hi adwenturer. \n Do you need rest or anything else?");
            Console.WriteLine("1) Sleep");
            Console.WriteLine("2) Build");
            Console.WriteLine("3) Save");
            int v = GetNumber(1,3);
            bool saved = false;
            do
            {
                switch (v)
                {
                    case 1:
                        {
                            Console.WriteLine("Rest whell my friend.");
                            You.Coziness += 0.1;
                            Healing();
                            Console.ReadLine();
                            break;
                        }
                    case 2:
                        {
                            build();
                            break;
                        }
                    case 3:
                        {
                            string json = JsonConvert.SerializeObject(You, Formatting.Indented);
                            File.WriteAllText("save.json", json);
                            Console.WriteLine("Sucsesfully saved your game.");
                            Console.ReadLine();
                            break;
                        }
                }
            }
            while (saved);
        }
        static void Healing()
        {
            Console.WriteLine("Rest adventurer all of your friends are here.");
            foreach (Friend friend in You.Friends)
            {
                Console.WriteLine($"Got healed for {friend.Healing} from {friend.Name}");
                You.Hp += Convert.ToInt32((friend.Healing * You.Coziness)/dificulty);
            }
           Console.WriteLine("Are you ready to continue?");
        }
        static int MainMenu()
        {
            Console.Clear();
            Console.WriteLine("$$$$$$$$\\                    $$\\                           $$\\                                 $$\\                                   \r\n\\__$$  __|                   $$ |                          $$ |                                $$ |                                  \r\n   $$ | $$$$$$\\  $$\\   $$\\ $$$$$$\\          $$$$$$\\   $$$$$$$ |$$\\    $$\\  $$$$$$\\  $$$$$$$\\ $$$$$$\\   $$\\   $$\\  $$$$$$\\   $$$$$$\\  \r\n   $$ |$$  __$$\\ \\$$\\ $$  |\\_$$  _|         \\____$$\\ $$  __$$ |\\$$\\  $$  |$$  __$$\\ $$  __$$\\\\_$$  _|  $$ |  $$ |$$  __$$\\ $$  __$$\\ \r\n   $$ |$$$$$$$$ | \\$$$$  /   $$ |           $$$$$$$ |$$ /  $$ | \\$$\\$$  / $$$$$$$$ |$$ |  $$ | $$ |    $$ |  $$ |$$ |  \\__|$$$$$$$$ |\r\n   $$ |$$   ____| $$  $$<    $$ |$$\\       $$  __$$ |$$ |  $$ |  \\$$$  /  $$   ____|$$ |  $$ | $$ |$$\\ $$ |  $$ |$$ |      $$   ____|\r\n   $$ |\\$$$$$$$\\ $$  /\\$$\\   \\$$$$  |      \\$$$$$$$ |\\$$$$$$$ |   \\$  /   \\$$$$$$$\\ $$ |  $$ | \\$$$$  |\\$$$$$$  |$$ |      \\$$$$$$$\\ \r\n   \\__| \\_______|\\__/  \\__|   \\____/        \\_______| \\_______|    \\_/     \\_______|\\__|  \\__|  \\____/  \\______/ \\__|       \\_______|\r\n                                                                                                                                     ");
            Console.WriteLine("1) Start");
            Console.WriteLine("2) Load");
            Console.WriteLine("3) Setings");
            Console.WriteLine("4) Exit");
            return GetNumber(1, 4);
        }
        static void Setting()
        {
            Console.Clear();
            Console.WriteLine("Wecome to settings. I hope you found what you need.");
            Console.WriteLine("1) Sound");
            Console.WriteLine("2) Dificulty");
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
            Console.ReadLine();
            return name;
        }

        static void Main(string[] args)
        {

            enemys = JsonConvert.DeserializeObject<List<Enemy>>(File.ReadAllText("enemys.json"));
            LoadedB = JsonConvert.DeserializeObject<List<Building>>(File.ReadAllText("buildings.json"));
            dificulty = 3;
            bool run = true;
            do
            {
                try
                {
                    switch (MainMenu())
                    {
                        case 1:
                            {
                                Equpment[] eq = new Equpment[] { new Equpment("Hand", new int[] { 2, 3, 4 }, new string[] { "Pet", "Hug", "Ticle" }), new Equpment("Hand", new int[] { 2, 3, 4 }, new string[] { "Pet", "Hug", "Ticle" }), new Equpment("Ball", new int[] { 10, 3, 2 }, new string[] { "Trow", "Put down", "Roll" }) };
                                You = new Caracter(CaracterCreation(), 10, 1, 1, eq);
                                bool alive = true;
                                while (alive)
                                {
                                    try
                                    {
                                        List<Enemy> awalabel = new List<Enemy>();
                                        foreach (Enemy enemy in enemys)
                                        {
                                            if (enemy.Level <= You.Level) awalabel.Add(enemy);
                                        }
                                        Batle(awalabel);
                                        if (You.Hp > 0)
                                        {
                                            Healing();
                                            Console.ReadLine();
                                        }
                                        else alive = false;
                                        if (You.Xp == 0) Camp();

                                    }
                                    catch (Exception e)
                                    {
                                        Console.WriteLine($"Try using a valid nunber.");
                                        Console.ReadLine();
                                    }
                                }
                                break;
                            }
                        case 2:
                            {
                                bool load = false;
                                try
                                {
                                    You = JsonConvert.DeserializeObject<Caracter>(File.ReadAllText("save.json"));
                                    load = true;
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine("No saved data found.");
                                }
                                if (load)
                                {
                                    bool alive = true;
                                    while (alive)
                                    {
                                        try
                                        {
                                            List<Enemy> awalabel = new List<Enemy>();
                                            foreach (Enemy enemy in enemys)
                                            {
                                                if (enemy.Level <= You.Level) awalabel.Add(enemy);
                                            }
                                            Batle(awalabel);
                                            if (You.Hp > 0)
                                            {
                                                Healing();
                                                Console.ReadLine();
                                            }
                                            else alive = false;
                                            if (You.Xp == 0) Camp();

                                        }
                                        catch (Exception e)
                                        {
                                            Console.WriteLine("Try using a valid nunber.");
                                        }
                                    }
                                }
                                break;
                            }
                        case 3:
                            {
                                Setting();
                                int v = GetNumber(1, 3);
                                switch (v)
                                {
                                    case 2:
                                        {
                                            Console.Clear();
                                            Console.WriteLine("What dificulty yo wan't to play at?");
                                            Console.WriteLine("1) Easy");
                                            Console.WriteLine("2) Normal (Default)");
                                            Console.WriteLine("3) Hard");
                                            int g = Convert.ToInt32(Console.ReadLine());
                                            switch(g)
                                            {
                                                case 1 :
                                                    {
                                                        Console.WriteLine("Dificulti set Easy");
                                                        dificulty = 1;
                                                        break;
                                                    }
                                                case 2:
                                                    {
                                                        Console.WriteLine("Dificulty set Normal");
                                                        dificulty = 3;
                                                        break;
                                                    }
                                                case 3:
                                                    {
                                                        Console.WriteLine("Dificulty set Hard");
                                                        dificulty = 6;
                                                        break;
                                                    }
                                            }
                                            break;
                                        }
                                }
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