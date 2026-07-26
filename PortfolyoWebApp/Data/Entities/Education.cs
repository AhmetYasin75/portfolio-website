namespace PortfolyoWebApp.Data.Entities
{
    // "Education" -> Eğitim geçmişi (okul bilgileri) listesi
    public class Education
    {
        public int Id { get; set; }
        public string SchoolName { get; set; }
        public string Department { get; set; }

        // GPA -> Not ortalaması (ondalıklı sayı olduğu için "double")
        public double GPA { get; set; }

        public int StartYear { get; set; }

        // GraduationYear -> Nullable, çünkü okul hâlâ devam ediyor olabilir
        // (örn: "Devam Ediyor" yazısı da string olarak buraya yazılabilir)
        public string? GraduationYear { get; set; }

        public string Description { get; set; }
    }
}