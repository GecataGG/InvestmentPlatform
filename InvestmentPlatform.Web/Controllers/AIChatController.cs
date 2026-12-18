using InvestmentPlatform.Core.DTOs;
using InvestmentPlatform.Core.Interfaces;
using InvestmentPlatform.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace InvestmentPlatform.Web.Controllers
{
    [Authorize]
    public class AIChatController : Controller
    {
        private readonly IAIChatService aiChatService;

        public AIChatController(IAIChatService aiChatService)
        {
            this.aiChatService = aiChatService;
        }

        // POST /AIChat/Send
        [HttpPost]
        [EnableRateLimiting("chat")]
        public async Task<IActionResult> Send([FromBody] ChatRequestDto request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                var error = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Невалидно съобщение.";

                return BadRequest(new { success = false, error });
            }

            var result = await aiChatService.SendMessageAsync(User.GetUserId()!, request, cancellationToken);

            return result.Success
                ? Json(new { success = true, data = result.Data })
                : Json(new { success = false, error = result.ErrorMessage });
        }

        // GET /AIChat/Conversations
        [HttpGet]
        public async Task<IActionResult> Conversations()
            => Json(await aiChatService.GetConversationsAsync(User.GetUserId()!));

        // GET /AIChat/Conversation/5
        [HttpGet]
        public async Task<IActionResult> Conversation(int id)
        {
            var conversation = await aiChatService.GetConversationAsync(User.GetUserId()!, id);

            return conversation == null ? NotFound() : Json(conversation);
        }

        // POST /AIChat/Delete/5
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await aiChatService.DeleteConversationAsync(User.GetUserId()!, id);
            return Json(new { success = result.Success, error = result.ErrorMessage });
        }
    }
}