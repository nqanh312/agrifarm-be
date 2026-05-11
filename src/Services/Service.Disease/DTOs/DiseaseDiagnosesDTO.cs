using SharedDomain.Entities.Diagnosis;

namespace Service.Disease.DTOs
{
    public class DiseaseDiagnosesDTO : DiseaseDiagnosis
    {
    }

    public class DiseaseDiagnosesStatisticDTO
    {
        public int numOfDiagnostic { get; set; }
        public int numOfDiagnosticPast { get; set; }
        public int numOfPendingFeedback { get; set; }
        public int numOfPendingFeedbackPast { get; set; }
    }
    
    public class DiseaseDiagnosesListMapDTO
    {
        public Guid? PlantDiseaseId { get; set; }
        public string? DiseaseName { get; set; }
        public Guid? LandId { get; set; }
        public Point? Location { get; set; }
    }
    public class Point
    {
        public string? lat { get; set; }
        public string? lon { get; set; }
    }
}
