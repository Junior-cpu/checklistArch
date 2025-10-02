using ChecklistArch.Models;

namespace ChecklistArch.Services
{
    public interface IPartnumberService
    {
        PartNumberModel Adicionar(PartNumberModel partNumber);
        List<PartNumberModel> GetPartNumbers();

        PartNumberModel GetPartNumberId(long Id);

        PartNumberModel Update(PartNumberModel partNumber);
    }
}
