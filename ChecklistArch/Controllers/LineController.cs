using ChecklistArch.Data;
using ChecklistArch.Models;
using ChecklistArch.Services;
using Microsoft.AspNetCore.Mvc;

namespace ChecklistArch.Controllers
{
    public class LineController : Controller
    {
        private readonly ILineService _lineService;
        private readonly BancoContext _context;

        public LineController(ILineService lineService,BancoContext context)
        {
            _lineService = lineService;
            _context = context;
        }
        public IActionResult Index()
        {
            List<LineModel> lines = _lineService.GetLines();

            return View(lines);
        }
        [HttpPost]
        public ActionResult CadastrarLine(LineModel lines)
        {
            try
            {
                if (_context.ChecklistArch_Lines.Any(x => x.Line == lines.Line))
                {
                    TempData["MensagemErro1"] = "Linha já existe!!!";
                }
                else
                {
                    if (ModelState.IsValid)
                    {
                        _lineService.Adicionar(lines);

                        TempData["MensagemSucesso"] = "Linha cadastrada com sucesso!!!";

                        return RedirectToAction("Index");
                    }
                    //return PartialView("_CadastrarLine");
                    return View("_CadastrarLine", lines);
                }
                return RedirectToAction("Index", lines);

            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Ops ,erro ao cadastrar a linha!!! {ex.Message}";
                return View(lines);

            }
        }




        public ActionResult CadastrarLine()
        {
            ViewBag.build = _context.ChecklistArch_Building.ToList();
            return PartialView("_CadastrarLine");
        }

        public ActionResult EditLine(long id)
        {
            LineModel line =_lineService.GetLineId(id);
            return PartialView("_EditLine", line);
        }

        public ActionResult DeleteLine(long id) 
        {
            LineModel line = _lineService.GetLineId(id);
            return PartialView("DeleteLine", line);
        }

        [HttpPost]

        public IActionResult Edit(LineModel lines)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    lines = _lineService.UpdateLine(lines);
                    TempData["MensagemSucesso"] = "Linha atualizada com sucesso!!!";
                    return RedirectToAction("Index");   
                }
                return View(lines);
            } 
            catch(Exception ex) 
            {
                TempData["MensagemErro"] = $"Ops ,erro ao atualizar a linha!!! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
        public IActionResult Apagar(int id)
        {
            try
            {
                bool apagado = _lineService.Delete(id);

                if (apagado)
                {
                    TempData["MensagemSucesso"] = "Linha excluida com sucesso!!!";
                }
                else
                {
                    TempData["MensagemErro"] = $"Ops ,erro ao excluir a linha!!!";
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Ops ,erro ao excluir a linha!!! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
