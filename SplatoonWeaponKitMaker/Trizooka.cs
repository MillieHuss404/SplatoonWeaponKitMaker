using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Trizooka : SpecialWeapon
    {
        protected int amountOfShots;
        protected float directDamage;
        protected float explosionDamage;
        protected float explosionRadius;
        protected int projectilesPerShot;
        protected float inkPerExplosion;

        public Trizooka(string desc, float duration, bool canswimwith, bool isinvincible, int amountofshots, float directdamage, float explosiondamage, float explosionradius, int projectilespershot, float inkperexplosion)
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
