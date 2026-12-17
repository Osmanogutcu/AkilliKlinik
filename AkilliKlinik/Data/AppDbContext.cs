using AkilliKlinik.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace AkilliKlinik.Data;

public class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Kisi> Kisiler { get; set; }
    public DbSet<Hasta> Hastalar { get; set; }
    public DbSet<Doktor> Doktorlar { get; set; }
    public DbSet<Kullanici> Kullanicilar { get; set; }
    public DbSet<Randevu> Randevular { get; set; }
    public DbSet<Muayene> Muayeneler { get; set; }
    public DbSet<Ilac> Ilaclar { get; set; }
    public DbSet<Recete> Receteler { get; set; }
    public DbSet<ReceteDetay> ReceteDetaylari { get; set; }
    public DbSet<IslemLog> IslemLoglar { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var basePath = File.Exists(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
                ? AppContext.BaseDirectory
                : Directory.GetCurrentDirectory();

            var configuration = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Kisi>()
            .HasIndex(k => k.TCKimlik)
            .IsUnique();

        modelBuilder.Entity<Recete>()
            .HasIndex(r => r.ReceteKodu)
            .IsUnique();

        modelBuilder.Entity<Kullanici>()
            .HasIndex(u => u.KullaniciAdi)
            .IsUnique();

        modelBuilder.Entity<Doktor>()
            .Property(d => d.MuayeneUcreti)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Hasta)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.HastaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Randevu>()
            .HasOne(r => r.Doktor)
            .WithMany(d => d.Randevular)
            .HasForeignKey(r => r.DoktorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Kullanici>()
            .HasOne(u => u.Doktor)
            .WithMany()
            .HasForeignKey(u => u.DoktorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Doktor>().HasData(
            new Doktor
            {
                Id = 1,
                TCKimlik = "10000000146",
                Ad = "Ahmet",
                Soyad = "Yılmaz",
                Telefon = "05321112233",
                DogumTarihi = new DateTime(1975, 4, 12),
                Unvan = "Prof. Dr.",
                Brans = "Kardiyoloji",
                OdaNo = "101",
                MuayeneUcreti = 1500.00m
            },
            new Doktor
            {
                Id = 2,
                TCKimlik = "20000000246",
                Ad = "Ayşe",
                Soyad = "Kaya",
                Telefon = "05332223344",
                DogumTarihi = new DateTime(1982, 8, 25),
                Unvan = "Uzm. Dr.",
                Brans = "Dahiliye",
                OdaNo = "102",
                MuayeneUcreti = 1200.00m
            },
            new Doktor
            {
                Id = 3,
                TCKimlik = "30000000346",
                Ad = "Mehmet",
                Soyad = "Demir",
                Telefon = "05343334455",
                DogumTarihi = new DateTime(1979, 11, 5),
                Unvan = "Doç. Dr.",
                Brans = "Nöroloji",
                OdaNo = "201",
                MuayeneUcreti = 1400.00m
            }
        );

        modelBuilder.Entity<Hasta>().HasData(
            new Hasta
            {
                Id = 4,
                TCKimlik = "40000000446",
                Ad = "Zeynep",
                Soyad = "Arslan",
                Telefon = "05414445566",
                DogumTarihi = new DateTime(1990, 3, 18),
                KanGrubu = "A Rh+",
                Alerjiler = "Penisilin",
                KronikHastaliklar = "Hipertansiyon",
                SigortaTuru = "SGK"
            },
            new Hasta
            {
                Id = 5,
                TCKimlik = "50000000546",
                Ad = "Burak",
                Soyad = "Çelik",
                Telefon = "05425556677",
                DogumTarihi = new DateTime(1985, 7, 9),
                KanGrubu = "0 Rh+",
                Alerjiler = "Penisilin, Aspirin",
                KronikHastaliklar = "Astım",
                SigortaTuru = "Özel Sigorta"
            },
            new Hasta
            {
                Id = 6,
                TCKimlik = "60000000646",
                Ad = "Elif",
                Soyad = "Şahin",
                Telefon = "05436667788",
                DogumTarihi = new DateTime(1994, 12, 22),
                KanGrubu = "B Rh-",
                Alerjiler = "İbuprofen, Polen",
                KronikHastaliklar = "Tip 2 Diyabet",
                SigortaTuru = "SGK"
            }
        );

        modelBuilder.Entity<Ilac>().HasData(
            new Ilac
            {
                Id = 1,
                Barkod = "8699522090011",
                Ad = "Augmentin 1000 mg",
                EtkenMadde = "Amoksisilin (Penisilin)"
            },
            new Ilac
            {
                Id = 2,
                Barkod = "8699540010012",
                Ad = "Parol 500 mg",
                EtkenMadde = "Parasetamol"
            },
            new Ilac
            {
                Id = 3,
                Barkod = "8699569090013",
                Ad = "Nurofen 400 mg",
                EtkenMadde = "İbuprofen"
            },
            new Ilac
            {
                Id = 4,
                Barkod = "8699546010014",
                Ad = "Coraspin 100 mg",
                EtkenMadde = "Asetilsalisilik Asit (Aspirin)"
            },
            new Ilac
            {
                Id = 5,
                Barkod = "8699502090015",
                Ad = "Glucophage 1000 mg",
                EtkenMadde = "Metformin"
            }
        );

        modelBuilder.Entity<Kullanici>().HasData(
            new Kullanici
            {
                Id = 1,
                KullaniciAdi = "admin",
                Sifre = "1234",
                Rol = KullaniciRolu.Admin,
                DoktorId = null
            },
            new Kullanici
            {
                Id = 2,
                KullaniciAdi = "sekreter",
                Sifre = "1234",
                Rol = KullaniciRolu.Sekreter,
                DoktorId = null
            },
            new Kullanici
            {
                Id = 3,
                KullaniciAdi = "doktor",
                Sifre = "1234",
                Rol = KullaniciRolu.Doktor,
                DoktorId = 1
            }
        );
    }
}

