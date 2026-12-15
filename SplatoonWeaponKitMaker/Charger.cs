using System;
using System.Collections.Generic;
using System.Text;

namespace SplatoonWeaponKitMaker
{
    internal class Charger : MainWeapon
    {
        //fields
        protected double minInkConsumption;
        protected double minRange;
        protected int paintPerTapShot;
        protected double minimumDamage;
        protected bool hasScope;
        protected double chargeHoldTime;
        protected double chargeTime;
        protected bool chargeInAir;

        //constructor
        public Charger(string weaponname, double DD, double maxrange, double maxInk, int paintperfullshot, double maxfirerate, int projectilespershot, double minink, double minrange, int tappaint, double mindamage, bool hasscope, double chargeholdtime, double chargetime, bool chargeinair)
            : base(weaponname, DD, maxrange, maxInk, paintperfullshot, maxfirerate, projectilespershot)
        {
            minInkConsumption = minink;
            minRange = minrange;
            paintPerTapShot = tappaint;
            minimumDamage = mindamage;
            hasScope = hasscope;
            chargeHoldTime = chargeholdtime;
            chargeTime = chargetime;
            chargeInAir = chargeinair;
        }

        //methods
        public int CalculateMaxInk()
        {
            double totalshots;
            int totalshotsint;
            totalshots = 100 / inkMaxConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public int CalculateMinInk()
        {
            double totalshots;
            int totalshotsint;
            totalshots = 100 / minInkConsumption;
            totalshotsint = (int)totalshots;
            return totalshotsint;
        }

        public double MinimumTTK()
        {
            double minTTK, shotstokill;
            int shotstokillint;
            shotstokill = 100 / minimumDamage;
            shotstokillint = (int)shotstokill + 1;
            minTTK = shotstokillint * maxFireRate;
            return minTTK;
        }
         public double MaximumTTKCharged()
        {
            if(directDamage >= 100)
            {
                return 0;
            }
            else
            {
                double directTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                directTTK = chargeTime * (shotstokillint - 1);
                return directTTK;
            }
        }
        public double MaximumTTKNotCharged()
        {
            if (directDamage >= 100)
            {
                return chargeTime;
            }
            else
            {
                double directTTK, shotstokill;
                int shotstokillint;
                shotstokill = 100 / directDamage;
                shotstokillint = (int)shotstokill + 1;
                directTTK = chargeTime * (shotstokillint);
                return directTTK;
            }
        }

        public override string PrintStats()
        {
            return $"Name: {weaponName}{Environment.NewLine}" +
                $"Direct Damage: {directDamage}{Environment.NewLine}" +
                $"Max Range: {maxRange} Units{Environment.NewLine}" +
                $"Minimum Range: {minRange} Units" +
                $"Ink Consumed Per Full Shot: {inkMaxConsumption}%{Environment.NewLine}" +
                $"Full Shots Per Ink Tank: {CalculateMaxInk()} {Environment.NewLine}" +
                $"Tap Shots Per Ink Tank: {CalculateMinInk()} {Environment.NewLine} " +
                $"Paint Per Full Charge: {paintPerFullShot}p{Environment.NewLine}" +
                $"Paint Per Tap Shot: {paintPerTapShot}p{Environment.NewLine}" +
                $"Tap shot rate: {maxFireRate} second(s){Environment.NewLine}" +
                $"Charge Time: {chargeTime} second(s){Environment.NewLine}" +
                $"Has Scope? {hasScope} {Environment.NewLine}" +
                $"Can Charge Full Speed in Air? {chargeInAir} {Environment.NewLine}" +
                $"Charge Hold Time: {chargeHoldTime} second(s) {Environment.NewLine}" +
                $"Minimum Time To Kill: {MinimumTTK()} second(s) {Environment.NewLine}" +
                $"Maximum Time To Kill (Charge) : {MaximumTTKCharged()} second(s) {Environment.NewLine}" +
                $"Maximum Time To Kill (No Charge): {MaximumTTKNotCharged()} second(s)";

                

        }
    }
}
