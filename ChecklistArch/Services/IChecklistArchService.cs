using ChecklistArch.Models;

namespace ChecklistArch.Services
{
    public interface IChecklistArchService
    {
        List<CheklistArchModel> GetCheck();

        CheklistArchModel Adicionar(CheklistArchModel cheklistArchModel);
        CheklistArchModel GetCheklistId(long id);

        CheklistArchModel Update(CheklistArchModel cheklistArchModel);  
    }
}
