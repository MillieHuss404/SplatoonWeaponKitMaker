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
        protected double bubbleDamageMultiplier;

        //constructor

        public BigBubbler(string name, string desc, double duration, bool canswimwith, bool isinvincible, double shieldsize, double shieldhealth, double emitterdamage, double bubbledamage)
            : base(name, desc, duration, canswimwith, isinvincible)
        {
            shieldSize = shieldsize;
            shieldHealth = shieldhealth;
            emitterDamageMultiplier = emitterdamage;
            bubbleDamageMultiplier = bubbledamage;
        }

        public void PrintStats()
        {
            //will make with windows thing
        }
    }
}
