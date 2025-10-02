using ChecklistArch.Data;
using ChecklistArch.Models;
using ChecklistArch.Services;
using ChecklistArch.Services.Impl;
using Microsoft.AspNetCore.Mvc;

namespace ChecklistArch.Controllers
{
    public class PartNumberController : Controller
    {
        private readonly IPartnumberService _partnumberService;
        private readonly BancoContext _context;

        public PartNumberController(IPartnumberService partnumberService,BancoContext context)
        {
            _context = context;
            _partnumberService = partnumberService;
        }
        public IActionResult Index()
        {
            List<PartNumberModel> partNumbers = _partnumberService.GetPartNumbers();    
            return View(partNumbers);
        }

        [HttpPost]
        public ActionResult CadastrarPartnumber(PartNumberModel partNumber)
        {
            try
            {
                if (_context.ChecklistArch_Partnumber.Any(x => x.Name == partNumber.Name))
                {
                    TempData["MensagemErro1"] = "Partnumber já existe!!!";
                }
                else
                {
                    if (ModelState.IsValid)
                    {
                        _partnumberService.Adicionar(partNumber);

                        TempData["MensagemSucesso"] = "Partnumber cadastrado com sucesso!!!";

                        return RedirectToAction("Index");
                    }
                    //return PartialView("_CadastrarLine");
                    return View("_CadastrarLine", partNumber);
                }
                return RedirectToAction("Index", partNumber);

            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Ops ,erro ao cadastrar o Partnumber!!! {ex.Message}";
                return View(partNumber);

            }
        }
        public ActionResult CadastrarPartNumber()
        {

            return PartialView("_CadastrarPartNumber");
        }

        public ActionResult EditPartNumber(long id)
        {
            PartNumberModel partNumber = _partnumberService.GetPartNumberId(id);
            return PartialView("_EditPartNumber", partNumber);
        }

        [HttpPost]
        public IActionResult Editar(PartNumberModel partNumber)
        {
            try
            {

                if (ModelState.IsValid)
                {

                    partNumber = _partnumberService.Update(partNumber);

                    TempData["MensagemSucesso"] = "Partnumber atualizado com sucesso!!!";

                    return RedirectToAction("Index");

                }

                return View(partNumber);
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"Ops ,erro ao atualizar o Partnumber!!! {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
