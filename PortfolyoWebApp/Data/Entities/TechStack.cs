namespace PortfolyoWebApp.Data.Entities
{
    // "TechStack" -> Kullanılan teknolojiler (React, .NET, SQL Server vb.)
    // Bir teknoloji birden fazla projede kullanılabilir -> bu yüzden 
    // Project ile arasında Many-to-Many ilişki var (köprü: ProjectTechStack)
    public class TechStack
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Bu teknolojinin kullanıldığı proje bağlantıları (köprü tablo listesi)
        public List<ProjectTechStack> ProjectTechStacks { get; set; }
    }
}