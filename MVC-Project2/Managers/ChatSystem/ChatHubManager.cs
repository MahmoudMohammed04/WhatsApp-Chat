using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using MVC_Project2.Models.JobModels;
using System.Security.Claims;

namespace MVC_Project2.Managers.ChatSystem
{
    public class ChatHubManager : Hub
    {
        private readonly ChatManager _chatManager;
        private readonly UserManager<User> _userManager;


        public ChatHubManager(ChatManager chatManager, UserManager<User> userManager)
        {
            _chatManager = chatManager;
            _userManager = userManager;
        }

        private int GetUserId()
        {
            return int.Parse(Context.User!.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        }

        #region Join&Leave
        public async Task JoinConversation(int conversationId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId.ToString() );


        }

        public async Task LeaveConversation(int conversationId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId.ToString());

        }
        #endregion



        #region Messaging
        public async Task SendMessage(int conversationId, string messageText, List<IFormFile>? files = null)
        {
            int userId = GetUserId();
            Message newMessage = await _chatManager.SendMessage(conversationId, userId, messageText, files);
            List<int> participants = await _chatManager.GetConversationParticipants(conversationId);
            User user = await _userManager.FindByIdAsync(userId.ToString());

           
           
            foreach (var participant in participants.Except(new[] { userId }))
            await Clients.User(participant.ToString())
                .SendAsync("ReceiveMessage", new
                {
                    conversationId,
                    senderId = userId,
                    SenderName = user?.UserName ?? "Unknown",
                    senderImageUrl = user?.AvatarImage ?? "",
                    messageId = newMessage.Id,
                    text = messageText,
                    timestamp = DateTime.UtcNow,
                    FilesUrl = files == null ? new List<string>() : newMessage.Files.Select(files => files.FileUrl).ToList()
                });
        }

       
        public async Task MarkMessagesAsDelivered(int messageId, int conversationId)
        {
            int userId = GetUserId();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"MarkMessagesAsDelivered called: messageId={messageId}, conversationId={conversationId}, userId={userId}");

            var result = await _chatManager.DeliverMessage(messageId, conversationId, userId);

            if (result != null && result.IsAction)
            {
                
                Console.WriteLine($"Message delivered: {messageId}, notifying sender: {result.senderId}");
               
                await Clients.User(result.senderId.ToString())
                    .SendAsync("MessagesDelivered", new
                    {
                        messageId = result.MessageId,
                        isFullyDelivered = result.IsAction,
                        conversationId
                    });
            }
        }

       
        public async Task MarkMessageAsRead(int messageId, int conversationId)
        {
            int userId = GetUserId();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"MarkMessageAsRead called: messageId={messageId}, conversationId={conversationId}, userId={userId}");

            var result = await _chatManager.ReadMessage(messageId, conversationId, userId);

            if (result != null && result.IsAction)
            {
                Console.WriteLine($"Message read: {messageId}, notifying sender: {result.senderId}");
             
                await Clients.User(result.senderId.ToString())
                    .SendAsync("MessageRead", new
                    {
                        messageId = result.MessageId,
                        fullyRead = result.IsAction,
                        conversationId
                    });
            }
        }

        public async Task MarkMessagesAsReadBulk(List<int> messageIds, int conversationId)
        {
            int userId = GetUserId();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"MarkMessagesAsReadBulk called: count={messageIds?.Count}, conversationId={conversationId}, userId={userId}");

            if (messageIds == null || !messageIds.Any()) return;

            List<ActionMessageDTO> readMessages = await _chatManager.ReadArrayOfMessages(userId, messageIds, conversationId);

            foreach (var message in readMessages)
            {
                if(message.IsAction)
                await Clients.User(message.senderId.ToString())
                    .SendAsync("MessageRead", new
                    {
                        messageId = message.MessageId,
                        fullyRead = message.IsAction,
                        conversationId
                    });
            }
        }

        #endregion


        #region Typing
        public async Task Typing(int conversationId)
        {
            int userId = GetUserId();
            var user = await _userManager.FindByIdAsync(userId.ToString());
         


            await Clients.OthersInGroup(conversationId.ToString())
                .SendAsync("UserTyping", new
                {
                    userId = userId,
                    userName = user?.UserName ?? "Unknown",
                    isTyping = true
                });
        }

        public async Task StopTyping(int conversationId)
        {
            int userId = GetUserId();
            await Clients.Group(conversationId.ToString())
                .SendAsync("UserTyping", new
                {
                    userId = userId,
                    userName = "",
                    isTyping = false
                });
        }
        #endregion

        public override async Task OnConnectedAsync()
        {
            var userIdClaim = Context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                Console.WriteLine($"User {userId} connected");

                // Add user to their personal group for direct notifications
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");

                var deliveredMessages = await _chatManager.DeliverMessagesOnConnect(userId);

                // Group by sender and conversation to send delivery notifications
                var groupedBySender = deliveredMessages
                    .Where(m => m.UserId != userId)
                    .GroupBy(m => m.UserId);

                foreach (var senderGroup in groupedBySender)
                {
                    var senderId = senderGroup.Key;
                    var groupedByConversation = senderGroup
                        .GroupBy(m => m.ConversationId);

                    foreach (var conversationGroup in groupedByConversation)
                    {
                        var messagesInConv = conversationGroup.ToList();
                        var maxMessage = messagesInConv.OrderByDescending(m => m.Id).First();

    
                        var isFullyDelivered = maxMessage.ExpectedRecipientsCount > 0 &&
                                               maxMessage.DeliveredCount >= maxMessage.ExpectedRecipientsCount;

                        Console.WriteLine($"Notifying sender {senderId} about delivery in conv {maxMessage.ConversationId}");

                        await Clients.User(senderId.ToString())
                            .SendAsync("MessagesDelivered", new
                            {
                                messageId = maxMessage.Id,
                                conversationId = maxMessage.ConversationId,
                                isFullyDelivered = isFullyDelivered,
                                deliveredToUserId = userId
                            });
                    }
                }
            }

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userIdClaim = Context.User?.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim != null)
            {
                int userId = int.Parse(userIdClaim.Value);

                Console.WriteLine($"User {userId} disconnected");

                //// Example: update database
                //await _chatManager.SetUserOffline(userId);

                // Notify others
                await Clients.All.SendAsync("UserOffline", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }
    }
}