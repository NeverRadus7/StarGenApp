using System;
using System.Collections.Generic;
using System.IO;
using static System.FormattableString;

namespace MyApp
{
    class Settings
    {
        public static float PlanetDistanceCoef = 0.15f;
    }
    class Program
    {
        static double SB_const = 5.67 * Math.Pow(10,-8); // Stefan-Boltzmann const
        static long au = 149_597_870_700;
        static double energySun = 3.828 * Math.Pow(10,26);
        public static List<char> Spec = new List<char> {'O', 'B', 'A', 'F', 'G', 'K', 'M'};
        public struct Planet
        {
            public string PlanetName;
            public int radius;
            public float albedo;
            public double effective_temp;
            public double ao;
        };
        public class Star
        {
            public string StarName;
            public int Temp;
            public int Spec;
            public double Luminos;
            public double Mass;
            public double Radius;
            public Planet[] Planets = new Planet[16];
        }

        static void StarGen(int seed, bool csv_toggle)
        {
            Star StarIs = new Star();
            Random Rand = new Random(seed);

            StarIs.Temp = Rand.Next(1000, 30000);

            if (StarIs.Temp >= 30000)       {StarIs.Spec = 0; StarIs.Luminos = 30000f + (Rand.NextDouble() * (100000f - 30000f));}
            else if (StarIs.Temp >= 10000)  {StarIs.Spec = 1; StarIs.Luminos = 25f + (Rand.NextDouble() * (30000f - 25f));}
            else if (StarIs.Temp >= 7500)   {StarIs.Spec = 2; StarIs.Luminos = 5f + (Rand.NextDouble() * (25f - 5f));}
            else if (StarIs.Temp >= 6000)   {StarIs.Spec = 3; StarIs.Luminos = 1.5f + (Rand.NextDouble() * (5f - 1.5f));}
            else if (StarIs.Temp >= 5200)   {StarIs.Spec = 4; StarIs.Luminos = 0.6f + (Rand.NextDouble() * (1.5f - 0.6f));}
            else if (StarIs.Temp >= 3700)   {StarIs.Spec = 5; StarIs.Luminos = 0.08f + (Rand.NextDouble() * (1.5f - 0.08f));}
            else                            {StarIs.Spec = 6; StarIs.Luminos = 0.001f + (Rand.NextDouble() * (0.08f - 0.001f));}
            
            double normalizedTemp = StarIs.Temp / 5778.0;
            StarIs.StarName = "RS-" + seed + "-" + Rand.Next(10000,99999);
            StarIs.Mass = Math.Pow(StarIs.Luminos, 1.0 / 3.5);
            StarIs.Radius = Math.Sqrt(StarIs.Luminos) / Math.Pow(normalizedTemp, 2.0);

            string path = "stars.csv";

            if (!csv_toggle)
            {
                Console.WriteLine("\n" + new string('=', 108));
                Console.WriteLine($"| System: {StarIs.StarName}");
                Console.WriteLine(new string('=',108));

                Console.WriteLine($"| {"Star", -32} | {"S.C.", -12} | {"Temp (K)", -12} | {"Luminos (L)", -12} | {"Mass (M)", -10} | {"Radius (R)", -11} |");
                Console.WriteLine("+" + new string('-', 34) + "+" + new string('-', 14) + "+" + new string('-', 14) + "+" + new string('-', 14) + "+" + new string('-', 12) + "+" + new string('-', 13) + "+");

                Console.WriteLine($"| {StarIs.StarName, -32} | {Spec[StarIs.Spec], -12} | {StarIs.Temp, -12:F0} | {StarIs.Luminos, -12:F2} | {StarIs.Mass, -10:F2} | {StarIs.Radius, -11:F2} |");
                Console.WriteLine(new string('-', 108));

                Console.WriteLine($"| {"№", 1} | {"Planet", -28} | {"A.U.", -12} | {"Albedo", -12} | {"Radius (km)", -12} | " + $"{"Eff. Temp. (K)", -24} |");
                Console.WriteLine("+" + new string('-', 3) + "+" + new string('-', 30) + "+" + new string('-', 14) + "+" + new string('-', 14) + "+" + new string('-', 14) + "+" + new string('-', 26) + "+");
            } 
            else
            {
                string csvData = Invariant($"{StarIs.StarName};{Spec[StarIs.Spec]};{StarIs.Temp};{StarIs.Luminos};{StarIs.Mass};{StarIs.Radius}");
                string[] text = {"Star;S.C.;Temp;Luminos;Mass;Radius", csvData, "№;Planet;A.U.;Albedo;Radius;Eff. Temp"};
                File.WriteAllLines(path, text);
            }

            int planetCount = Rand.Next(1, 16);
            
            for (int i = 0; i < planetCount; i++)
            {
                StarIs.Planets[i].PlanetName = StarIs.StarName + "-" + (i+1);
                if (i > 0) StarIs.Planets[i].ao = (Settings.PlanetDistanceCoef + Rand.NextDouble()) * (i+1) + (Rand.NextSingle() + StarIs.Planets[i-1].ao);
                else StarIs.Planets[i].ao = (Settings.PlanetDistanceCoef + Rand.NextDouble()) * (i+1);
                StarIs.Planets[i].albedo = Rand.NextSingle();
                StarIs.Planets[i].radius = Rand.Next(1000, 153000); // Max. in radius this the HAT-P-67b.
                
                double calculatedTemp = Math.Pow(((StarIs.Luminos*energySun) * (1 - StarIs.Planets[i].albedo)) / (16 * 3.14 * SB_const * Math.Pow((StarIs.Planets[i].ao * au), 2)), 1.0/4.0);
                StarIs.Planets[i].effective_temp = calculatedTemp;
                if (!csv_toggle)
                {
                    Console.WriteLine($"| {i + 1, 1} | {StarIs.Planets[i].PlanetName, -28} | {StarIs.Planets[i].ao, -12:F2} | {StarIs.Planets[i].albedo, -12:F2} | {StarIs.Planets[i].radius, -12} | {StarIs.Planets[i].effective_temp, -24:F0} |");
                }
                else
                {
                    string csvData = Invariant($"{i+1};{StarIs.Planets[i].PlanetName};{StarIs.Planets[i].ao};{StarIs.Planets[i].albedo};{StarIs.Planets[i].radius};{StarIs.Planets[i].effective_temp}");
                    string[] text = {csvData};
                    File.AppendAllLines(path, text);
                }
                
            }

            Console.WriteLine((!csv_toggle)?("" + new string('-', 108)):(".CSV file is created"));
            
        }
        static void Main(string[] args = null!)
        {
            Random temp = new Random();
            int n;
            if (args == null || args.Length == 0) StarGen(temp.Next(), false);
            else {
                if (args[0] == "--help")
                {
                    Console.WriteLine("StarGenApp [count of generation] [seed]");
                    return;
                }

                if (args[0] == "--about")
                {
                    Console.WriteLine("StarGenApp - Version: 1.2\n© NeverRadus7 - GNU - 2026\nhttps://github.com/NeverRadus7/StarGenApp");
                    return;
                }

                if (args.Length == 1)
                {
                    StarGen(temp.Next(), bool.Parse(args[0]));
                }
                else if (args.Length == 2)
                {
                    StarGen(int.Parse(args[1]), bool.Parse(args[0]));
                }
                else if (args.Length == 3)
                {
                    n = int.Parse(args[3]);
                    for (int i = 0; i < n; i++)
                    {
                        StarGen(int.Parse(args[1]), false);
                    }
                }
            }
        }
    }
}
