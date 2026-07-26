namespace PortfolyoWebApp.Data.Entities
{
    // "Experience" -> İş deneyimleri listesi
    public class Experience
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Company { get; set; }
        public int StartYear { get; set; }

        // EndYear -> Nullable, çünkü hâlâ o işte çalışıyor olabilir (örn: "Halen")
        public string? EndYear { get; set; }
    }
}