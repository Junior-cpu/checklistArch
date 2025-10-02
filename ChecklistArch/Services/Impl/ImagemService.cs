using ChecklistArch.Data;
using ChecklistArch.Models;

namespace ChecklistArch.Services.Impl
{
    public class ImagemService : IImagemService
    {
        private readonly BancoContext _context;

        public ImagemService(BancoContext context)
        {
            _context = context;    
        }

        public bool Deletar(long id)
        {
            ImagemModel model =  GetImagemById(id);
            if (model == null) throw new Exception("imagem não existe");

            _context.ChecklistArch_Imagens.Remove(model);   
            _context.SaveChanges();

            return true;
        }

        public ImagemModel GetImagemById(long id)
        {
            return _context.ChecklistArch_Imagens.FirstOrDefault(i => i.Id == id);
        }
    }
}
