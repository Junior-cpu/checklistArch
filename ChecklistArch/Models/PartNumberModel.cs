namespace ChecklistArch.Models
{
    public class PartNumberModel
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
    }
}
