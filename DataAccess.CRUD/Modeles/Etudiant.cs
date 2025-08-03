namespace DataAccess.CRUD.Modeles
{
    public class Etudiant
    {
        public Guid id { get; set; }
        public string nom { get; set; } = "";
        public string prenom { get; set; } = "";
        public string ville { get; set; } = "";

        public DateTime deleted_at { get; set; }

        public DateTime created_at { get; set; }

        public Etudiant()
        {
            id = Guid.NewGuid();
            created_at = DateTime.Now;
        }
    }
}
