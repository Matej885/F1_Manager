using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace F1_Manager
{
    public class PlayerTeam
    {
        public string driver1name;
        public string driver2name;
        public string teamName;
        public string playername;
        public int driver1rating;
        public int driver2rating;
        public int pointsDriver1;
        public int pointsDriver2;
        public int TeamPoints => pointsDriver1 + pointsDriver2;
        public int Money { get; set; } = 10000;
    }
}
