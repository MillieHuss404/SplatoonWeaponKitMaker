using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class WeaponKit
    {
        //fields
        public string KitName { get; }
        public MainWeapon Main { get; }
        public SubWeapon Sub { get; }
        public SpecialWeapon Special { get; }
        public int PointsPerSpecial;

        //constructor
        public WeaponKit(string kitName, MainWeapon mainweapon, SubWeapon subweapon, SpecialWeapon specialweapon, int pps)
        {
            KitName = kitName ?? throw new ArgumentNullException(nameof(kitName));
            Main = mainweapon ?? throw new ArgumentNullException(nameof(mainweapon));
            Sub = subweapon ?? throw new ArgumentNullException(nameof(subweapon));
            Special = specialweapon ?? throw new ArgumentNullException(nameof(specialweapon));
            PointsPerSpecial = pps;
        }

    }
}
