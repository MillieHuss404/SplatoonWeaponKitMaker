using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class BigBubbler : SpecialWeapon
    {
        protected float shieldSize;
        protected float shieldHealth;
        protected float emitterDamageMultiplier;

        //constructor

        public BigBubbler(string desc, float duration, bool canswimwith, bool isinvincible, float shieldsize, float shieldhealth, float emitterdamage)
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
