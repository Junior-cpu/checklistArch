using ChecklistArch.Data;
using ChecklistArch.Models;

namespace ChecklistArch.Services.Impl
{
    public class ChecklistArchService : IChecklistArchService   
    {
        private readonly BancoContext _context;

        public ChecklistArchService(BancoContext context)
        {
            _context = context;
        }

        public CheklistArchModel Adicionar(CheklistArchModel cheklistArchModel)
        {
            _context.ChecklistArch.Add(cheklistArchModel);
            _context.SaveChanges();
            return cheklistArchModel;
        }

        public List<CheklistArchModel> GetCheck()
        {
            return _context.ChecklistArch.ToList();
        }

        public CheklistArchModel GetCheklistId(long id)
        {
            return _context.ChecklistArch.FirstOrDefault(x => x.Id == id);
        }

        public CheklistArchModel Update(CheklistArchModel cheklistArchModel)
        {
            CheklistArchModel check = GetCheklistId(cheklistArchModel.Id);  

            check.Partnumber = cheklistArchModel.Partnumber;
            check.BuildingModelId = cheklistArchModel.BuildingModelId;
            check.LineModelId = cheklistArchModel.LineModelId;
            check.Op = cheklistArchModel.Op;
            check.Job_Trigger_Station = cheklistArchModel.Job_Trigger_Station;
            check.Trigger_Status = cheklistArchModel.Trigger_Status;
            check.Pacemaker_Station = cheklistArchModel.Pacemaker_Station;
            check.Pacemaker_Status = cheklistArchModel.Pacemaker_Status;
            check.Rate = cheklistArchModel.Rate;
            check.Observacao = cheklistArchModel.Observacao;
            check.Update_Date = cheklistArchModel.Update_Date;

            _context.ChecklistArch.Update(check);
            _context.SaveChanges();

            return check;
        }
    }
}
