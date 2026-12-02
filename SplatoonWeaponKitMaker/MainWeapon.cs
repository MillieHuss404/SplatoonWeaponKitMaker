using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    public abstract class MainWeapon
    {
        // fields
        protected float directDamage;
        protected float maxRange;
        protected float inkMaxComsumption;
        protected int paintPerFullShot;
        protected float maxFireRate;
        protected int projectilesPerShot;

        //constructor
        public MainWeapon(float DD, float maxrange, float maxInk, int paintperfullshot, float maxfirerate, int projectilespershot)
        {
            directDamage = DD;
            maxRange = maxrange;
            inkMaxComsumption = maxInk;
            paintPerFullShot = paintperfullshot;
            maxFireRate = maxfirerate;
            projectilesPerShot = projectilespershot;
        }
    }
}
