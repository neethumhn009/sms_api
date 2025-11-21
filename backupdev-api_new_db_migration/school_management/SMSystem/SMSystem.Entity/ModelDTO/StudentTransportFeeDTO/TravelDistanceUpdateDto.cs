using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SMSystem.Entity.ModelDTO.StudentTransportFeeDTO;

public record class TravelDistanceUpdateDto
{
    [Required]
    [Precision(9, 6)]
    public decimal TravelDistance { get; set; }
}
