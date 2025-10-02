using ChecklistArch.Models;

namespace ChecklistArch.Services
{
    public interface IImagemService
    {
        bool Deletar(long id);
        ImagemModel GetImagemById(long id);
    }
}
