using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal abstract class SpecialWeapon
    {
        protected string Description;
        protected double Duration;
        protected bool canSwimWith;
        protected bool isInvincible; 

        //constructor
        public SpecialWeapon(string desc, double duration, bool canswimwith, bool isinvincible)
        {
            Description = desc;
            Duration = duration;
            canSwimWith = canswimwith;
            isInvincible = isinvincible;
        }
    }
}
