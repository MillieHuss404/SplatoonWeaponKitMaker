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

        public override string PrintStats()
        {
            return $"Name: {Name} {Environment.NewLine}" +
                $"{Description} {Environment.NewLine}" +
                $"Duration: {Duration} {Environment.NewLine}" +
                $"Can Swim With? {canSwimWith} {Environment.NewLine}" +
                $"Is It Invinciible? {isInvincible} {Environment.NewLine}" +
                $"Shield Size: {shieldSize} Units {Environment.NewLine}" +
                $"Sheild Health: {shieldHealth} {Environment.NewLine}" +
                $"Emitter Damage Multiplier: {emitterDamageMultiplier}x {Environment.NewLine}" +
                $"Bubble Damage Multiplier: {bubbleDamageMultiplier}x";
        }
    }
}
