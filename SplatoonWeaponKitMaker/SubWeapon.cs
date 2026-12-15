using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    public abstract class SubWeapon
    {
        public string Name { get; protected set; }
        protected string Description;
        protected double inkConsupmtion;
        protected double throwRange;
        protected int maxInk;
        protected bool sticksToSurface;
        protected bool activateOnCollision;

        public SubWeapon(string name, string desc, double inkconsume, double throwrange, int maxink, bool surfacestick, bool collision)
        {
            Name = name;
            Description = desc;
            inkConsupmtion = inkconsume;
            throwRange = throwrange;
            maxInk = maxink;
            sticksToSurface = surfacestick;
            activateOnCollision = collision;
        }

        public virtual string PrintStats()
        {
            return $"Name: {Name}{Environment.NewLine}";
        }
    }

    
}
