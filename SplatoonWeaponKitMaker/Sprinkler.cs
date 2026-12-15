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
        public override string PrintStats()
        {
            return $"Name: {Name} {Environment.NewLine}" +
                $"{Description} {Environment.NewLine}" +
                $"Ink Consumption: {inkConsupmtion}% {Environment.NewLine}" +
                $"Throw Range: {throwRange} units {Environment.NewLine}" +
                $"Ink on Landing: {maxInk}p {Environment.NewLine}" +
                $"Sticks to Surface? {sticksToSurface} {Environment.NewLine}" +
                $"Explodes on Collision? {activateOnCollision} {Environment.NewLine}" +
                $"Spray Speed: {pelletSpraySpeed} second(s) {Environment.NewLine}" +
                $"Ink Per Pellet: {pelletInk}p {Environment.NewLine}" +
                $"Spray Raidus: {pelletSprayRadius} units {Environment.NewLine}" +
                $"Max Health: {maxHealth}";
        }
    }
}
