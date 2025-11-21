public class PerformanceBucketDTO
{
    public string Label { get; set; } = default!;   // "Excellent", "Good", "Average", "Below 50"
    public int Count { get; set; }
    public double Percent { get; set; }             // 0..100 (rounded to 2 decimals)
}

public class DashboardSubjectPerformanceDTO
{
    public int TotalStudents { get; set; }

    public int StudentsExcellentCount { get; set; } // >= 90
    public int StudentsGoodCount { get; set; }      // 70..89
    public int StudentsAverageCount { get; set; }   // 50..69
    public int StudentsBelow50Count { get; set; }   // < 50

    public double ExcellentPercent { get; set; }
    public double GoodPercent { get; set; }
    public double AveragePercent { get; set; }
    public double Below50Percent { get; set; }

    // Chart-ready array for your graph
    public List<PerformanceBucketDTO> Buckets { get; set; } = new();
}
