using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Charger : MainWeapon
    {
        //fields
        protected float minInkConsumption;
        protected float minRange;
        protected int paintPerTapShot;
        protected float minimumDamage;
        protected bool hasScope;
        protected float chargeHoldTime;
        protected float chargeTime;
        protected bool chargeInAir;

        //constructor
        public Charger(float DD, float maxrange, float maxInk, int paintperfullshot, float maxfirerate, int projectilespershot, float minink, float minrange, int tappaint, float mindamage, bool hasscope, float chargeholdtime, float chargetime, bool chargeinair)
            : base(DD, maxrange, maxInk, paintperfullshot, maxfirerate, projectilespershot)
        {
            minInkConsumption = minink;
            minRange = minrange;
            paintPerTapShot = tappaint;
            minimumDamage = mindamage;
            hasScope = hasscope;
            chargeHoldTime = chargeholdtime;
            chargeTime = chargetime;
            chargeInAir = chargeinair;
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

        public int CalculateMinInk()
        {
            float totalshots;
            int totalshotsint;
            totalshots = 100 / minInkConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public float MinimumTTK()
        {
            float minTTK, shotstokill;
            int shotstokillint;
            shotstokill = 100 / minimumDamage;
            shotstokillint = (int)shotstokill + 1;
            minTTK = shotstokillint * maxFireRate;
            return minTTK;
        }
         public float MaximumTTKCharged()
        {
            if(directDamage >= 100)
            {
                return 0;
            }
            else
            {
                float directTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                directTTK = chargeTime * (shotstokillint - 1);
                return directTTK;
            }
        }
        public float MaximumTTKNotCharged()
        {
            if (directDamage >= 100)
            {
                return chargeTime;
            }
            else
            {
                float directTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                directTTK = chargeTime * (shotstokillint);
                return directTTK;
            }
        }

        public void PrintStats()
        {
            //implement with windows form
        }
    }
}
