using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;

        //Inject MemberService For DI Container
        public MemberController(IMemberService memberService)
        {
            this.memberService = memberService;
        }

        #region GetAllMemberAsync
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMemberAsync(ct);
            return View(result);
        }

        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id, CancellationToken ct = default) 
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }

        #endregion

    }
}
