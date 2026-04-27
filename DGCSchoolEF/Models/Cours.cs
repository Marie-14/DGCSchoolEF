namespace DGCSchoolEF.Models
{
    public class Cours
    {
        public int Id { get; set; }
        public required string Titre { get; set; }
        public int? ProfesseurId { get; set; }
        public Professeur? Professeurs { get; set; }
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}