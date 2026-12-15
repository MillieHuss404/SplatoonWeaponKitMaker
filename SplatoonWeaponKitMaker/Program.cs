namespace SplatoonWeaponKitMaker
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Shooter Splattershot = new Shooter("Splattershot", 36, 11.56, 0.92, 4, .1, 1, 18, 4.86, 11.66, false, 0);
            Shooter Gal96 = new Shooter(".96 Gal", 62, 16, 2.3, 7, .2, 1, 35, 4, 11.3511, false, 0);
            Shooter H3Nozzlenose = new Shooter("H-3 Nozzlenose", 45, 15.09, 6.24, 21, .0833, 3, 22.5, 1, 1, true, .3333);
            Shooter Aerospray = new Shooter("Aerospray", 24, 10.19, .5, 4, 0.0666, 1, 12, 12.63, 15.54, false, 0);

            Blaster Blaster1 = new Blaster("Blaster", 125, 10.14, 10, 14, 0.8333, 1, 3.385, 50, 10, 70);
            Blaster RangeBlaster = new Blaster("Range Blaster", 125, 13.61, 11, 16, 1, 1, 3.335, 50, 8, 70);
            Blaster ClashBlaster = new Blaster("Clash Blaster", 60, 9.14, 4, 8, 0.3333, 1, 4.085, 30, 7, 30);
            Blaster RapidBlasterPro = new Blaster("Rapid Blaster Pro", 85, 17.61, 9.12, 15, 0.6667, 1, 3.325, 35, 8, 35);

            Charger SplatCharger = new Charger("Splat Charger", 160, 25.75, 18, 22, 0.1333, 1, 2.25, 10.75, 6, 40, false, 1.25, 1, false);
            Charger Eliter4KScope = new Charger("E-Liter 4k Scope", 180, 32.76, 25, 33, 0.1333, 1, 2.25, 10.75, 8, 40, true, 0, 1.53, false);
            Charger Squiffer = new Charger("Squiffer", 140, 18.25, 10.5, 23, 0.1333, 1, 1.8667, 10.75, 8, 40, false, 1.25, 0.75, true);
            Charger Bamboozler14 = new Charger("Bamboozler 14", 85, 20.75, 7, 16, 0.1333, 1, 2.8, 20.75, 8, 35, false, 0, 0.3333, false);

            SplatBomb Splat_Bomb = new SplatBomb("Splat Bomb", "Splat Bomb is lethal bomb that lands on the ground and explodes 1 second later.", 70, 20, 21, false, false, 1, 3.6, 180, 7, 30);
            PointSensor Point_Sensor = new PointSensor("Point Sensor","Point Sennsor is a thrown device that produces an area of effect on impact that marks opponents.", 45, 25, 0, true, false, 6.25, 2.5, 8);
            Sprinkler Sprinkler1 = new Sprinkler("Sprinkler", "Sprinkler is can be thrown and attached to any surface. It sprays ink in a circular ring around itself until destroyed.", 60, 20, 4, true, false, 0.0667, 1, 7.5, 120);

            Trizooka Trizooka1 = new Trizooka("Trizooka", "Trizooka is a temporarily summoned weapon that fires 3 powerful arching ink blasts.", 5.5, true, false, 3, 220, 53, 2.5, 35, 4, 3, 16);
            KrakenRoyale Kraken_Royale = new KrakenRoyale("Kraken Royale", "Kraken Royale transforms the user into a nearly invincible giant squid/octopus that is capable of jump and charge attacks.", 8, true, true, 60, 120, 11.52, 0.5833, 22.29, 13);
            BigBubbler Big_Bubbler = new BigBubbler("Big Bubbler", "Big Bubbler is a deployable spherical barrier that blocks incoming enemy attacks and allows teammates to Super Jump too it.", 16.68, false, false, 7.5, 1536, 1, 0.64);

            WeaponKit ClassicSquiffer = new WeaponKit("Classic Squiffer", Squiffer, Point_Sensor, Big_Bubbler, 190);
            WeaponKit CustomRangeBlaster = new WeaponKit("Custom Range Blaster", RangeBlaster, Splat_Bomb, Kraken_Royale, 210);
            WeaponKit VanillaClashBlaster = new WeaponKit("Vanilla Clash Blaster", ClashBlaster, Splat_Bomb, Trizooka1, 180);


            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1(
                new Dictionary<string, List<MainWeapon>>
                {
                    ["Shooters"] = new List<MainWeapon> { Splattershot, Gal96, H3Nozzlenose, Aerospray },
                    ["Blasters"] = new List<MainWeapon> { Blaster1, RangeBlaster, ClashBlaster, RapidBlasterPro },
                    ["Chargers"] = new List<MainWeapon> { SplatCharger, Eliter4KScope, Squiffer, Bamboozler14 }
                },
                new List<SubWeapon> { Splat_Bomb, Point_Sensor, Sprinkler1 },
                new List<SpecialWeapon> { Trizooka1, Kraken_Royale, Big_Bubbler }));


        }
    }
}