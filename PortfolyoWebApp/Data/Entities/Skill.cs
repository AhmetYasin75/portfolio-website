namespace PortfolyoWebApp.Data.Entities
{
    // "Skill" -> Yetenekler listesi (örn: "C#", "React", "SQL")
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // IsActive -> Admin panelden bu yeteneği yayında gösterip 
        // göstermeme kontrolü için (soft toggle)
        public bool IsActive { get; set; }
    }
}