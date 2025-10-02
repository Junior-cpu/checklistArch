using ChecklistArch.Data;
using ChecklistArch.Models;

namespace ChecklistArch.Services.Impl
{
    public class PartnumberService : IPartnumberService
    {
        private readonly BancoContext _context;

        public PartnumberService(BancoContext context)
        {
            _context = context;    
        }

        public PartNumberModel Adicionar(PartNumberModel partNumber)
        {
           _context.ChecklistArch_Partnumber.Add(partNumber);
           _context.SaveChanges();

            return partNumber;
        }

        public PartNumberModel GetPartNumberId(long Id)
        {
           return _context.ChecklistArch_Partnumber.FirstOrDefault(x => x.Id == Id);
        }

        public List<PartNumberModel> GetPartNumbers()
        {
            return _context.ChecklistArch_Partnumber.ToList();
        }

        public PartNumberModel Update(PartNumberModel partnumber)
        {
            PartNumberModel partNumber = GetPartNumberId(partnumber.Id);

            partNumber.Name = partnumber.Name;
            //partNumber.Ativo = true;

            _context.ChecklistArch_Partnumber.Update(partNumber);
            _context.SaveChanges();
            return partNumber;  
        }
    }
}
