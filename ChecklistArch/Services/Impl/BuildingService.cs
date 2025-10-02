using ChecklistArch.Data;
using ChecklistArch.Models;

namespace ChecklistArch.Services.Impl
{
    public class BuildingService : IBuildingService
    {
        private readonly BancoContext _context;

        public BuildingService(BancoContext context)
        {
            _context = context;
        }

        public List<BuildingModel> GetBuilding()
        {
            return _context.ChecklistArch_Building.ToList();    
        }
    }
}
