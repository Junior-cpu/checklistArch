using ChecklistArch.Models;

namespace ChecklistArch.Services
{
    public interface ILineService
    {
        LineModel Adicionar(LineModel line);
        List<LineModel> GetLines();
        LineModel GetLineId(long Id);
        LineModel UpdateLine(LineModel line);   
        
        bool Delete(long Id);
    }
}
