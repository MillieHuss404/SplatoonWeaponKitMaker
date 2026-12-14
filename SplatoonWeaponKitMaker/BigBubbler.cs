using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class BigBubbler : SpecialWeapon
    {
        protected double shieldSize;
        protected double shieldHealth;
        protected double emitterDamageMultiplier;

        //constructor

        public BigBubbler(string desc, double duration, bool canswimwith, bool isinvincible, double shieldsize, double shieldhealth, double emitterdamage)
            : base(desc, duration, canswimwith, isinvincible)
        {
            shieldSize = shieldsize;
            shieldHealth = shieldhealth;
            emitterDamageMultiplier = emitterdamage;
        }

        public void PrintStats()
        {
            //will make with windows thing
        }
    }
}
