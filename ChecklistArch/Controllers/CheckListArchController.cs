using ChecklistArch.Data;
using ChecklistArch.Models;
using ChecklistArch.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Eventing.Reader;
using System.Net.WebSockets;

namespace ChecklistArch.Controllers
{
    public class CheckListArchController : Controller
    {
        private readonly IChecklistArchService _check;
        private readonly BancoContext _context;

        public CheckListArchController(IChecklistArchService check,BancoContext context)
        {
            _check = check;
            _context = context;
        }
        public IActionResult Index()
        {

            var line = _context.ChecklistArch_Lines.ToList();
            var buid = _context.ChecklistArch_Building.ToList();  
            var check = _context.ChecklistArch.ToList();
            

            var result = from c in check
                         join l in line
                         on c.LineModelId equals l.Id

                         join b in buid
                         on c.BuildingModelId equals b.Id

                      

                         select new
                         {
                             Id = c.Id,
                             Partnumber = c.Partnumber,
                             Building = b.Building,
                             Factory_Map_Station = l.Line,
                             Pacemaker_Station = c.Pacemaker_Station,
                             Pacemaker_Status = c.Pacemaker_Status,
                             Job_Trigger_Station = c.Job_Trigger_Station,
                             Trigger_Status = c.Trigger_Status,
                             Observação = c.Observacao,
                             Data = c.Update_Date
                             
                         };


            return View(check);
        }


        [HttpPost]
        public ActionResult CadastraCheck(CheklistArchModel model,IFormFile file)
        {

            if (file != null && file.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    file.CopyToAsync(memoryStream);
                    var imagen = new CheklistArchModel
                    {
                        Imagem = memoryStream.ToArray(),
                        ImagemName = file.FileName,
                        BuildingModelId = model.BuildingModelId,
                        LineModelId = model.LineModelId,
                        Op = model.Op,
                        Partnumber = model.Partnumber,
                        Job_Trigger_Station= model.Job_Trigger_Station, 
                        Trigger_Status= model.Trigger_Status,
                        Pacemaker_Station = model.Pacemaker_Station,
                        Pacemaker_Status = model.Pacemaker_Status,
                        Rate = model.Rate,
                        Observacao = model.Observacao,
                        Update_Date = DateTime.UtcNow
                    };

                    _context.ChecklistArch.Add(imagen);
                     _context.SaveChangesAsync();
                    TempData["MensagemSucesso"] = " cadastrado com sucesso!!!";
                    return RedirectToAction("Index");
                }
            }
            else
            {
                try
                {
                    _check.Adicionar(model);

                    TempData["MensagemSucesso"] = "sucesso!!!";

                    return RedirectToAction("Index");

                    return RedirectToAction("Index", model);
                }
                catch (Exception ex)
                {
                    TempData["MensagemErro"] = $"Ops ,erro ao inserir a informação. {ex.Message}";
                    return View(model);
                }
            }
            return RedirectToAction("Index");


        }

        public ActionResult CadastrarCheck()
        {
            ViewBag.partnumber = _context.ChecklistArch_Partnumber.ToList();
            ViewBag.line = _context.ChecklistArch_Lines.ToList();
            ViewBag.build = _context.ChecklistArch_Building.ToList();
          

            return PartialView("_CadastrarCheck");
        }


        public ActionResult EditCheck(long id)
        {
            
            ViewBag.build = _context.ChecklistArch_Building.ToList();
            ViewBag.line = _context.ChecklistArch_Lines.ToList();
      
            CheklistArchModel check = _check.GetCheklistId(id);

            return PartialView("_EditCheck", check);
        }

        [HttpPost]
        public IActionResult EditarCheck(CheklistArchModel model)
        {
            try
            {
                model = _check.Update(model);

                TempData["MensagemSucesso"] = " Atualizado com sucesso!!!";

                return RedirectToAction("Index");

            }
            catch (Exception ex)
            {
                    TempData["MensagemErro"] = $"Ops ,erro ao atualizar o status!!! {ex.Message}";
                    return RedirectToAction("Index");
            }
        }


        [HttpGet]
        public ActionResult ObterLines(long buildingId)
        {
            var lines = _context.ChecklistArch_Lines
                .Where(s => s.BuildingModelId == buildingId)
                .ToList();
            return Json(lines);
        }


        public IActionResult GetImage(long id)
        {
       
            var imagens = _context.ChecklistArch.FirstOrDefault(x=>x.Id==id);
   
            return PartialView("_Image",imagens);
        }

        public ActionResult ExibirImagem(int id)
        {

            var image = _context.ChecklistArch.FirstOrDefault(i => i.Id == id);
            if (image != null)
            {
                return File(image.Imagem, "image/jpeg");
            }
            return NotFound();

        }

        //public ActionResult ExibirImagem2(int id)
        //{

        //    var image = _context.ChecklistArch.FirstOrDefault(i => i.Id == id);
        //    if (image != null)
        //    {
        //        return File(image.Imagem, "image/jpeg");
        //    }
        //    return NotFound();

        //}
    }
}



                


