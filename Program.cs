using System.Diagnostics;
using System.Globalization;

namespace freedomexe_Prototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Freedom.exe // v0.1";
            Console.WriteLine("Freedom.exe // v0.1");
            Console.WriteLine("Kernel loading");
            Console.WriteLine("Kernel loaded. Freedom.exe is running");
            Console.WriteLine("Enter your username");
            string playerName = Console.ReadLine();

            int maxRam = 1024;
            int currentRam = 0;
            double traceLevel = 0.0;
            int credits = 5000;

            List<string> exploits = new List<string>();
            exploits.Add("Ping-Flood");
            exploits.Add("SQL-Injector");


            bool isRunning = true;
            Random random = new Random();

            Console.WriteLine("Hello, " + playerName);
            DrawStatus(currentRam, traceLevel, credits, exploits);


            while (isRunning)
            {

                if (traceLevel >= 100.0 )
                {
                    Console.WriteLine("[CRITICAL ERROR] TRACE LEVEL REACHED 100%!\n[SYSTEM] Signal localized by countermeasures. Connection severed.");
                    isRunning = false;
                    continue; // Skip the rest of the loop and exit
                }

                Console.WriteLine("\n");
                Console.WriteLine("Chose the command");
                Console.WriteLine("------------------------");
                Console.WriteLine("1. Connect to the node");
                Console.WriteLine("2. Status");
                Console.WriteLine("3. Darknet Market");
                Console.WriteLine("4. Exit");
                Console.Write("\n> ");
                int choice = Convert.ToInt32(Console.ReadLine());


                switch (choice)
                {
                    case 1:
                        if (currentRam < 60)
                        {
                            Console.WriteLine("[ERROR] Insufficient RAM to initiate connection. Please install a RAM-Booster or free up memory.");
                            break;
                        }
                        else
                        {
                            RunHackSequence(random.Next(1, 10), ref credits, ref traceLevel, ref currentRam);
                        }
                        break;

                    case 2:
                        DrawStatus(currentRam, traceLevel, credits, exploits);

                        
                        break;

                    case 3:
                        DarknetMarket(ref credits, ref traceLevel, ref currentRam, exploits);
                        break;

                    case 4:
                        Console.WriteLine("[SYSTEM] Ending session... \n Connection unmounted.");
                        isRunning = false;
                        break;

                    default:
                        Console.WriteLine("Unknown command");
                        break;

                }
            }



            // Console.ReadKey();

        }
        static void DrawStatus(int currentRam, double traceLevel, int credits, List <string>exploits) 
        {
            Console.WriteLine("------------------------");
            Console.WriteLine("STATS:");
            Console.WriteLine("RAM: " + currentRam);
            Console.WriteLine("Trace Level: " + traceLevel + "%");
            Console.WriteLine("Credits: " + credits);
            Console.WriteLine("--- INSTALLED EXPLOITS ---");
            foreach (string exploit in exploits)
            {
                Console.WriteLine("- " + exploit);
            }
            Console.WriteLine("------------------------");
        }

        static void RunHackSequence(int targetPort, ref int credits, ref double traceLevel, ref int currentRam) 
        {
            //bool isGuessed = false;

            
                Console.WriteLine("[SCANNING] Target node locked: Arasaka_Subnet_01.\n[ICE-BREAKER] Initiating port brute-force sequence...");


                for (int i = 0; i < 3; i++)
                {
                    Console.Write("[ATTEMPT " + (i + 1) + "/3] Enter target port (1-10): ");
                    int answer = Convert.ToInt32(Console.ReadLine());
                    if (answer == targetPort)
                    {
                       // isGuessed = true;
                        credits += 500;
                        traceLevel += 5.0;
                        Console.WriteLine("[ACCESS GRANTED] Port bypassed successfully!\n[REWARD] Data extracted. +500 Credits | Trace +5%.");
                        break;

                    }
                    else
                    {
                        if (currentRam >= 20)
                        {
                            //isGuessed = false;
                            currentRam -= 20;
                            traceLevel += 15.0;
                            Console.WriteLine("[ACCESS DENIED] Incorrect port!\n[COUNTERMEASURE] ICE defense triggered: -20 RAM | Trace +15%.");
                        }
                        else
                        {
                            Console.WriteLine("[ACCESS DENIED] Not enough RAM");
                            break;
                        }
                    }



                    if (i == 2)
                    {
                        Console.WriteLine("[BOOTED] Maximum brute-force attempts reached. Node locked down.");
                    }
                }
               // return isGuessed;
        }

        static void DarknetMarket(ref int credits, ref double traceLevel, ref int currentRam, List<string> exploits) 
        {
            Console.WriteLine("--- BLACK MARKET ---");
            Console.WriteLine("1. VPN-Spoofer (-30% Trace) [400 cr]");
            Console.WriteLine("2. RAM-Booster (+60 RAM) [300 cr]");
            Console.WriteLine("3. Exploit: Zero-Day [800 cr]");
            Console.WriteLine("4. Exit Market");
            Console.WriteLine("Choose the sofware (number)");
            Console.Write("\n> ");

            int marketChoice = Convert.ToInt32(Console.ReadLine());
            if (marketChoice == 1)
            {
                if (credits >= 400)
                {
                    credits -= 400;
                    traceLevel -= 30.0;
                    if (traceLevel < 0.0)
                    {
                        traceLevel = 0.0;
                    }
                    Console.WriteLine("[SUCCESS] VPN-Spoofer deployed! Trace level reduced by 30%.");
                }
                else
                {
                    Console.WriteLine("[ERROR] Transaction declined: Insufficient credits!");
                }
            }
            else if (marketChoice == 2)
            {
                if (credits >= 300)
                {
                    if (currentRam + 60 > 1024)
                    {
                        Console.WriteLine("[ERROR] Transaction declined: RAM limit exceeded!");
                    }
                    else
                    {
                        currentRam += 60;
                        credits -= 300;
                        Console.WriteLine("[SUCCESS] RAM-Booster installed! Memory expanded by +50 RAM.");
                    }
                }
                else
                {
                    Console.WriteLine("[ERROR] Transaction declined: Insufficient credits!");
                }
            }
            else if (marketChoice == 3)
            {
                if (exploits.Contains("Zero-Day"))
                {
                    Console.WriteLine("[ERROR] You already own this exploit!");
                }
                else if (credits >= 800)
                {
                    credits -= 800;
                    Console.WriteLine("[SUCCESS] Zero-Day payload purchased! Added to installed exploits.");
                    exploits.Add("Zero-Day");
                }
                else
                {
                    Console.WriteLine("[ERROR] Transaction declined: Insufficient credits!");
                }
            }
            else if (marketChoice == 4)
            {

            }
            else
            {
                Console.WriteLine("[ERROR] Unknown market option selected.");
            }

        }
    }
}
