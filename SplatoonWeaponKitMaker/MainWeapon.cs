using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    public abstract class MainWeapon
    {
        // fields
        public string weaponName { get; protected set; }
        protected double directDamage;
        protected double maxRange;
        protected double inkMaxConsumption;
        protected int paintPerFullShot;
        protected double maxFireRate;
        protected int projectilesPerShot;

        //constructor
        public MainWeapon(string weaponname, double DD, double maxrange, double maxInk, int paintperfullshot, double maxfirerate, int projectilespershot)
        {
            weaponName = weaponname;
            directDamage = DD;
            maxRange = maxrange;
            inkMaxConsumption = maxInk;
            paintPerFullShot = paintperfullshot;
            maxFireRate = maxfirerate;
            projectilesPerShot = projectilespershot;
        }

        public virtual string PrintStats()
        {
            return $"Name: {weaponName}{Environment.NewLine}";
        }
    }
}
