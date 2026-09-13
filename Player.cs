using System;
using System.Collections.Generic;
using System.Text;

namespace freedomexe_Prototype
{
    internal class Player
    {
        public string Name { get; private set; }
        public int MaxRam { get; private set; }
        public int CurrentRam { get; private set; }
        public double TraceLevel { get; private set; }
        public int Credits { get; private set; }
        public List<string> Exploits { get; private set; }

        public Player(string name)
        {
            this.Name = name;
            MaxRam = 1024;
            CurrentRam = 1024;
            TraceLevel = 0.0;
            Credits = 0;
            Exploits = new List<string>();
            Exploits.Add("Ping-Flood");
            Exploits.Add("SQL-Injector");
        }

        public void DecreaceRam(int amount) 
        {
            if (CurrentRam - amount >= 0)
            {
                CurrentRam -= amount;
            }
            else 
            {
                CurrentRam = 0;
            }
        }

        public void IncreaseRam(int amount)
        {
            if (CurrentRam + amount <= MaxRam)
            {
                CurrentRam += amount;
            }
            else
            {
                CurrentRam = MaxRam;
            }
        }

        public void ReduceTrace(double amount)
        {
            if (TraceLevel - amount >= 0)
            {
                TraceLevel -= amount;
            }
            else
            {
                TraceLevel = 0.0;
            }
        }

        public void IncreaseTrace(double amount)
        {
            if (TraceLevel + amount <= 100.0)
            {
                TraceLevel += amount;
            }
            else
            {
                TraceLevel = 100.0;
            }
        }

        public void AddCredits(int amount)
        {  
                Credits += amount;
        }

        public void SubtractCredits(int amount)
        {
            if (Credits - amount >= 0)
            {
                Credits -= amount;
            }
            else
            {
                Credits = 0;
            }
        }
    }
}
