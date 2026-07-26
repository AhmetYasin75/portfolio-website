namespace PortfolyoWebApp.Data.Entities
{
    // "Testimonial" -> Referans/tavsiye yazıları (müşteri yorumları)
    public class Testimonial
    {
        public int Id { get; set; }

        // Rating -> 1-5 arası yıldız puanı
        public int Rating { get; set; }

        public string Comment { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Initials -> Profil resmi yoksa baş harfler gösterilir (örn: "A.Y.")
        public string Initials { get; set; }

        // Title -> Yorumu yapan kişinin ünvanı (örn: "Proje Yöneticisi")
        public string Title { get; set; }
    }
}