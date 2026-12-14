using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class KrakenRoyale : SpecialWeapon
    {
        protected double jumpAttackDamage;
        protected double chargeAttackDamage;
        protected double swimSpeed;
        protected double chargeAttackTime;
        protected double chargeAttackSpeed;
        protected double chargeAttackDistance;

        //constructor
        public KrakenRoyale(string name, string desc, double duration, bool canswimwith, bool isinvincible, double jumpdamage, double chargedamage, double swimspeed, double chargetime, double chargespeed, double chargedistance)
            : base(name, desc, duration, canswimwith, isinvincible)
        {
            jumpAttackDamage = jumpdamage;
            chargeAttackDamage = chargedamage;
            swimSpeed = swimspeed;
            chargeAttackTime = chargetime;
            chargeAttackSpeed = chargespeed;
            chargeAttackDistance = chargedistance;
        }

        public void PrintStats()
        {
            // write with windows form;
        }
    }
}
