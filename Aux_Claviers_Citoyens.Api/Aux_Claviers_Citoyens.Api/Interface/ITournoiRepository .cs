using Aux_Claviers_Citoyens.Api.Repository;
using Aux_Claviers_Citoyens.Api.Models;
namespace Aux_Claviers_Citoyens.Api.Interface
{
    public interface ITournoiRepository
    {
        Task<List<Tournoi>> GetAllTournoisAsync();

    }
}