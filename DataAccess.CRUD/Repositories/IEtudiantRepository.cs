using DataAccess.CRUD.Modeles;

namespace DataAccess.CRUD.Repositories
{
    public interface IEtudiantRepository
    {
        Etudiant AddEtudiant(Etudiant Etudiant_);



        Etudiant GetEtudiantById(Guid Id);

        bool EtudiantExists(Guid teamId);
        bool SoftEtudiantTeamById(Guid id);

        List<Etudiant> GetEtudiant();

        Etudiant HardDeleteEtudiantById(Guid id);
    }
}
