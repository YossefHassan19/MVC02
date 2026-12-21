using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVC02.Services.Interfaces;
using MVC02.ViewModels.Member;

namespace MVC02.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        //Inject MemberService For DI Container
        public MemberController(IMemberService memberService,
                                IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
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

        #region Create Member

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            //Check ModelState
            if (!ModelState.IsValid) return View(newMember);

            //Create
            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member !");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member created successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Update Member
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateMemberViewModel updatedMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updatedMember);

            var result = await memberService.UpdateMemberAsync(id, updatedMember, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member !");
                return View(updatedMember);
            }

            TempData["SuccessMessage"] = "Member updated successfully";
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Delete Member

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if (memberVM is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(memberVM);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct); 
            if (result)
            {
                TempData["SuccessMessage"] = "Member deleted successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
            TempData["ErrorMessage"] = "Cannot delete this member";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Get Photo

        [HttpGet]
        public async Task<IActionResult> Picture(int Id, CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(Id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();

            //Exist -> app
            var file = attachmentService.GetFile(photo, "MembersPhoto");
            if (file is null) return NotFound();
            return File(file.Value.stream, file.Value.ContentType);


        }

        #endregion

    }
}
