namespace PortfolyoWebApp.Data.Entities
{
    // "ContactInfo" -> İletişim bölümünde gösterilecek sabit bilgiler
    public class ContactInfo
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string LinkedinUrl { get; set; }
        public string GithubUrl { get; set; }
    }
}