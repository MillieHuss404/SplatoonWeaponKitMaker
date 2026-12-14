using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Blaster : MainWeapon
    {
        //fields
        protected double explosionRadius;
        protected double minimumExplodeDamage;
        protected double maxExplodeDamage;
        protected double jumpSpread;

        //constructor
        public Blaster(string weaponname, double DD, double maxrange, double maxInk, int paintperfullshot, double maxfirerate, int projectilespershot, double exploderadius, double minexplode, double jumpspread, double maxexplode)
            : base(weaponname, DD, maxrange, maxInk, paintperfullshot, maxfirerate, projectilespershot)
        {
            explosionRadius = exploderadius;
            minimumExplodeDamage = minexplode;
            maxExplodeDamage = maxexplode;
            jumpSpread = jumpspread;
        }

        // methods
        public int CalculateMaxInk()
        {
            double totalshots;
            int totalshotsint;
            totalshots = 100 / inkMaxConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public double DirectTTK()
        {
            if (directDamage >= 100)
                return 0;
            else
            {
                double directTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                directTTK = maxFireRate * (shotstokillint - 1);
                return directTTK;
            }
        }

        public double ExplodeTTK()
        {
            double explodeTTK, shotstokill;
            int shotstokillint;
            shotstokill = 100 / maxExplodeDamage;
            shotstokillint = (int)shotstokill + 1;
            explodeTTK = maxFireRate * (shotstokillint - 1);
            return explodeTTK;
        }

        public void PrintStats()
        {
            // implement with windows form;
        }
    }
}
