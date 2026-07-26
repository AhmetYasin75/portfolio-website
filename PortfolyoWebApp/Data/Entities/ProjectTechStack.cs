namespace PortfolyoWebApp.Data.Entities
{
    // "ProjectTechStack" -> Project ile TechStack arasındaki Many-to-Many
    // ilişkiyi kuran KÖPRÜ (junction) tablo.
    // Neden gerekli? Bir proje birden fazla teknoloji kullanır, 
    // bir teknoloji de birden fazla projede kullanılır. EF Core'un 
    // eski usul (Code-First) many-to-many kurulumunda bu ara tablo gerekir.
    public class ProjectTechStack
    {
        public int Id { get; set; }

        // Foreign Key -> Project tablosuna bağlanır
        public int ProjectId { get; set; }
        public Project Project { get; set; }

        // Foreign Key -> TechStack tablosuna bağlanır
        public int TechStackId { get; set; }
        public TechStack TechStack { get; set; }
    }
}