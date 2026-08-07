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
            int currentRam = 1024;
            double traceLevel = 0.0;
            int credits = 5000;

            List<string> exploits = new List<string>();
            exploits.Add("Ping-Flood");
            exploits.Add("SQL-Injector");


            bool isRunning = true;
            Random random = new Random();

            Console.WriteLine("Hello, " + playerName);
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


            while (isRunning)
            {

                if (traceLevel >= 100.0)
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
                        bool isGuessed = false;
                        int targetPort = random.Next(1, 11);

                        if (traceLevel > 80.0)
                        {
                            Console.WriteLine("[DANGER] Tracking level exceeds 80%! \n Scanning blocked by the protection system.");
                        }
                        else
                        {
                            Console.WriteLine("[SCANNING] Target node locked: Arasaka_Subnet_01.\n[ICE-BREAKER] Initiating port brute-force sequence...");


                            for (int i = 0; i < 3; i++)
                            {
                                Console.Write("[ATTEMPT " + (i + 1) + "/3] Enter target port (1-10): ");
                                int answer = Convert.ToInt32(Console.ReadLine());
                                if (answer == targetPort)
                                {
                                    isGuessed = true;
                                    credits += 500;
                                    traceLevel += 5.0;
                                    Console.WriteLine("[ACCESS GRANTED] Port bypassed successfully!\n[REWARD] Data extracted. +500 Credits | Trace +5%.");
                                    break;
                                } 
                                else
                                {
                                    isGuessed = false;
                                    currentRam -= 20;
                                    traceLevel += 15.0;
                                    Console.WriteLine("[ACCESS DENIED] Incorrect port!\n[COUNTERMEASURE] ICE defense triggered: -20 RAM | Trace +15%.");
                                }
                                
                                

                                if (i == 2)
                                {
                                    Console.WriteLine("[BOOTED] Maximum brute-force attempts reached. Node locked down.");
                                }
                            }

                        }

                        break;

                    case 2:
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
                        break;

                    case 3:
                        Console.WriteLine("--- BLACK MARKET ---");
                        Console.WriteLine("1. VPN-Spoofer (-30% Trace) [400 cr]");
                        Console.WriteLine("2. RAM-Booster (+50 RAM) [300 cr]");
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
                                currentRam += 50;
                                credits -= 300;
                                Console.WriteLine("[SUCCESS] RAM-Booster installed! Memory expanded by +50 RAM.");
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
    }
}
