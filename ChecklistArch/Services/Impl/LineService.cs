using ChecklistArch.Data;
using ChecklistArch.Models;
using ChecklistArch.Services;

namespace ChecklistArch.Services.Impl
{
    public class LineService : ILineService
    {
        private readonly BancoContext _context;

        public LineService(BancoContext context)
        {
            _context = context;
        }

        public LineModel Adicionar(LineModel line)
        {
            _context.ChecklistArch_Lines.Add(line);
            _context.SaveChanges();

            return line;
        }

        public bool Delete(long Id)
        {
           LineModel lineModel = GetLineId(Id);
            if (lineModel == null) throw new Exception("linha não encontrada");
            
            _context.ChecklistArch_Lines.Remove(lineModel);
            _context.SaveChanges(); 
            
            return true;
        }

        public LineModel GetLineId(long Id)
        {
           return _context.ChecklistArch_Lines.FirstOrDefault(x=>x.Id == Id);
        }

        public List<LineModel> GetLines()
        {
            return _context.ChecklistArch_Lines.ToList();
        }

        public LineModel UpdateLine(LineModel line)
        {
            LineModel model = GetLineId(line.Id);

            model.Line = line.Line;

            _context.ChecklistArch_Lines.Update(model);
            _context.SaveChanges();

            return model;
        }
    }
    
}
