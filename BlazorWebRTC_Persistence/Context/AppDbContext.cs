using BlazorWebRTC_Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorWebRTC_Persistence.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<AppUser, AppRole, Guid>(options)
    {

        public DbSet<Request> Requests { get; set; }
        public DbSet<UserFriend> UserFriends { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageRoom> MessageRooms { get; set; }

        // Tablolar ve iliþkiler oluþturulurken EF Core bu metodu çaðýrýr.
        // Burada "hangi tablo hangisine baðlý, silinince ne olsun" gibi kurallarý yazarýz (Fluent API).
        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tablolarýnýn ayarlarýný yükler. Silerseniz Identity tablolarý bozulur, mutlaka en üstte kalsýn.
            base.OnModelCreating(builder);

            // ================= REQUEST (Arkadaþlýk isteði) =================
            builder.Entity<Request>(e =>                        // Request tablosunun ayarlarýna baþla
            {
                e.HasOne(r => r.SenderUser)                     // Her isteðin BÝR göndereni vardýr
                 .WithMany()                                    // Bir kullanýcý ÇOK istek gönderebilir (AppUser'da karþýlýðý olan bir liste yok, o yüzden boþ)
                 .HasForeignKey(r => r.SenderUserId)            // Bu iliþkiyi tutan kolon: SenderUserId
                 .OnDelete(DeleteBehavior.Restrict);            // Kullanýcýnýn bekleyen isteði varsa kullanýcý silinemez (veri kaybýný önler)

                e.HasOne(r => r.ReceiverUser)                   // Her isteðin BÝR alýcýsý vardýr
                 .WithMany()                                    // Bir kullanýcý ÇOK istek alabilir
                 .HasForeignKey(r => r.ReceiverUserId)          // Bu iliþkiyi tutan kolon: ReceiverUserId
                 .OnDelete(DeleteBehavior.Restrict);            // Ayný þekilde silmeyi engeller
            });

            // ================= USERFRIEND (Arkadaþlýk) =================
            builder.Entity<UserFriend>(e =>                     // UserFriend tablosunun ayarlarýna baþla
            {
                e.HasMany(f => f.Users)                         // Bir arkadaþlýk kaydýnda ÇOK kullanýcý var (normalde 2 kiþi)
                 .WithMany(u => u.Friends);                     // Bir kullanýcý da ÇOK arkadaþlýk kaydýnda yer alabilir
                // Bu many-to-many iliþki için EF arka planda "AppUserUserFriend" ara tablosunu otomatik oluþturur.
                // Aslýnda bu blok yazýlmasa da EF iliþkiyi kendisi bulur. Okunurluk için açýkça yazdýk.
            });

            // ================= MESSAGEROOM (Sohbet odasý) =================
            builder.Entity<MessageRoom>(e =>                    // MessageRoom tablosunun ayarlarýna baþla
            {
                e.HasOne(r => r.SenderUser)                     // Odanýn BÝR baþlataný vardýr
                 .WithMany()                                    // Bir kullanýcý ÇOK oda baþlatabilir
                 .HasForeignKey(r => r.SenderUserId)            // Ýliþki kolonu: SenderUserId (Guid?, yani boþ olabilir)
                 .OnDelete(DeleteBehavior.SetNull);             // Kullanýcý silinirse oda kalýr, SenderUserId NULL yapýlýr

                e.HasOne(r => r.ReceiverUser)                   // Odanýn BÝR karþý tarafý vardýr
                 .WithMany()                                    // Bir kullanýcý ÇOK odada karþý taraf olabilir
                 .HasForeignKey(r => r.ReceiverUserId)          // Ýliþki kolonu: ReceiverUserId (Guid?)
                 .OnDelete(DeleteBehavior.SetNull);             // Kullanýcý silinirse ReceiverUserId NULL yapýlýr
            });

            // ================= MESSAGE (Mesaj) =================
            builder.Entity<Message>(e =>                        // Message tablosunun ayarlarýna baþla
            {
                e.HasOne(m => m.MessageRoom)                    // Her mesaj BÝR odaya aittir
                 .WithMany(r => r.Messages)                     // Bir odada ÇOK mesaj var (MessageRoom.Messages listesi)
                 .HasForeignKey(m => m.MessageRoomId)           // Ýliþki kolonu: MessageRoomId
                 .OnDelete(DeleteBehavior.Cascade);             // Oda silinirse içindeki bütün mesajlar da silinir

                e.HasOne(m => m.AppUser)                        // Her mesajý BÝR kullanýcý yazar
                 .WithMany()                                    // Bir kullanýcý ÇOK mesaj yazabilir
                 .HasForeignKey(m => m.AppUserId)               // Ýliþki kolonu: AppUserId
                 .OnDelete(DeleteBehavior.Restrict);            // Mesajý olan kullanýcý silinemez

                e.Property(m => m.MessageContent)               // MessageContent kolonu için:
                 .IsRequired()                                  // boþ olamaz (NOT NULL)
                 .HasMaxLength(2000);                           // en fazla 2000 karakter (isteðe baðlý, kendi sýnýrýnýzý koyun)
            });
        }





    }
}
