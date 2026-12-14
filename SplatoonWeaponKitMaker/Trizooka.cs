using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Trizooka : SpecialWeapon
    {
        protected int amountOfShots;
        protected double directDamage;
        protected double explosionDamage;
        protected double explosionRadius;
        protected int projectilesPerShot;
        protected double inkPerExplosion;

        public Trizooka(string desc, double duration, bool canswimwith, bool isinvincible, int amountofshots, double directdamage, double explosiondamage, double explosionradius, int projectilespershot, double inkperexplosion)
            : base(desc, duration, canswimwith, isinvincible)
        {
            amountOfShots = amountofshots;
            directDamage = directdamage;
            explosionDamage = explosiondamage;
            explosionRadius = explosionradius;
            projectilesPerShot = projectilespershot;
            inkPerExplosion = inkperexplosion;
        }

        public void PrintStats()
        {
            // code when making form

        }
    }
}
