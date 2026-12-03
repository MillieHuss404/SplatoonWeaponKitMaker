using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class KrakenRoyale : SpecialWeapon
    {
        protected float jumpAttackDamage;
        protected float chargeAttackDamage;
        protected float swimSpeed;
        protected float chargeAttackTime;
        protected float chargeAttackSpeed;
        protected float chargeAttackDistance;

        //constructor
        public KrakenRoyale(string desc, float duration, bool canswimwith, bool isinvincible, float jumpdamage, float chargedamage, float swimspeed, float chargetime, float chargespeed, float chargedistance)
            : base(desc, duration, canswimwith, isinvincible)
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
