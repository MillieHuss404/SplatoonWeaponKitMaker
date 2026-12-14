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

        public void PrintStats()
        {
            // code when making form

        }
    }
}
