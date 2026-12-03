using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class PointSensor : SubWeapon
    {
        protected float activationRadius;
        protected float bombLingerTime;
        protected float locateTimer;

        //constructor
        public PointSensor(string desc, float inkconsume, float throwrange, int maxink, bool surfacestick, bool collision, float activationradius, float bomblingertimer, float locatetimer)
            : base(desc, inkconsume, throwrange, maxink, surfacestick, collision)
        {
            activationRadius = activationradius;
            bombLingerTime = bomblingertimer;
            locateTimer = locatetimer;
        }

        //Methods

        public void PrintStats()
        {
            // make with windows form
        }
    }
}
