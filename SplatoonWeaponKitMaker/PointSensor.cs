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
        public PointSensor(string name, string desc, double inkconsume, double throwrange, int maxink, bool surfacestick, bool collision, double activationradius, double bomblingertimer, double locatetimer)
            : base(name, desc, inkconsume, throwrange, maxink, surfacestick, collision)
        {
            activationRadius = activationradius;
            bombLingerTime = bomblingertimer;
            locateTimer = locatetimer;
        }

        //Methods

        public override string PrintStats()
        {
            return $"Name: {Name} {Environment.NewLine}" +
                $"{Description} {Environment.NewLine}" +
                $"Ink Consumption: {inkConsupmtion}% {Environment.NewLine}" +
                $"Throw Range: {throwRange} units {Environment.NewLine}" +
                $"Ink on Landing: {maxInk}p {Environment.NewLine}" +
                $"Sticks to Surface? {sticksToSurface} {Environment.NewLine}" +
                $"Explodes on Collision? {activateOnCollision} {Environment.NewLine}" +
                $"Activation Raidus: {activationRadius} units {Environment.NewLine}" +
                $"AOE Linger Timer: {bombLingerTime} second(s) {Environment.NewLine}" +
                $"Location Effect Timer: {locateTimer} second(s)";
        }
    }
}
