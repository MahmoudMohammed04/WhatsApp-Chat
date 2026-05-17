using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MVC_Project2.DTO.Chat;
using MVC_Project2.Managers.ChatSystem;
using MVC_Project2.Models.JobModels;
using System.Security.Claims;

namespace MVC_Project2.Controllers.Chat
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ChatManager _chatManager;
        private readonly IHubContext<ChatHubManager> _hubContext;
        private readonly UserManager<User> _userManager;
    

        public ChatController(ChatManager chatManager,
            IHubContext<ChatHubManager> hubContext,
            UserManager<User> userManager)
        {
            _chatManager = chatManager;
            _hubContext = hubContext;
            _userManager = userManager;
        }

        private int GetCurrentUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public IActionResult ChatView()
        {
            return View("Chat");
        }

        [HttpPost]
        public async Task<IActionResult> GetConversationList(DateTime? lastTime, int? lastConversationId)
        {
            var conversations = await _chatManager.GetConversationList(
                $"{Request.Scheme}://{Request.Host}",
                GetCurrentUserId(),
                lastTime,
                lastConversationId);
            return Json(conversations);
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage(int conversationId, string text, List<IFormFile> files)
        {
            try
            {
                var userId = GetCurrentUserId();
                var message = await _chatManager.SendMessage(conversationId, userId, text ?? "", files);

                // Get the file URLs for response
                var fileUrls = message.Files?.Select(f => f.FileUrl).ToList() ?? new List<string>();

               
                var participants = await _chatManager.GetConversationParticipants(conversationId);
                var user = await _userManager.FindByIdAsync(userId.ToString());

                if(fileUrls.Any())
                {
                    for(int i = 0; i < fileUrls.Count; i++)
                    {
                        fileUrls[i] = $"{Request.Scheme}://{Request.Host}/{fileUrls[i]}";
                    }
                }

                foreach (var participant in participants.Except(new[] { userId }))
                {
                    await _hubContext.Clients.User(participant.ToString())
                        .SendAsync("ReceiveMessage", new
                        {
                            conversationId,
                            senderId = userId,
                            senderName = user?.UserName ?? "Unknown",
                            senderImageUrl = $"{Request.Scheme}://{Request.Host}/{user?.AvatarImage}" ?? "",
                            messageId = message.Id,
                            text = text ?? "",
                            timestamp = DateTime.UtcNow,
                            filesUrl = fileUrls
                        });
                }

                return Json(new
                {
                    success = true,
                    messageId = message.Id,
                    filesUrl = fileUrls
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetLatestMessages(int conversationId)
        {
            var messages = await _chatManager.GetLatestMessages(
                $"{Request.Scheme}://{Request.Host}",
                GetCurrentUserId(),
                conversationId);
            
            return Json(messages);
        }

        [HttpPost]
        public async Task<IActionResult> GetOlderMessages(int conversationId, int beforeMessageId)
        {
            var messages = await _chatManager.GetOlderMessages(
                $"{Request.Scheme}://{Request.Host}",
                GetCurrentUserId(),
                conversationId,
                beforeMessageId);
            return Json(messages);
        }

        [HttpPost]
        public async Task<IActionResult> ShowMessageStatus(int messageId)
        {
            var status = await _chatManager.GetMessageStatuses(messageId,$"{Request.Scheme}://{Request.Host}");

            return Json(status);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMessage(int messageId)
        {
            var result = await _chatManager.DeleteMassage(messageId);

            if(result != null)
            {
                await _hubContext.Clients.Group(result.Value.conversationId.ToString())
                    .SendAsync("MessageDeleted", new
                    {
                        messageId = result.Value.messageId,
                        conversationId = result.Value.conversationId
                    });
            }

            return Json(new { success = true });
        }
    }
}