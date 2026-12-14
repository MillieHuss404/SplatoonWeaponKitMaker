using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class SplatBomb : SubWeapon
    {
        protected double explosionTimer;
        protected double innerExplosionRange;
        protected double innerExplosionDamage;
        protected double outerExplosionRange;
        protected double outerExplosionDamage;

        //constructor
        public SplatBomb(string name, string desc, double inkconsume, double throwrange, int maxink, bool surfacestick, bool collision, double explosiontimer, double innerrange, double innerdamage, double outerrange, double outerdamage)
            : base(name, desc, inkconsume, throwrange, maxink, surfacestick, collision)
        {
            explosionTimer = explosiontimer;
            innerExplosionRange = innerrange;
            innerExplosionDamage = innerdamage;
            outerExplosionRange = outerrange;
            outerExplosionDamage = outerdamage;
        }
            
        //methods

        public void PrintStats()
        {
            // make when windows form made
        }
    }
}
