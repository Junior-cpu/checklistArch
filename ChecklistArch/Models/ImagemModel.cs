namespace ChecklistArch.Models
{
    public class ImagemModel
    {
        public long Id { get; set; }
        public string ImageName { get; set; } = string.Empty;
        public byte[]? Imagem { get; set; }
        public long BuildingModelId { get; set; }
        public long LineModelId { get; set; }
        public DateTime Data { get; set; } = DateTime.UtcNow;
        public BuildingModel? BuildingModel { get; set; }
        public LineModel? LineModel { get; set; }
    }
}
