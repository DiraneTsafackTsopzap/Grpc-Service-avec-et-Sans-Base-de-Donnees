using Dapper;
using DataAccess.CRUD.DapperContext;
using DataAccess.CRUD.Modeles;
using Npgsql;

namespace DataAccess.CRUD.Repositories
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly DapperDbContext dapperDbContext;

        public EtudiantRepository(DapperDbContext dapper)
        {
            this.dapperDbContext = dapper;
        }

        public Etudiant AddEtudiant(Etudiant etudiant_)
        {
            using var connection = new NpgsqlConnection(dapperDbContext.Connection.ConnectionString);
            connection.Open();

            var exists = EtudiantExists(etudiant_.id);

            if (exists)
            {
                const string updateQuery = @"
                UPDATE Etudiants
                SET nom = @nom, prenom = @prenom, ville = @ville
                WHERE id = @id";

                var updated = connection.Execute(updateQuery, etudiant_);
                return updated > 0 ? etudiant_ : null;
            }
            else
            {
                const string insertQuery = @"
                INSERT INTO Etudiants (id, nom, prenom, ville, created_at, deleted_at)
                VALUES (@id, @nom, @prenom, @ville, @created_at, NULL)";

                var inserted = connection.Execute(insertQuery, etudiant_);
                return inserted > 0 ? etudiant_ : null;
            }
        }

        public bool EtudiantExists(Guid id)
        {
            const string query = "SELECT COUNT(1) FROM Etudiants WHERE id = @id";
            using var connection = new NpgsqlConnection(dapperDbContext.Connection.ConnectionString);
            connection.Open();
            return connection.ExecuteScalar<bool>(query, new { id });
        }

        public Etudiant GetEtudiantById(Guid id)
        {
            const string query = "SELECT * FROM Etudiants WHERE id = @id AND deleted_at IS NULL";

            using var connection = new NpgsqlConnection(dapperDbContext.Connection.ConnectionString);
            connection.Open();

            return connection.QueryFirstOrDefault<Etudiant>(query, new { id });
        }

        public List<Etudiant> GetEtudiant()
        {
            const string query = "SELECT * FROM Etudiants WHERE deleted_at IS NULL";
            using var connection = new NpgsqlConnection(dapperDbContext.Connection.ConnectionString);
            connection.Open();
            return connection.Query<Etudiant>(query).ToList();
        }

        public Etudiant HardDeleteEtudiantById(Guid id)
        {
            var etudiant = GetEtudiantById(id);
            if (etudiant == null) return null;

            const string query = "DELETE FROM Etudiants WHERE id = @id";
            using var connection = new NpgsqlConnection(dapperDbContext.Connection.ConnectionString);
            connection.Open();
            var deleted = connection.Execute(query, new { id });

            return deleted > 0 ? etudiant : null;
        }

        public bool SoftEtudiantTeamById(Guid id)
        {
            const string query = "UPDATE Etudiants SET deleted_at = @deletedAt WHERE id = @id";
            var deletedAt = DateTime.UtcNow;

            using var connection = new NpgsqlConnection(dapperDbContext.Connection.ConnectionString);
            connection.Open();
            var updated = connection.Execute(query, new { id, deletedAt });
            return updated > 0;
        }
    }
}