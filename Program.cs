using System;
using System.IO;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;

namespace PinPalReader
{
    class Program
    {
        private static readonly DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        private const string dPropFn = "C:\\temp\\pinpal\\plist.xml";
        private const string dSqlFn = "C:\\temp\\pinpal\\pinpal.sqlite";

        static void Main(string[] args)
        {
            //ExtractDb("C:\\temp\\pinpal\\backup.pinpal");

            using (var db = new PPContext())
            {
                Console.WriteLine("Defined Balls:");
                foreach (var lookup in db.Balls)
                {
                    Console.WriteLine($"\t{lookup.Name} ({lookup.PK})");
                }

                Console.WriteLine("Defined Houses:");
                foreach (var lookup in db.Houses)
                {
                    Console.WriteLine($"\t{lookup.Name} ({lookup.PK})");
                }

                Console.WriteLine("Defined Patterns:");
                foreach (var lookup in db.Patterns)
                {
                    Console.WriteLine($"\t{lookup.Name} ({lookup.PK})");
                }
                
                Console.WriteLine("Tournaments:");
                foreach (var g in db.Leagues.Where(l => l.Flags == 1))
                {
                    Console.WriteLine($"\t{g.Name} ({g.Flags})");
                }

                Console.WriteLine("Leagues:");
                foreach (var g in db.Leagues.Where(l => l.Flags == 0))
                {
                    Console.WriteLine($"\t{g.Name} ({g.Flags})");
                }

                Console.WriteLine("Games by date:");

                var result = db.Games
                    .Include(g => g.Week)
                    .GroupBy(keySelector: g => g.Week.Date)
                    .Select( g => new 
                    {
                        g.Key,
                        Count = g.Count(),
                        Average = g.Average(i => i.Score)
                    });

                foreach (var g in result)
                {
                    var dt = epoch.AddSeconds(g.Key);

                    Console.WriteLine($"{dt:d}: {g.Average:F1} ({g.Count} games)");
                }

                // Get his best game
                var game = db.Games.Include(g => g.Week).First(g => g.PK == 7);
                var frames = db.Frames.Where(f => f.GameFk == 7);

                Console.WriteLine($"Game {epoch.AddSeconds(game.Week.Date):d} ({game.Score})");

                // Loop frames
                foreach (var frame in frames)
                {
                    Console.WriteLine($"Frame #:{frame.FrameNum} P:{frame.Pins} S:{frame.Score} Ss:{frame.Scores} F:{frame.Flags}");
                }

            }
        }

        private static void ExtractDb(string sourceFn)
        {
            //Read into memory
            byte[] bytes = File.ReadAllBytes(sourceFn);

            // Find index of first null (immediately after </plist>)

            int firstNull = bytes.IndexOf((byte) 0); //0 is NUL

            //Extract the plist
            byte[] plist = new byte[firstNull];
            Array.Copy(bytes, plist, plist.Length);



            File.WriteAllBytes(dPropFn, plist);
            string nText = File.ReadAllText(dPropFn);
            // Drop any trailing nulls
            nText = nText.Substring(0, nText.LastIndexOf("</plist>") + "</plist>".Length);
            File.WriteAllText(dPropFn, nText);
            
            
            byte[] sqlite = new byte[bytes.Length - 4096];
            Array.Copy(bytes, 4096, sqlite, 0, sqlite.Length);

            File.WriteAllBytes(dSqlFn, sqlite);

        }
    }
}
