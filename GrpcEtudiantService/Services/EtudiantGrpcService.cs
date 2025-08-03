

using DataAccess.CRUD.Modeles;
using DataAccess.CRUD.Repositories;
using Grpc.Core;
using GrpcEtudiantService.Protos;

namespace GrpcEtudiantService.Services
{
    public class EtudiantGrpcService : EtudiantRepos.EtudiantReposBase


    {
        private readonly IEtudiantRepository repository;

        public EtudiantGrpcService(IEtudiantRepository repository)
        {
            this.repository = repository;
        }

        public override Task<EtudiantMessage> AddOrUpdateEtudiant(EtudiantMessage request, ServerCallContext context)
        {
            var etudiant = new Etudiant
            {
                //id = Guid.TryParse(request.Id, out var id) ? id : Guid.NewGuid(),
                id = Guid.NewGuid(), // Assuming new ID for each add operation
                nom = request.Nom,
                prenom = request.Prenom,
                ville = request.Ville,
                created_at = DateTime.TryParse(request.CreatedAt, out var createdAt) ? createdAt : DateTime.Now,
                deleted_at = DateTime.TryParse(request.DeletedAt, out var deletedAt) ? deletedAt : DateTime.MinValue
            };

            var result = repository.AddEtudiant(etudiant);
            return Task.FromResult(ToMessage(result));
        }

        public override Task<EtudiantMessage> GetEtudiantById(EtudiantRequest request, ServerCallContext context)
        {
            var etudiant = repository.GetEtudiantById(Guid.Parse(request.Id));
            return Task.FromResult(ToMessage(etudiant));
        }

        public override Task<EtudiantList> GetEtudiants(Empty request, ServerCallContext context)
        {
            var etudiants = repository.GetEtudiant();
            var response = new EtudiantList();
            response.Etudiants.AddRange(etudiants.Select(e => ToMessage(e)));
            return Task.FromResult(response);
        }

        public override Task<DeleteResponse> SoftDeleteEtudiant(EtudiantRequest request, ServerCallContext context)
        {
            var result = repository.SoftEtudiantTeamById(Guid.Parse(request.Id));
            return Task.FromResult(new DeleteResponse { Success = result });
        }

        public override Task<EtudiantMessage> HardDeleteEtudiant(EtudiantRequest request, ServerCallContext context)
        {
            var etudiant = repository.HardDeleteEtudiantById(Guid.Parse(request.Id));
            return Task.FromResult(ToMessage(etudiant));
        }

        private static EtudiantMessage ToMessage(Etudiant e)
        {
            if (e == null) return new EtudiantMessage();

            return new EtudiantMessage
            {
                Id = e.id.ToString(),
                Nom = e.nom,
                Prenom = e.prenom,
                Ville = e.ville,
                CreatedAt = e.created_at.ToString("o"),
                DeletedAt = e.deleted_at != DateTime.MinValue ? e.deleted_at.ToString("o") : ""
            };
        }
    }
}


// Attention ici : ds le cs.proj j'ai du ajouter   <Protobuf Include="Protos\etudiant.proto" GrpcServices="Both" />
// Jai enlever Server et mettre Both pour que le client (API Etudiant) puisse aussi utiliser le proto