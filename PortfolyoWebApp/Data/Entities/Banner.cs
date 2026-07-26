namespace PortfolyoWebApp.Data.Entities
{
    // "Banner" -> Ana sayfanın en üstündeki büyük tanıtım/slider alanı
    public class Banner
    {
        public int Id { get; set; }

        // Banner görselinin dosya yolu
        public string ImageUrl { get; set; }

        // Banner üzerindeki başlık (örn: "Merhaba, Ben Ahmet Yasin")
        public string Title { get; set; }

        // Banner üzerindeki alt açıklama metni
        public string Description { get; set; }
    }
}