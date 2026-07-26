namespace PortfolyoWebApp.Data.Entities
{
    // "Admin" entity'si, panele giriş yapacak yönetici bilgilerini tutar.
    // Not: Password burada düz metin (plain-text) olarak tutuluyor.
    // Gerçek bir production projede bu ASLA yapılmaz (hash'lenmesi gerekir),
    // ama case'in referans aldığı yapı bu şekilde, biz de tutarlılık için aynen uyguluyoruz.
    public class Admin
    {
        // Id -> Primary Key
        public int Id { get; set; }

        // UserName -> Login ekranında girilecek kullanıcı adı
        public string UserName { get; set; }

        // Password -> Login ekranında girilecek şifre (düz metin)
        public string Password { get; set; }

        // FullName -> Admin dashboard'unda "Hoş geldin, {FullName}" gibi göstermek için
        public string FullName { get; set; }

        // ImageUrl -> Admin profil fotoğrafı (opsiyonel olduğu için "?" ile nullable yaptık)
        public string? ImageUrl { get; set; }
    }
}