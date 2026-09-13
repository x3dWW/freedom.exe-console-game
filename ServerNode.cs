using System;
using System.Collections.Generic;
using System.Text;

namespace freedomexe_Prototype
{
    internal class ServerNode
    {
        public string ServerName { get; set; }
        public int SecurityLevel { get; set; }
        public int RewardCredits { get; set; }
        public bool IsHacked { get; private set; }

        public ServerNode(string name, int securityLevel, int rewardCredits)
        {
            this.ServerName = name;
            this.SecurityLevel = securityLevel;
            this.RewardCredits = rewardCredits;
            IsHacked = false;
        }
        public void MarkAsHacked()
        {
            IsHacked = true;
        }
    }
}
