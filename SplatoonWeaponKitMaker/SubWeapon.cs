using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal abstract class SubWeapon
    {
        protected string Description;
        protected double inkConsupmtion;
        protected double throwRange;
        protected int maxInk;
        protected bool sticksToSurface;
        protected bool activateOnCollision;

        public SubWeapon(string desc, double inkconsume, double throwrange, int maxink, bool surfacestick, bool collision)
        {
            Description = desc;
            inkConsupmtion = inkconsume;
            throwRange = throwrange;
            maxInk = maxink;
            sticksToSurface = surfacestick;
            activateOnCollision = collision;
        }
    }

    
}
