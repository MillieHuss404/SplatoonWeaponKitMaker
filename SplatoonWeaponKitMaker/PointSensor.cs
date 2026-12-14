using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class PointSensor : SubWeapon
    {
        protected double activationRadius;
        protected double bombLingerTime;
        protected double locateTimer;

        //constructor
        public PointSensor(string desc, double inkconsume, double throwrange, int maxink, bool surfacestick, bool collision, double activationradius, double bomblingertimer, double locatetimer)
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
