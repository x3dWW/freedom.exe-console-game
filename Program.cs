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

            Player player = new Player(playerName);

            ServerNode[] servers = new ServerNode[]
            {
                new ServerNode("Corporate-Vault", 1, 1500),
                new ServerNode("Bank-Central", 2, 3000),
                new ServerNode("Government-Mainframe", 3, 7000)
            };


            bool isRunning = true;
            Random random = new Random();

            Console.WriteLine("Hello, " + playerName);
            DrawStatus(player);


            while (isRunning)
            {

                if (player.TraceLevel >= 100.0 )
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
                        for (int i = 0; i < servers.Length; i++) // will loop through the array and print each value
                        {
                            Console.WriteLine($"{i + 1}. {servers[i].ServerName} | Security: {servers[i].SecurityLevel} | Reward: {servers[i].RewardCredits} | Hacked: {servers[i].IsHacked}");
                        }

                        Console.Write("\n Choose server: ");
                        int serverIndex = Convert.ToInt32(Console.ReadLine()) - 1;

                        if (serverIndex < 0 || serverIndex >= servers.Length)
                        {
                            Console.WriteLine("[ERROR] Invalid server selection.");
                            break;
                        }
                        else if (servers[serverIndex].IsHacked) 
                        {
                            Console.WriteLine($"[NOTICE] Node {servers[serverIndex].ServerName} is already breached. System wiped clean.");
                            Console.WriteLine("[NOTICE] No additional payloads or resources detected on host.");
                            break;
                        }
                        else
                        {
                            ServerNode selectedServer = servers[serverIndex];

                            if (player.CurrentRam < 60)
                            {
                                Console.WriteLine("[ERROR] Insufficient RAM to initiate connection. Please install a RAM-Booster or free up memory.");
                                break;
                            }
                            else
                            {
                                RunHackSequence(random.Next(1, 11), player, selectedServer);
                            }
                            break;
                        }

                        

                    case 2:
                        DrawStatus(player);


                        break;

                    case 3:
                        DarknetMarket(player);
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



            Console.ReadKey();

        }
        static void DrawStatus(Player player) 
        {
            Console.WriteLine("------------------------");
            Console.WriteLine("STATS:");
            Console.WriteLine("RAM: " + player.CurrentRam);
            Console.WriteLine("Trace Level: " + player.TraceLevel + "%");
            Console.WriteLine("Credits: " + player.Credits);
            Console.WriteLine("--- INSTALLED EXPLOITS ---");
            foreach (string exploit in player.Exploits)
            {
                Console.WriteLine("- " + exploit);
            }
            Console.WriteLine("------------------------");
        }

        static void RunHackSequence(int targetPort, Player player, ServerNode node) 
        {
            //bool isGuessed = false;


            Console.WriteLine($"[SCANNING] Locking onto target node: {node.ServerName}...");
            //Console.WriteLine(targetPort);


            for (int i = 0; i < (4 - node.SecurityLevel); i++)
            {
                Console.Write($"[ATTEMPT {i + 1} / { (4 - node.SecurityLevel)}] Enter target port (1-10): ");
                    int answer = Convert.ToInt32(Console.ReadLine());
                    if (answer == targetPort)
                    {
                       // isGuessed = true;
                        player.AddCredits(node.RewardCredits);
                        player.IncreaseTrace(5.0);
                        Console.WriteLine($"[ACCESS GRANTED] Port bypassed successfully!\n[REWARD] Data extracted. +{node.RewardCredits} Credits | Trace +5%.");
                        node.MarkAsHacked();
                        break;

                    }
                    else
                    {
                        if (player.CurrentRam >= 20)
                        {
                            //isGuessed = false;
                            player.DecreaceRam(20);
                            player.IncreaseTrace(15.0);
                            Console.WriteLine("[ACCESS DENIED] Incorrect port!\n[COUNTERMEASURE] ICE defense triggered: -20 RAM | Trace +15%.");
                        }
                        else
                        {
                            Console.WriteLine("[ACCESS DENIED] Not enough RAM");
                            break;
                        }
                    }



                    if (i == (3 - node.SecurityLevel))
                    {
                        Console.WriteLine("[BOOTED] Maximum brute-force attempts reached. Node locked down.");
                    }
                }
               // return isGuessed;
        }

        static void DarknetMarket(Player player) 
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
                if (player.Credits >= 400)
                {
                    player.SubtractCredits(400);
                    player.ReduceTrace(30);
                    Console.WriteLine("[SUCCESS] VPN-Spoofer deployed! Trace level reduced by 30%.");
                }
                else
                {
                    Console.WriteLine("[ERROR] Transaction declined: Insufficient credits!");
                }
            }
            else if (marketChoice == 2)
            {
                if (player.Credits >= 300)
                {
                    if (player.CurrentRam + 60 > player.MaxRam)
                    {
                        Console.WriteLine("[ERROR] Transaction declined: RAM limit exceeded!");
                    }
                    else
                    {
                        player.IncreaseRam(60);
                        player.SubtractCredits(300);
                        Console.WriteLine("[SUCCESS] RAM-Booster installed! Memory expanded by +60 RAM.");
                    }
                }
                else
                {
                    Console.WriteLine("[ERROR] Transaction declined: Insufficient credits!");
                }
            }
            else if (marketChoice == 3)
            {
                if (player.Exploits.Contains("Zero-Day"))
                {
                    Console.WriteLine("[ERROR] You already own this exploit!");
                }
                else if (player.Credits >= 800)
                {
                    player.SubtractCredits(800);
                    Console.WriteLine("[SUCCESS] Zero-Day payload purchased! Added to installed exploits.");
                    player.Exploits.Add("Zero-Day");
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
