using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Sprinkler : SubWeapon
    {
        //fields
        protected double pelletSpraySpeed;
        protected int pelletInk;
        protected double pelletSprayRadius;
        protected double maxHealth;

        // constructor
        public Sprinkler(string name, string desc, double inkconsume, double throwrange, int maxink, bool surfacestick, bool collision, double sprayspeed, int pelletink, double sprayradius, double health)
            : base(name, desc, inkconsume,throwrange,maxink,surfacestick,collision)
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
