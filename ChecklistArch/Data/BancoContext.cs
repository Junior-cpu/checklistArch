using ChecklistArch.Models;
using Microsoft.EntityFrameworkCore;

namespace ChecklistArch.Data
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext>options) : base(options) { }

        public DbSet<LineModel> ChecklistArch_Lines { get; set; }
        public DbSet<PartNumberModel> ChecklistArch_Partnumber { get; set; }  
        public DbSet<BuildingModel> ChecklistArch_Building { get; set; }  
        public DbSet<CheklistArchModel> ChecklistArch { get; set; }  
        public DbSet<ImagemModel> ChecklistArch_Imagens { get; set; }  
   


    }
}
