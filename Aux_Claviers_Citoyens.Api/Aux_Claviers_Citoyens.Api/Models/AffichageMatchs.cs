using Aux_Claviers_Citoyens.Api.DTOs;

namespace Aux_Claviers_Citoyens.Api.Models;

public record AffichageMatchs(
    string IdTournoi,
    List<MatchResponseDto> Matchs,
    List<EquipeResponseDto> Equipes,
    List<RoundResponseDto> Rounds);
