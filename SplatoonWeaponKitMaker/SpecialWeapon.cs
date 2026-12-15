using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    public abstract class SpecialWeapon
    {
        public string Name { get; protected set; }
        protected string Description;
        protected double Duration;
        protected bool canSwimWith;
        protected bool isInvincible; 

        //constructor
        public SpecialWeapon(string name, string desc, double duration, bool canswimwith, bool isinvincible)
        {
            Name = name;
            Description = desc;
            Duration = duration;
            canSwimWith = canswimwith;
            isInvincible = isinvincible;
        }
        public virtual string PrintStats()
        {
            return $"Name: {Name}{Environment.NewLine}";
        }
    }
}
