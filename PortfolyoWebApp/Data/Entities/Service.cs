namespace PortfolyoWebApp.Data.Entities
{
    // "Service" -> Sunulan hizmetler (örn: "Web Geliştirme", "UI/UX Tasarım")
    public class Service
    {
        public int Id { get; set; }

        // Icon -> Genelde bir icon-font class ismi tutulur (örn: "bi bi-code-slash")
        public string Icon { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}