using ChecklistArch.Data;
using ChecklistArch.Models;
using ChecklistArch.Services;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace ChecklistArch.Controllers
{
    public class ImagemController : Controller
    {
        private readonly BancoContext _context;
        private readonly IImagemService _imageService;  
        public ImagemController(BancoContext context,IImagemService imagemService)
        {
            _context = context;
            _imageService = imagemService;  
        }
        public IActionResult Index()
        {
            var img = _context.ChecklistArch_Imagens.ToList();
            var build = _context.ChecklistArch_Building.ToList();
            var line = _context.ChecklistArch_Lines.ToList();

            var result = from i in img
                         join b in build
                         on i.BuildingModelId equals b.Id

                         join l in line
                         on i.LineModelId equals l.Id

                         select new
                         {
                             Imagem = i.Imagem,
                             ImagemName = Path.GetFileNameWithoutExtension(i.ImageName),
                             Building = b.Building,
                             Line = l.Line,
                         };
            return View(img);
     
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file, ImagemModel img)
        {
            if (file != null && file.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await file.CopyToAsync(memoryStream);
                    var image = new ImagemModel
                    {

                        Imagem = memoryStream.ToArray(),
                        ImageName = Path.GetFileNameWithoutExtension(file.FileName),
                        BuildingModelId = img.BuildingModelId,
                        LineModelId = img.LineModelId,
                        Data = DateTime.UtcNow
                    };

                    _context.ChecklistArch_Imagens.Add(image);
                    await _context.SaveChangesAsync();

                    TempData["MensagemSucesso"] = "imagem adicionada com sucesso!!!";
                    return RedirectToAction("Index");
                }
            }
            TempData["MensagemSucesso"] = "imagem adicionada com sucesso!!!";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult ObterLines(long buildingId)
        {
            var lines = _context.ChecklistArch_Lines
                .Where(s => s.BuildingModelId == buildingId)
                .ToList();
            return Json(lines);
        }

        public ActionResult ExibirImagem(long id)
        {
        
            var image = _context.ChecklistArch_Imagens.FirstOrDefault(i => i.Id == id);
            if (image != null)
            {
                return File(image.Imagem, "image/jpeg");
            }
            return NotFound();
        }

        public ActionResult Creater()
        {
            ViewBag.build = _context.ChecklistArch_Building.ToList();
            ViewBag.line = _context.ChecklistArch_Lines.ToList();
            return PartialView("_Create");
        }

        public ActionResult Image()
        {
            ViewBag.build = _context.ChecklistArch_Building.ToList();
            ViewBag.line = _context.ChecklistArch_Lines.ToList();
            return PartialView("_Imagen");
        }

        public ActionResult GetImage2(long id)
        {

            var image = _context.ChecklistArch_Imagens.FirstOrDefault(i => i.Id == id);
       
            return PartialView("_Imagen",image);
        }

        public ActionResult ExibirImagem2(long id)
        {

            var image = _context.ChecklistArch_Imagens.FirstOrDefault(i => i.Id == id);
            if (image != null)
            {
                return File(image.Imagem, "image/jpeg");
            }
            return NotFound();
        }

        public ActionResult DeleteImage(long id)
        {
            ImagemModel img = _imageService.GetImagemById(id);  
            return PartialView("_DeleteImage", img);
        }

        public IActionResult Apagar(long id)
        {
            try
            {
                bool apagado = _imageService.Deletar(id);

                if (apagado)
                {
                    TempData["MensagemSucesso"] = "imagem excluida com sucesso!!!";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["MensagemErro"] = $"Ops ,erro ao excluir a imagem!!!";
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Ops ,erro ao excluir a imagem!!! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
