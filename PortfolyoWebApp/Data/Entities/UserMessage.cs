namespace PortfolyoWebApp.Data.Entities
{
    // "UserMessage" -> İletişim formundan gelen mesajlar
    // Case'in Görev 3'ünde bahsedilen "okundu/okunmadı" mantığı 
    // burada IsRead alanı ile yönetilecek.
    public class UserMessage
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string MessageBody { get; set; }

        // IsRead -> Admin mesaj detayına tıklayınca bu "true" olacak.
        // Varsayılan değeri "false" (yeni gelen mesaj = okunmamış).
        public bool IsRead { get; set; }
    }
}