namespace DGCSchoolEF.Models
{
    public class Etudiant
    {
        public int Id { get; set; }
        public required string Matricule { get; set; }
        public required string Nom { get; set; }
        public required string Prenom { get; set; }
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}