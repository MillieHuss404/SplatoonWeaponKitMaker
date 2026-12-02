using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal abstract class SubWeapon
    {
        protected string Description;
        protected float inkConsupmtion;
        protected float throwRange;
        protected int maxInk;
        protected bool sticksToSurface;
        protected bool activateOnCollision;

        public SubWeapon(string desc, float inkconsume, float throwrange, int maxink, bool surfacestick, bool collision)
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
