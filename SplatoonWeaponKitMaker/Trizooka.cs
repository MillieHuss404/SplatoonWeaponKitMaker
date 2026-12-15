using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Trizooka : SpecialWeapon
    {
        protected int amountOfShots;
        protected double directDamage;
        protected double innerExplosionDamage;
        protected double innerExplosionRadius;
        protected double outerExplosionDamage;
        protected double outerExplosionRadius;
        protected int projectilesPerShot;
        protected int inkPerExplosion;

        public Trizooka(string name, string desc, double duration, bool canswimwith, bool isinvincible, int amountofshots, double directdamage, double innerexplosiondamage, double innerexplosionradius, double outerdamage,  double outerradius, int projectilespershot, int inkperexplosion)
            : base(name, desc, duration, canswimwith, isinvincible)
        {
            amountOfShots = amountofshots;
            directDamage = directdamage;
            innerExplosionDamage = innerexplosiondamage;
            innerExplosionRadius = innerexplosionradius;
            outerExplosionDamage = outerdamage;
            outerExplosionRadius = outerradius;
            projectilesPerShot = projectilespershot;
            inkPerExplosion = inkperexplosion;
        }

        public override string PrintStats()
        {
            return $"Name: {Name} {Environment.NewLine}" +
                $"{Description} {Environment.NewLine}" +
                $"Duration: {Duration} {Environment.NewLine}" +
                $"Can Swim With? {canSwimWith} {Environment.NewLine}" +
                $"Is It Invinciible? {isInvincible} {Environment.NewLine}" +
                $"Amount of Shots: {amountOfShots} {Environment.NewLine}" +
                $"Direct Damage: {directDamage} {Environment.NewLine}" +
                $"Inner Explosion Damage: {innerExplosionDamage} {Environment.NewLine}" +
                $"Inner Explosion Raidus: {innerExplosionRadius} Units {Environment.NewLine}" +
                $"Outer Explosion Damage: {outerExplosionDamage} {Environment.NewLine}" +
                $"Outer Explosion Radius: {outerExplosionRadius} Units {Environment.NewLine}" +
                $"Projectiles Per Shot: {projectilesPerShot} {Environment.NewLine}" +
                $"Ink Per Explosion: {inkPerExplosion}p";

        }
    }
}
