using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    public class Shooter : MainWeapon
    {
        // fields
        protected float minimumFallOffDamage;
        protected float shotSpread;
        protected float jumpSpread;
        protected bool burstFire;
        protected float timeBetweenBurst;

        //constructor
        public Shooter(float DD, float maxrange, float maxInk, int paintperfullshot, float maxfirerate, int projectilespershot, float minDamage, float shotspread, float jumpspread, bool burstfire, float timebetweenburst)
            : base(DD, maxrange, maxInk, paintperfullshot, maxfirerate, projectilespershot)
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
            float totalshots;
            int totalshotsint;
            totalshots = 100 / inkMaxConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public float MinimumTTK()
        {
            if (burstFire == false)
            {
                float minTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / minimumFallOffDamage;
                shotstokillint = (int)shotstokill + 1;
                minTTK = shotstokillint * maxFireRate;
                return minTTK;
            }
            else
            {
                float minTTK, shotstokill, burstdamage;
                int shotstokillint;
                burstdamage = projectilesPerShot * minimumFallOffDamage;
                shotstokill = 100 / burstdamage;
                shotstokillint = (int)shotstokill + 1;
                minTTK = shotstokillint * ((projectilesPerShot * maxFireRate) + (timeBetweenBurst - 1));
                return minTTK;
            }
        }
        public float MaximumTTK()
        {
            if (burstFire == false)
            {
                float maxTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                maxTTK = shotstokillint * maxFireRate;
                return maxTTK;
            }
            else
            {
                float maxTTK, shotstokill, burstdamage;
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
