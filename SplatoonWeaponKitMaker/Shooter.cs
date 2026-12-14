using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    public class Shooter : MainWeapon
    {
        // fields
        protected double minimumFallOffDamage;
        protected double shotSpread;
        protected double jumpSpread;
        protected bool burstFire;
        protected double timeBetweenBurst;

        //constructor
        public Shooter(string weaponname, double DD, double maxrange, double maxInk, int paintperfullshot, double maxfirerate, int projectilespershot, double minDamage, double shotspread, double jumpspread, bool burstfire, double timebetweenburst)
            : base(weaponname, DD, maxrange, maxInk, paintperfullshot, maxfirerate, projectilespershot)
        {
            minimumFallOffDamage = minDamage;
            shotSpread = shotspread;
            jumpSpread = jumpspread;
            burstFire = burstfire;
            timeBetweenBurst = timebetweenburst;
        }

        //methods

        public int CalculateMaxInk()
        {
            double totalshots;
            int totalshotsint;
            totalshots = 100 / inkMaxConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public double MinimumTTK()
        {
            if (burstFire == false)
            {
                double minTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / minimumFallOffDamage;
                shotstokillint = (int)shotstokill + 1;
                minTTK = shotstokillint * maxFireRate;
                return minTTK;
            }
            else
            {
                double minTTK, shotstokill, burstdamage;
                int shotstokillint;
                burstdamage = projectilesPerShot * minimumFallOffDamage;
                shotstokill = 100 / burstdamage;
                shotstokillint = (int)shotstokill + 1;
                minTTK = shotstokillint * ((projectilesPerShot * maxFireRate) + (timeBetweenBurst - 1));
                return minTTK;
            }
        }
        public double MaximumTTK()
        {
            if (burstFire == false)
            {
                double maxTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                maxTTK = shotstokillint * maxFireRate;
                return maxTTK;
            }
            else
            {
                double maxTTK, shotstokill, burstdamage;
                int shotstokillint;
                burstdamage = projectilesPerShot * directDamage;
                shotstokill = 100 / burstdamage;
                shotstokillint = (int)shotstokill + 1;
                maxTTK = shotstokillint * ((projectilesPerShot * maxFireRate) + (timeBetweenBurst - 1));
                return maxTTK;
            }
        }

        public void printStats()
        {
            //will fill when creating window form
        }
    }
}
