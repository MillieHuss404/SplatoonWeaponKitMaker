using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Sprinkler : SubWeapon
    {
        //fields
        protected float pelletSpraySpeed;
        protected int pelletInk;
        protected float pelletSprayRadius;
        protected float maxHealth;

        // constructor
        public Sprinkler(string desc, float inkconsume, float throwrange, int maxink, bool surfacestick, bool collision, float sprayspeed, int pelletink, float sprayradius, float health)
            : base(desc, inkconsume,throwrange,maxink,surfacestick,collision)
        {
            pelletSpraySpeed = sprayspeed;
            pelletInk = pelletink;
            pelletSprayRadius = sprayradius;
            maxHealth = health;
        }

        // method
        public void PrintStasts()
        {
            // make with windows form
        }
    }
}
