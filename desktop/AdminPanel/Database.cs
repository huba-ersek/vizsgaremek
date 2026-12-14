using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MySqlConnector;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows;

namespace AdminPanel
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
    internal class DisplayAttribute : Attribute
    {
        public string DisplayName { get; protected set; }
        public DisplayAttribute(string displayName)
        {
            DisplayName = displayName;
        }
    }

    internal static class DatabaseConstants
    {
        public const string USERS_TABLE = "users";
        public const string ALLERGENES_TABLE = "allergenes";
        public const string USER_ALLERGIES_TABLE = "user_allergies";
        public const string ITEMS_TABLE = "items";
        public const string ITEM_ALLERGENES_TABLE = "item_allergenes";

        public const string DATABASE_SERVER = "localhost";
        public const ushort DATABASE_PORT = 3306;
        public const string DATABASE_NAME = "fitness";
        public const string DATABASE_USERNAME = "root";
        public const string DATABASE_PASSWORD = "";
    }

    internal class FitnessContext : DbContext
    {
        static readonly string CONN_STRING = $"server={DatabaseConstants.DATABASE_SERVER};" +
            $"port={DatabaseConstants.DATABASE_PORT};" +
            $"database={DatabaseConstants.DATABASE_NAME};" +
            $"uid={DatabaseConstants.DATABASE_USERNAME};" +
            $"pwd={DatabaseConstants.DATABASE_PASSWORD};";

        public DbSet<User> Users { get; set; }
        public DbSet<Allergene> Allergenes { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<UserAllergies> UserAllergies { get; set; }
        public DbSet<ItemAllergenes> ItemAllergenes { get; set; }

        public static bool IsTableImmutable(string name)
        {
            return name == DatabaseConstants.ALLERGENES_TABLE;
        }

        public IQueryable<object>? GetSetByTableName(string? tableName)
        {
            if (tableName == null) return null;
            return tableName switch
            {
                DatabaseConstants.USERS_TABLE => Users.Include(u => u.Allergies),
                DatabaseConstants.ALLERGENES_TABLE => Allergenes.Include(a => a.Users),
                DatabaseConstants.USER_ALLERGIES_TABLE => UserAllergies,
                DatabaseConstants.ITEMS_TABLE => Items,
                DatabaseConstants.ITEM_ALLERGENES_TABLE => ItemAllergenes,
                _ => null
            };
        }

        // AI generated
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasMany(u => u.Allergies)
                .WithMany(a => a.Users)
                .UsingEntity<UserAllergies>(
                    r => r.HasOne(ua => ua.Allergene)
                          .WithMany()
                          .HasForeignKey(ua => ua.AllergeneId),
                    l => l.HasOne(ua => ua.User)
                          .WithMany()
                          .HasForeignKey(ua => ua.UserId));
            modelBuilder.Entity<Item>()
                .HasMany(i => i.Allergenes)
                .WithMany(a => a.Items)
                .UsingEntity<ItemAllergenes>(
                    r => r.HasOne(ia => ia.Allergene)
                          .WithMany()
                          .HasForeignKey(ia => ia.AllergeneId),
                    l => l.HasOne(ia => ia.Item)
                          .WithMany()
                          .HasForeignKey(ia => ia.ItemId));
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            try
            {
                using var conn = new MySqlConnection(CONN_STRING);
                optionsBuilder.UseMySql(CONN_STRING, ServerVersion.AutoDetect(conn));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Hiba az adatbázishoz csatlakozás közben:\n\n{ex.Message}\n\nAz OK gombra kattintva a program kilép!",
                    "Hiba",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                Environment.Exit(-1);
            }
        }
    }

    [Table(DatabaseConstants.USERS_TABLE), Display("Felhasználók")]
    internal class User
    {
        [Key, Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        [Column("email")]
        public string Email { get; set; } = string.Empty;
        [Column("password")]
        public string Password { get; set; } = string.Empty;
        [Column("gender")]
        public int Gender { get; set; }
        [Column("weight")]
        public double Weight { get; set; }
        [Column("age")]
        public int Age { get; set; }
        [Column("height")]
        public double Height { get; set; }
        [Column("score")]
        public int Score { get; set; }
        [Column("streak")]
        public int Streak { get; set; }

        public ICollection<Allergene> Allergies { get; set; } = [];

        public override string ToString() => Name;
    }

    [Table(DatabaseConstants.ALLERGENES_TABLE), Display("Allergének")]
    internal class Allergene
    {
        [Key, Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = [];
        public ICollection<Item> Items { get; set; } = [];

        public override string ToString() => Name;
    }

    [Table(DatabaseConstants.USER_ALLERGIES_TABLE), PrimaryKey(nameof(UserId), nameof(AllergeneId))]
    internal class UserAllergies
    {
        [Column("user_id")]
        public int UserId { get; set; }
        [Column("allergene_id")]
        public int AllergeneId { get; set; }

        public User User { get; set; } = new User();
        public Allergene Allergene { get; set; } = new Allergene();
    }

    [Table(DatabaseConstants.ITEMS_TABLE), Display("Élelmiszerek")]
    internal class Item
    {
        [Key, Column("id")]
        public int Id { get; set; }
        [Column("name")]
        public string Name { get; set; } = string.Empty;
        [Column("calories")]
        public double Calories { get; set; }
        [Column("carbohydrates")]
        public double Carbohydrates { get; set; }
        [Column("fat")]
        public double Fat { get; set; }
        [Column("protein")]
        public double Protein { get; set; }

        public ICollection<Allergene> Allergenes { get; set; } = [];

        public override string ToString() => Name;
    }

    [Table(DatabaseConstants.ITEM_ALLERGENES_TABLE), PrimaryKey(nameof(ItemId), nameof(AllergeneId))]
    internal class ItemAllergenes
    {
        [Column("item_id")]
        public int ItemId { get; set; }
        [Column("allergene_id")]
        public int AllergeneId { get; set; }

        public Item Item { get; set; } = new Item();
        public Allergene Allergene { get; set; } = new Allergene();
    }
}
