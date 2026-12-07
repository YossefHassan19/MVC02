using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService; //DI Container
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plansVM = await planService.GetPlansAsync(ct);
            return View(plansVM);  //View(model)
        }

        #region Edit Action

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var planVM = await planService.GetPlanToUpdateAsync(id, ct);
            if (planVM is null)
            {
                //Error Massage
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated !";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan);

            var result = await planService.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully !";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                //Model Error
                ModelState.AddModelError(string.Empty, "Failed to Update Plan, try again later....");
                return View(plan);
            }

        }

        #endregion

        #region Active & Deactive Plan

        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await planService.ToggleActivationStatusAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Updated Successfully !";
            else
                TempData["ErrorMessage"] = "Failed to Update Plan Status, try again later....";

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
