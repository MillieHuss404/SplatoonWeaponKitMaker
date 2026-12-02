using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Blaster : MainWeapon
    {
        //fields
        protected float explosionRadius;
        protected float minimumExplodeDamage;
        protected float maxExplodeDamage;
        protected float jumpSpread;

        //constructor
        public Blaster(float DD, float maxrange, float maxInk, int paintperfullshot, float maxfirerate, int projectilespershot, float exploderadius, float minexplode, float jumpspread, float maxexplode)
            : base(DD, maxrange, maxInk, paintperfullshot, maxfirerate, projectilespershot)
        {
            explosionRadius = exploderadius;
            minimumExplodeDamage = minexplode;
            maxExplodeDamage = maxexplode;
            jumpSpread = jumpspread;
        }

        // methods
        public int CalculateMaxInk()
        {
            float totalshots;
            int totalshotsint;
            totalshots = 100 / inkMaxConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public float DirectTTK()
        {
            if (directDamage >= 100)
                return 0;
            else
            {
                float directTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                directTTK = maxFireRate * (shotstokillint - 1);
                return directTTK;
            }
        }

        public float ExplodeTTK()
        {
            float explodeTTK, shotstokill;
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
