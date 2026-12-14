using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Classes;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Trainer;

namespace MVC02.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }


        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Trainer = await trainerService.GetAllTrainerAsync(ct);
            return View(Trainer);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        #endregion

        #region Create
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel trainer, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(trainer);
            }
            var result = await trainerService.AddAsync(trainer, ct);
            if (result == false)
            {
                ModelState.AddModelError(string.Empty, "Trainer with the same email or phone already exists.");
                return View(trainer);
            }
            TempData["SuccessMessage"] = "Trainer added successfully.";
            return RedirectToAction("Index");

        }
        #endregion

        #region Details
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)

        {
            var result = await trainerService.GetTrainerByIdAsync(id, ct);
            if (result is null)
            {
                TempData["ErorrMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var Trainer = await trainerService.GetTrainerToUpdateAsync(id, ct);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            return View(Trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, TrainerToUpdateViewModel updateMember, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(updateMember);
            }
            var result = await trainerService.UpdateTraineAsync( id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Trainer with the same email or phone already exists.");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction("Index");

        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await trainerService.GetTrainerByIdAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return View(result);


        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction("Index");
            }
            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction("Index");
        }

    }
}
