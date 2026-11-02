using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace Text_adventure
{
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
        
        static void Main(string[] args)
        {
            bool run = true;

            do
            {
                try
                {
                    switch(MainMenu())
                    {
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
