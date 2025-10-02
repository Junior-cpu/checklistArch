namespace ChecklistArch.Models
{
    public class CheklistArchModel
    {
        public long Id { get; set; }
        public long BuildingModelId{ get; set; }
        public long LineModelId { get; set; }
        public string Op { get; set; } = string.Empty;
        public string Partnumber { get; set; } = string.Empty;
        public string Job_Trigger_Station { get; set; } = string.Empty;
        public string Trigger_Status { get; set; } = string.Empty;
        public string Pacemaker_Station { get; set; } = string.Empty;
        public string Pacemaker_Status { get; set; } = string.Empty; 
        public string Rate { get; set; } = string.Empty;
        public string Observacao { get; set; } = string.Empty;
        public DateTime Update_Date { get; set; } = DateTime.UtcNow;
        public string ImagemName { get; set; } = string.Empty;
        public byte[]? Imagem { get; set; }
        public BuildingModel? BuildingModel { get; set; }
        public LineModel? LineModel { get; set; }

    }
}
