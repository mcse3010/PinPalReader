using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace PinPalReader
{
    public class PPContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options) =>
            options.UseSqlite("Data Source=C:\\temp\\pinpal\\pinpal.sqlite");

        public DbSet<Ball> Balls { get; set; }
        public DbSet<Frame> Frames { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<House> Houses { get; set; }
        public DbSet<League> Leagues { get; set; }
        public DbSet<Pattern> Patterns { get; set; }
        public DbSet<Week> Weeks { get; set; }


    }
    public abstract class Lookup
    {
        [Key]
        [Column("pk")]
        public int PK { get; set; }

        [Column("name")]
        public string Name { get; set; }
    }
    [Table("ball")]
    public class Ball : Lookup
    {
        
    }


    [Table("frame")]
    public class Frame
    {
        [Key]
        [Column("pk")]
        public int PK { get; set; }
        
        [Column("gameFk")]
        public int GameFk { get; set; }

        [Column("weekFk")]
        public int WeekFk { get; set; }
        
        [Column("leagueFk")]
        public int LeagueFk { get; set; }
        [Column("ballFk")]
        public int BallFk { get; set; }
        [Column("frameNum")]
        public int FrameNum { get; set; }
        [Column("pins")]
        public int Pins { get; set; }
        [Column("scores")]
        public int Scores { get; set; }
        [Column("score")]
        public int Score { get; set; }
        [Column("flags")]
        public int Flags { get; set; }
    }
    
    [Table("game")]
    public class Game
    {
        [Key]
        [Column("pk")]
        public int PK { get; set; }

        [Column("weekFk")]
        public int WeekFk { get; set; }
        
        [Column("leagueFk")]
        public int LeagueFk { get; set; }
        [Column("ballFk")]
        public int BallFk { get; set; }
        [Column("patternFk")]
        public int PatternFk { get; set; }
        [Column("houseFk")]
        public int HouseFk { get; set; }
        [Column("score")]
        public int Score { get; set; }
        [Column("frame")]
        public int Frame { get; set; }
        [Column("flags")]
        public int Flags { get; set; }
        [Column("singlePinSpareScore")]
        public int SinglePinSpareScore { get; set; }
        [Column("notes")]
        public string Notes{ get; set; }

        [ForeignKey("WeekFk")]
        public Week Week { get; set; }

    }

    [Table("house")]
    public class House : Lookup
    {

    }

    [Table("league")]
    public class League
    {
        [Key]
        [Column("pk")]
        public int PK { get; set; }

        [Column("ballFk")]
        public int BallFk { get; set; }
        
        [Column("patternFk")]
        public int PatternFk { get; set; }

        [Column("houseFk")]
        public int HouseFk { get; set; }

        [Column("name")]
        public string Name { get; set; }
        
        [Column("games")]
        public int Games { get; set; }
        
        [Column("Notes")]
        public string Notes { get; set; }

        /// <summary>
        /// Column contains flags that indicate the type of league -- League type 0 is a league, type 1 is a tournament
        /// </summary>
        [Column("Flags")]
        public int Flags { get; set; }
    }

    [Table("pattern")]
    public class Pattern : Lookup
    {

    }

    
    [Table("week")]
    public class Week
    {
        [Key]
        [Column("pk")]
        public int PK { get; set; }
        
        [Column("leagueFk")]
        public int LeagueFk { get; set; }

        [Column("ballFk")]
        public int BallFk { get; set; }
        
        [Column("patternFk")]
        public int PatternFk { get; set; }

        [Column("houseFk")]
        public int HouseFk { get; set; }

        [Column("date")]
        public double Date { get; set; }
        
        [Column("notes")]
        public string Notes { get; set; }
    }
}
