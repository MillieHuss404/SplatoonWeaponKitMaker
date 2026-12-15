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

        public override string PrintStats()
        {
            return $"Name: {Name} {Environment.NewLine}" +
                $"{Description} {Environment.NewLine}" +
                $"Ink Consumption: {inkConsupmtion}% {Environment.NewLine}" +
                $"Throw Range: {throwRange} units {Environment.NewLine}" +
                $"Max Ink: {maxInk}p {Environment.NewLine}" +
                $"Sticks to Surface? {sticksToSurface} {Environment.NewLine}" +
                $"Explodes on Collision? {activateOnCollision} {Environment.NewLine}" +
                $"Explosion Timer: {explosionTimer} second(s) {Environment.NewLine}" +
                $"Inner Explosion Raidus: {innerExplosionRange} units {Environment.NewLine}" +
                $"Inner Explosion Damage: {innerExplosionDamage} {Environment.NewLine}" +
                $"Outer Explosion Radius: {outerExplosionRange} units {Environment.NewLine}" +
                $"Outer Explosion Damage: {outerExplosionDamage} {Environment.NewLine}";
        }
    }
}
