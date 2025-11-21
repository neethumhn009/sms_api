using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.TimeTableDTO;

public class TimetableChromosome
{
    public List<TimetableGene> Genes { get; set; } = new List<TimetableGene>();
    public double Fitness { get; set; }
}