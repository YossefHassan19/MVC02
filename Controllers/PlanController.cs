
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC02.Contexts;
using MVC02.Entities;
using MVC02.Repositories.Classes;
using MVC02.Repositories.Interfaces;
using MVC02.ViewModels.Plan;

namespace MVC02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanInterface planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanController(IPlanInterface planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }

        public async Task<IActionResult> Index()
        {
            var plans = await planRepo.GetPlansAsync();

            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return View(planVM);  //View(model)
        }

        #region Edit Action

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var plan = await planRepo.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                //Error Massage => Future
                return RedirectToAction(nameof(Index));
            }

            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now , ct);
            if (HasMemberships)
            {
                //Error Massage
                return RedirectToAction(nameof(Index));
            }

            //Plan => PlanViewModel
            PlanViewModel palnVM = new PlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View(palnVM);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct)
        {
            //Get Plan from the source 'Database'
            var planDb = await planRepo.GetByIdAsync(id);
            if (planDb is null || !planDb.IsActive)
            {
                //Error Massage => Future
                return RedirectToAction(nameof(Index));
            }
            var HasMemberships = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMemberships)
            {
                //Error Massage
                return RedirectToAction(nameof(Index));
            }
            //Ready To Update
            //Manual Mapping
            //Update Local
            planDb.Price = plan.Price;
            planDb.Description = plan.Description;
            planDb.DurationDays = plan.DurationDays;
            planDb.UpdatedAt = DateTime.Now;

            //Update on Database
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0)
            {
                //Success Message
                return RedirectToAction(nameof(Index));
            }
            //Model Error
            ModelState.AddModelError(string.Empty, "Faild to Update Plan, tru again later....");
            return View(plan);
        }

        #endregion
    }
}
