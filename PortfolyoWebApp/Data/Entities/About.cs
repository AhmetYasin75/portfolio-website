namespace PortfolyoWebApp.Data.Entities
{
    // "About" entity'si, sitenin "Hakkımda" bölümünü besleyecek.
    // Hoca'nın stiline uygun olarak sade tutuyoruz - [Required] gibi
    // attribute'lar kullanmıyoruz, sadece gerekli property'ler var.
    public class About
    {
        // Id -> Primary Key. EF Core, ismi "Id" olan property'yi 
        // otomatik olarak birincil anahtar kabul eder (Convention over Configuration).
        public int Id { get; set; }

        // Title -> Örn: "Merhaba, Ben Ahmet"
        public string Title { get; set; }

        // Description -> Hakkımda paragrafı (uzun metin içerebilir)
        public string Description { get; set; }

        // ImageUrl -> Profil fotoğrafının dosya yolu (örn: "/images/profile.jpg")
        // Not: Resmin kendisi değil, sadece nerede durduğunun bilgisi (path) tutulur.
        // Fiziksel dosya wwwroot/images klasöründe duracak.
        public string ImageUrl { get; set; }
    }
}