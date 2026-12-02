using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class SplatBomb : SubWeapon
    {
        protected float explosionTimer;
        protected float innerExplosionRange;
        protected float innerExplosionDamage;
        protected float outerExplosionRange;
        protected float outerExplosionDamage;

        //constructor
        public SplatBomb(string desc, float inkconsume, float throwrange, int maxink, bool surfacestick, bool collision, float explosiontimer, float innerrange, float innerdamage, float outerrange, float outerdamage)
            : base(desc, inkconsume, throwrange, maxink, surfacestick, collision)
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
