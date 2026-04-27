namespace DGCSchoolEF.Models
{
    public class Inscription
    {
        public int EtudiantId { get; set; }
        public int CoursId { get; set; }
        public decimal? Note { get; set; }

        public Etudiant? Etudiant { get; set; }
        public Cours? Cours { get; set; }
    }
}