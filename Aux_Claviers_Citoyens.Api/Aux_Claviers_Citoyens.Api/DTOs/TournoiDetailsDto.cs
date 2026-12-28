namespace Aux_Claviers_Citoyens.Api.DTOs
{
    public class TournoiDetailsDto : TournoiResponseDto
    {
        public List<RoundResponseDto> rounds {get;set;} = new List<RoundResponseDto>();
    }
}