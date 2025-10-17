using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace eticaret.Models;

public partial class EticaretContext : DbContext
{
    public EticaretContext()
    {
    }

    public EticaretContext(DbContextOptions<EticaretContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Adresler> Adreslers { get; set; }

    public virtual DbSet<AltKategori> AltKategoris { get; set; }

    public virtual DbSet<AnaKategori> AnaKategoris { get; set; }

    public virtual DbSet<Kullanici> Kullanicis { get; set; }

    public virtual DbSet<KullaniciBilgileri> KullaniciBilgileris { get; set; }

    public virtual DbSet<Misafir> Misafirs { get; set; }

    public virtual DbSet<MisafirDetay> MisafirDetays { get; set; }

    public virtual DbSet<SiparisDetay> SiparisDetays { get; set; }

    public virtual DbSet<Siparisler> Siparislers { get; set; }

    public virtual DbSet<SohbetMesajlari> SohbetMesajlaris { get; set; }

    public virtual DbSet<SohbetOturumlari> SohbetOturumlaris { get; set; }

    public virtual DbSet<UrunDetay> UrunDetays { get; set; }

    public virtual DbSet<UrunGorsel> UrunGorsels { get; set; }

    public virtual DbSet<Urunler> Urunlers { get; set; }

    public virtual DbSet<Vergi> Vergis { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=NOCE1\\NOCE;Database=eticaret;User Id=sa;Password=1;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Adresler>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Adresler__3213E83F4B23AB44");

            entity.ToTable("Adresler");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AcikAdres)
                .HasMaxLength(250)
                .HasColumnName("acik_adres");
            entity.Property(e => e.AdSoyad)
                .HasMaxLength(100)
                .HasColumnName("ad_soyad");
            entity.Property(e => e.Baslik)
                .HasMaxLength(100)
                .HasColumnName("baslik");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.GuncellemeTarihi)
                .HasColumnType("datetime")
                .HasColumnName("guncelleme_tarihi");
            entity.Property(e => e.Il)
                .HasMaxLength(50)
                .HasColumnName("il");
            entity.Property(e => e.Ilce)
                .HasMaxLength(50)
                .HasColumnName("ilce");
            entity.Property(e => e.Mahalle)
                .HasMaxLength(100)
                .HasColumnName("mahalle");
            entity.Property(e => e.MisafirId).HasColumnName("misafir_id");
            entity.Property(e => e.OlusturmaTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("olusturma_tarihi");
            entity.Property(e => e.PostaKodu)
                .HasMaxLength(10)
                .HasColumnName("posta_kodu");
            entity.Property(e => e.Telefon)
                .HasMaxLength(20)
                .HasColumnName("telefon");
            entity.Property(e => e.Varsayilan)
                .HasDefaultValue(false)
                .HasColumnName("varsayilan");

            entity.HasOne(d => d.Misafir).WithMany(p => p.Adreslers)
                .HasForeignKey(d => d.MisafirId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_adresler_misafir");
        });

        modelBuilder.Entity<AltKategori>(entity =>
        {
            entity.ToTable("AltKategori");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.AltkategoriId).HasColumnName("Altkategori_id");
            entity.Property(e => e.AnaKategoriId).HasColumnName("AnaKategori_id");
            entity.Property(e => e.KategoriAdi)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<AnaKategori>(entity =>
        {
            entity.ToTable("AnaKategori");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.KategoriAdi)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Kategori_Adi");
        });

        modelBuilder.Entity<Kullanici>(entity =>
        {
            entity.ToTable("Kullanici");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Durum).HasColumnName("durum");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("username");
        });

        modelBuilder.Entity<KullaniciBilgileri>(entity =>
        {
            entity.ToTable("Kullanici_Bilgileri");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ad");
            entity.Property(e => e.KullaniciId).HasColumnName("kullanici_id");
            entity.Property(e => e.Mail)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("mail");
            entity.Property(e => e.Soyad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("soyad");
            entity.Property(e => e.Telefon)
                .HasMaxLength(11)
                .IsUnicode(false)
                .HasColumnName("telefon");
            entity.Property(e => e.Yetki).HasColumnName("yetki");
        });

        modelBuilder.Entity<Misafir>(entity =>
        {
            entity.ToTable("Misafir");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Durum).HasColumnName("durum");
            entity.Property(e => e.Isim)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("isim");
            entity.Property(e => e.Kod)
                .HasMaxLength(4)
                .IsFixedLength()
                .HasColumnName("kod");
            entity.Property(e => e.Mail)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("mail");
            entity.Property(e => e.Sifre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("sifre");
        });

        modelBuilder.Entity<MisafirDetay>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Misafir_Detay");

            entity.Property(e => e.Adres)
                .HasColumnType("text")
                .HasColumnName("adres");
            entity.Property(e => e.Cinsiyet)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("cinsiyet");
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Il).HasColumnName("il");
            entity.Property(e => e.Ilce).HasColumnName("ilce");
            entity.Property(e => e.Musteriid).HasColumnName("musteriid");
            entity.Property(e => e.Tc)
                .HasColumnType("text")
                .HasColumnName("tc");
            entity.Property(e => e.Telefon)
                .HasColumnType("text")
                .HasColumnName("telefon");
        });

        modelBuilder.Entity<SiparisDetay>(entity =>
        {
            entity.ToTable("SiparisDetay");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adet).HasColumnName("adet");
            entity.Property(e => e.Beden)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("beden");
            entity.Property(e => e.Fiyat)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("fiyat");
            entity.Property(e => e.Renk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("renk");
            entity.Property(e => e.Siparisid).HasColumnName("siparisid");
            entity.Property(e => e.Urunid).HasColumnName("urunid");
        });

        modelBuilder.Entity<Siparisler>(entity =>
        {
            entity.ToTable("Siparisler");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Durum).HasColumnName("durum");
            entity.Property(e => e.Indirim)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("indirim");
            entity.Property(e => e.Musteriid).HasColumnName("musteriid");
            entity.Property(e => e.Siparisnotu)
                .HasColumnType("text")
                .HasColumnName("siparisnotu");
            entity.Property(e => e.Tarih).HasColumnName("tarih");
            entity.Property(e => e.Toplam)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("toplam");
        });

        modelBuilder.Entity<SohbetMesajlari>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SohbetMe__3214EC07114D2F07");

            entity.ToTable("SohbetMesajlari");

            entity.Property(e => e.GonderenAdi).HasMaxLength(100);
            entity.Property(e => e.GonderenTuru).HasMaxLength(20);
            entity.Property(e => e.GonderimTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
        });

        modelBuilder.Entity<SohbetOturumlari>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SohbetOt__3214EC07D1187203");

            entity.ToTable("SohbetOturumlari");

            entity.HasIndex(e => e.OturumKodu, "UQ__SohbetOt__6E32638814E32357").IsUnique();

            entity.Property(e => e.BaslangicTarihi)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.BitisTarihi).HasColumnType("datetime");
            entity.Property(e => e.Durum)
                .HasMaxLength(20)
                .HasDefaultValue("Aktif");
            entity.Property(e => e.OturumKodu).HasMaxLength(50);
        });

        modelBuilder.Entity<UrunDetay>(entity =>
        {
            entity.ToTable("UrunDetay");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Beden)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("beden");
            entity.Property(e => e.Boy)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("boy");
            entity.Property(e => e.Numara).HasColumnName("numara");
            entity.Property(e => e.Renk)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("renk");
        });

        modelBuilder.Entity<UrunGorsel>(entity =>
        {
            entity.ToTable("UrunGorsel");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ad).IsUnicode(false);
        });

        modelBuilder.Entity<Urunler>(entity =>
        {
            entity.ToTable("Urunler");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Aciklama).HasColumnType("text");
            entity.Property(e => e.Alis).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.IndirimliFiyat).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Satis).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UrunAdi)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Vergi>(entity =>
        {
            entity.ToTable("Vergi");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adi)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
