namespace DGCSchoolEF.Models
{
    public class Professeur
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public required string Prenom { get; set; }
        public required string Matiere { get; set; }

        public ICollection<Cours> Cours { get; set; } = new List<Cours>();
    }
}