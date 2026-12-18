using GymManagement.ViewModels.SessionViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        private async Task LoadTrainersAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(await sessionService.GetTrainersAsync(ct), "Id", "Name");
        }

        public async Task<IActionResult> Index(CancellationToken ct)
            => View(await sessionService.GetAllAsync(ct));

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await LoadTrainersAsync(ct);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await sessionService.CreateAsync(model, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Session scheduled successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, error);
            }
            await LoadTrainersAsync(ct);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var session = await sessionService.GetByIdAsync(id, ct);
            if (session is null) return SessionUnavailable();
            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var session = await sessionService.GetToUpdateAsync(id, ct);
            if (session is null) return SessionUnavailable();
            await LoadTrainersAsync(ct);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var error = await sessionService.UpdateAsync(id, model, ct);
                if (error is null)
                {
                    TempData["SuccessMessage"] = "Session updated successfully.";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, error);
            }
            await LoadTrainersAsync(ct);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var session = await sessionService.GetByIdAsync(id, ct);
            if (session is null || session.Status != "Upcoming") return SessionUnavailable();
            return View(session);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            if (!await sessionService.DeleteAsync(id, ct)) return SessionUnavailable();
            TempData["SuccessMessage"] = "Session deleted successfully.";
            return RedirectToAction("Index");
        }

        private IActionResult SessionUnavailable()
        {
            TempData["ErrorMessage"] = "Session not found or no longer available to change.";
            return RedirectToAction("Index");
        }
    }
}
