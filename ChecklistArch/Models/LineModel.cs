using System.ComponentModel.DataAnnotations;

namespace ChecklistArch.Models
{
    public class LineModel
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "campo área é obrigatório")]
        public string Line { get; set; } = string.Empty;
        public long BuildingModelId { get; set; }
        public BuildingModel?  BuildingModel { get; set; }
    }
}
