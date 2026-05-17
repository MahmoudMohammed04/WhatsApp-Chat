using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using MVC_Project2.Context;
using MVC_Project2.DTO.Chat;
using MVC_Project2.Managers.Files;
using MVC_Project2.Managers.Helper;
using MVC_Project2.Models.Enums;
using MVC_Project2.Models.JobModels;

namespace MVC_Project2.Managers.ChatSystem
{
    public class ChatManager
    {
        private readonly Repository<Conversation> _conversationRepo;
        private readonly Repository<ConversationParticipant> _conversationParticipantRepo;
        private readonly Repository<Message> _messageRepo;
        private readonly Repository<User> _userRepo;
        private readonly Repository<MessageFile> _messageFileRepo;
        private readonly Repository<MessageStatus> _messageStatusRepo;
        private readonly FileManager _fileManager;
        private readonly ContextApp _context;
        
        public ChatManager(
            Repository<Conversation> conversationRepo,
            Repository<ConversationParticipant> conversationParticipantRepo,
            Repository<Message> messageRepo,
            Repository<User> userRepo,
            Repository<MessageFile> messageFileRepo,
            Repository<MessageStatus> messageStatusRepo,
            FileManager fileManager,
            ContextApp context
            ) 
        {
            _conversationRepo = conversationRepo;
            _conversationParticipantRepo = conversationParticipantRepo;
            _messageRepo = messageRepo;
            _userRepo = userRepo;
            _messageFileRepo = messageFileRepo;
            _messageStatusRepo = messageStatusRepo;
            _fileManager = fileManager;
            _context = context;
        }




        public async Task<Conversation> CreateConversation(int senderId, int receiverId)
        {
            var conv = await _conversationRepo.DBSet.AddAsync(new Conversation { CreatedAt = DateTime.Now , IsGroup = false });

            await _conversationRepo.SaveChangesAsync();

            await _conversationParticipantRepo.DBSet.AddAsync(new ConversationParticipant { JoinedAt = DateTime.Now, UserId = senderId, ConversationId = conv.Entity.id });
            await _conversationParticipantRepo.DBSet.AddAsync(new ConversationParticipant { JoinedAt = DateTime.Now, UserId = receiverId, ConversationId = conv.Entity.id });

            await _conversationRepo.SaveChangesAsync();

            return conv.Entity;
        }

        public async Task<Conversation> CreateConversationGroup(int senderId, List<int> receiverIds , string groupName , IFormFile image = null)
        {
            var conv = await _conversationRepo.DBSet.AddAsync(new Conversation { CreatedAt = DateTime.Now, IsGroup = true , Name = groupName});

            await _conversationRepo.SaveChangesAsync();

            await _conversationParticipantRepo.DBSet.AddAsync(new ConversationParticipant { JoinedAt = DateTime.Now, UserId = senderId, ConversationId = conv.Entity.id });
            foreach (var receiverId in receiverIds)
            {
                await _conversationParticipantRepo.DBSet.AddAsync(new ConversationParticipant { JoinedAt = DateTime.Now, UserId = receiverId, ConversationId = conv.Entity.id });
            }

            if (image != null)
            {
                conv.Entity.Image = FileTypeDetector.IsImage(image) ? await _fileManager.SaveFileAsync(image, "groups") : "groups/default.png";
            }

            await _conversationRepo.SaveChangesAsync();

            return conv.Entity;

        }

        public async Task<List<ConversationListDTO>> GetConversationList(
            string domain,
    int userId,
    DateTime? lastTime = null,
    int? lastConversationId = null,
    int pageSize = 20)
        {
            var query = _conversationParticipantRepo.DBSet
                .Where(cp => cp.UserId == userId);

            if (lastTime.HasValue && lastConversationId.HasValue)
            {
                query = query.Where(cp =>
                    cp.Conversation.LastMessageTime < lastTime.Value
                    ||
                    (cp.Conversation.LastMessageTime == lastTime.Value &&
                     cp.Conversation.id < lastConversationId.Value));
            }

            return await query
                .OrderByDescending(cp => cp.Conversation.LastMessageTime)
                .ThenByDescending(cp => cp.Conversation.id)
                .Take(pageSize)
                .Select(cp => new ConversationListDTO
                {
                    Id = cp.Conversation.id,
                    IsGroup = cp.Conversation.IsGroup,

                    Name = cp.Conversation.IsGroup
                        ? cp.Conversation.Name
                        : cp.Conversation.Participants
                            .Where(p => p.UserId != userId)
                            .Select(p => p.User.UserName)
                            .FirstOrDefault(),

                    Image = cp.Conversation.IsGroup
                        ? $"{domain}/{cp.Conversation.Image}"
                        : cp.Conversation.Participants
                            .Where(p => p.UserId != userId)
                            .Select(p => $"{domain}/{p.User.AvatarImage}")
                            .FirstOrDefault(),

                    LastMessage = cp.Conversation.LastMessage!.Content,
                    LastMessageTime = cp.Conversation.LastMessageTime,

                    
                    UnreadMessageCount = cp.Conversation.Messages
                        .Count(m =>
                            m.Id > (cp.LastReadMessageId ?? 0)
                            && m.UserId != userId)
                })
                .ToListAsync();
        }

        public async Task<List<int>> GetConversationParticipants(int conversationId)
        {
            return await _conversationParticipantRepo.DBSet
                .Where(cp => cp.ConversationId == conversationId)
                .Select(cp => cp.UserId)
                .ToListAsync();
        }

        public async Task<Message> GetMessage(int messageId) => await _messageRepo.GetByIdAsync(messageId);
        public async Task<List<MessageDTO>> GetLatestMessages(
        string domain,
        int userId,
        int conversationId,
        int pageSize = 30)
        {
            return await _messageRepo.DBSet
                .Where(m => m.ConversationId == conversationId)
                .OrderByDescending(m => m.Id)
                .Take(pageSize)
                .Include(m => m.Files)
                .Select(m => new MessageDTO
                {
                    Id  = m.Id,
                    Time = m.SentAt,
                    FromUser = userId == m.UserId,
                    Text = m.Content,
                    FilesUrl = m.Files!
                    .Select(f => $"{domain}/{f.FileUrl}")
                    .ToList(),
                    SenderId = userId,
                    SenderAvatar = $"{domain}/{m.Sender.AvatarImage}",
                    SenderName = m.Sender.UserName,
                    IsRead = m.ReadCount == m.ExpectedRecipientsCount,
                    Delivered = m.DeliveredCount == m.ExpectedRecipientsCount
                    
                })
                .ToListAsync();
        }

        public async Task<List<MessageDTO>> GetOlderMessages(
        string domain,
        int userId,
        int conversationId,
        int beforeMessageId,
        int pageSize = 30)
        {
            return await _messageRepo.DBSet
                .Where(m =>
                    m.ConversationId == conversationId &&
                    m.Id < beforeMessageId)
                .OrderByDescending(m => m.Id)
                .Take(pageSize)
                .Include(m => m.Files)
                .Select(m => new MessageDTO
                {
                    Id = m.Id,
                    Time = m.SentAt,
                    FromUser = userId == m.UserId,
                    Text = m.Content,
                    FilesUrl = m.Files!
                 .Select(f => $"{domain}/{f.FileUrl}")
                 .ToList(),
                    SenderId = userId,
                    SenderAvatar = $"{domain}/{m.Sender.AvatarImage}",
                    SenderName = m.Sender.UserName,
                    IsRead = m.ReadCount == m.ExpectedRecipientsCount,
                    Delivered = m.DeliveredCount == m.ExpectedRecipientsCount

                })
                .ToListAsync();
        }

        public async Task<List<Message>> DeliverMessagesOnConnect(int userId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();


            var newMessages = await _messageStatusRepo.DBSet
                    .Where(ms =>
                        ms.UserId == userId &&
                        ms.Status == MessageStatusEnum.None)
                    .Include(ms => ms.Message)
                        .ThenInclude(m => m.Files)
                    .Select(ms => ms.Message)
                    .OrderBy(m => m.SentAt)
                    .ToListAsync();

            if (!newMessages.Any())
                return newMessages;

            var messageIds = newMessages.Select(m => m.Id).ToList();

            
            await _messageStatusRepo.DBSet
                .Where(ms =>
                    ms.UserId == userId &&
                    ms.Status == MessageStatusEnum.None)
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(ms => ms.Status, MessageStatusEnum.Delivered)
                     .SetProperty(ms => ms.UpdatedAt, DateTime.UtcNow));

           
            await _messageRepo.DBSet
                .Where(m => messageIds.Contains(m.Id))
                .ExecuteUpdateAsync(s =>
                    s.SetProperty(
                        m => m.DeliveredCount,
                        m => m.DeliveredCount + 1));

          
            var maxPerConversation = newMessages
                .GroupBy(m => m.ConversationId)
                .Select(g => new
                {
                    ConversationId = g.Key,
                    MaxMessageId = g.Max(m => m.Id)
                })
                .ToList();

            foreach (var item in maxPerConversation)
            {
                await _conversationParticipantRepo.DBSet
                    .Where(cp =>
                        cp.UserId == userId &&
                        cp.ConversationId == item.ConversationId)
                    .ExecuteUpdateAsync(s =>
                        s.SetProperty(
                            cp => cp.LastDeliveredMessageId,
                            item.MaxMessageId));
            }

            await transaction.CommitAsync();

            return newMessages;
        }

        public async Task<List<ActionMessageDTO>> ReadArrayOfMessages(int userId,List<int> messageIds,int conversationId)
        {
           int maxMessageId = messageIds.Max();
           var isReaded = await _messageStatusRepo.DBSet.Where(ms => ms.MessageId == maxMessageId && ms.UserId == userId).FirstOrDefaultAsync();
           if(isReaded.Status == MessageStatusEnum.Read) return new List<ActionMessageDTO>();

           using var transaction = await _context.Database.BeginTransactionAsync();

            await _messageStatusRepo.DBSet
                .Where(ms => messageIds.Contains(ms.MessageId)
                && ms.UserId == userId
                && ms.Status != MessageStatusEnum.Read)
                .ExecuteUpdateAsync(ms => ms.SetProperty(
                    ms => ms.Status,
                    MessageStatusEnum.Read)
                .SetProperty(
                    ms => ms.UpdatedAt,
                    DateTime.UtcNow
                ));

            await _messageRepo.DBSet
                .Where(m => m.ConversationId == conversationId
                && messageIds.Contains(m.Id))
                .ExecuteUpdateAsync(setters => 
                setters.SetProperty(
                    m => m.ReadCount,
                    m => m.ReadCount + 1
                ));

            await _conversationParticipantRepo.DBSet
                .Where(cp =>
                    cp.UserId == userId &&
                    cp.ConversationId == conversationId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        cp => cp.LastReadMessageId,
                        messageIds.Max()));

            await transaction.CommitAsync();

            return await _messageRepo.DBSet
                .Where(m => messageIds.Contains(m.Id))
                .Select(m => new ActionMessageDTO
                {
                    MessageId = m.Id,
                    senderId = m.UserId,
                    IsAction = m.ReadCount == m.ExpectedRecipientsCount,
                  
                })
                .ToListAsync();
                   

        }

        public async Task<ActionMessageDTO?> ReadMessage(int messageId,int conversationId ,int userId)
        {
             
            using var transaction = await _context.Database.BeginTransactionAsync();

              var affectedRows =  await _messageStatusRepo.DBSet
                .Where(ms => ms.MessageId == messageId
                && ms.UserId == userId
                && ms.Status != MessageStatusEnum.Read)
                .ExecuteUpdateAsync(ms => ms.SetProperty(
                    ms => ms.Status,
                    MessageStatusEnum.Read)
                .SetProperty(
                    ms => ms.UpdatedAt,
                    DateTime.UtcNow
                ));

            if(affectedRows == 0)
                return null;

                await _messageRepo.DBSet
                .Where(m => m.ConversationId == conversationId
                && m.Id == messageId)
                .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    m => m.ReadCount,
                    m => m.ReadCount + 1
                ));

                await _conversationParticipantRepo.DBSet
                .Where(cp =>
                    cp.UserId == userId &&
                    cp.ConversationId == conversationId)
                .ExecuteUpdateAsync(setters =>
                    setters.SetProperty(
                        cp => cp.LastReadMessageId,
                        messageId));



            await transaction.CommitAsync();

            var message = await _messageRepo.DBSet
                .Where(m => m.Id == messageId)
                .FirstOrDefaultAsync();

            if(message == null)
                return null;

            return new ActionMessageDTO
            {
                MessageId = message.Id,
                senderId = message.UserId,
                IsAction = message.ReadCount >= message.ExpectedRecipientsCount
            };
        }

        public async Task<ActionMessageDTO?> DeliverMessage(int messageId, int conversationId, int userId)
        {

            using var transaction = await _context.Database.BeginTransactionAsync();

           var affectedRows = await _messageStatusRepo.DBSet
            .Where(ms => ms.MessageId == messageId
            && ms.UserId == userId
            && ms.Status == MessageStatusEnum.None)
            .ExecuteUpdateAsync(ms => ms.SetProperty(
                ms => ms.Status,
                MessageStatusEnum.Delivered)
            .SetProperty(
                ms => ms.UpdatedAt,
                DateTime.UtcNow
            ));

            if (affectedRows == 0)
                return null;

            await _messageRepo.DBSet
            .Where(m => m.ConversationId == conversationId
            && m.Id == messageId)
            .ExecuteUpdateAsync(setters =>
            setters.SetProperty(
                m => m.DeliveredCount,
                m => m.DeliveredCount + 1
            ));

            await _conversationParticipantRepo.DBSet
            .Where(cp =>
                cp.UserId == userId &&
                cp.ConversationId == conversationId)
            .ExecuteUpdateAsync(setters =>
                setters.SetProperty(
                    cp => cp.LastDeliveredMessageId,
                    messageId));



            await transaction.CommitAsync();

            var message = await _messageRepo.DBSet
                .Where(m => m.Id == messageId)
                .FirstOrDefaultAsync();

            if (message == null)
                return null;

            return new ActionMessageDTO{ 
                MessageId = message.Id,
                senderId = message.UserId,
                IsAction =  message.DeliveredCount >= message.ExpectedRecipientsCount 
            };
        }

        public async Task<Message> SendMessage(int conversationId,
    int senderId,
    string messageText,
    List<IFormFile>? files = null)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            List<MessageFile> messageFiles = new List<MessageFile>();

            if (files != null && files.Any())
            {
                foreach (var file in files)
                {
                    FileTypeEnum? type = FileTypeDetector.GetFileType(file);
                    if (type == null) continue;

                    string fileUrl = await _fileManager.SaveFileAsync(file, "messages");

                    messageFiles.Add(new MessageFile
                    {
                        FileSize = file.Length,
                        FileType = type.Value,
                        FileUrl = fileUrl,
                    });
                }
            }

            int participantCount = await _conversationParticipantRepo.DBSet
                .CountAsync(cp => cp.ConversationId == conversationId);

            Message newMessage = new Message
            {
                ConversationId = conversationId,
                Content = messageText,
                UserId = senderId,
                SentAt = DateTime.UtcNow,
                ReadCount = 0,
                DeliveredCount = 0,
                ExpectedRecipientsCount = participantCount - 1,
                Files = messageFiles.Count > 0 ? messageFiles : null
            };

            await _messageRepo.DBSet.AddAsync(newMessage);
            await _messageRepo.SaveChangesAsync();

            Conversation conversation = await _conversationRepo.GetByIdAsync(conversationId);
            if (conversation != null)
            {
                conversation.LastMessageId = newMessage.Id;
                conversation.LastMessageTime = DateTime.UtcNow;
                await _conversationRepo.SaveChangesAsync();
            }

           
            await AddMessageStatus(newMessage);

            await transaction.CommitAsync();

            return newMessage;
        }


        private async Task AddMessageStatus(Message message)
        {
            List<ConversationParticipant> participants = await _conversationParticipantRepo.DBSet
                .Where(cp => cp.ConversationId == message.ConversationId)
                .ToListAsync();

            List<MessageStatus> messageStatuses = new List<MessageStatus>();

            foreach (var participant in participants)
            {
                if (participant.UserId == message.UserId)
                    continue;

                messageStatuses.Add(new MessageStatus
                {
                    UserId = participant.UserId,
                    MessageId = message.Id,
                    UpdatedAt = DateTime.Now,
                    Status = Models.Enums.MessageStatusEnum.None,
                });
            }

            await _messageStatusRepo.DBSet.AddRangeAsync(messageStatuses);
            await _messageStatusRepo.SaveChangesAsync();
        }


        public async Task<List<MessageStatusDTO>> GetMessageStatuses(int messageId,string domain)
        {
            var messageStatuses = await _messageStatusRepo.DBSet
                .Where(ms => ms.MessageId == messageId)
                .Select(ms => new MessageStatusDTO
                {
                    Username = ms.User.UserName,
                    AvatarUrl = $"{domain}/{ms.User.AvatarImage}",//ms.User.AvatarImage,
                    Status = ms.Status,
                    UpdatedAt = ms.UpdatedAt
                })
                .ToListAsync();

            return messageStatuses;
        }


        public async Task<(int conversationId, int messageId, int userId)?> DeleteMassage(int messageId)
        {
            Message message = await _messageRepo.DBSet
                .Include(m => m.Files)
                .Where(m => m.Id == messageId)
                .FirstOrDefaultAsync();

            if (message == null)
                return null;

            if(message.Files != null)
            foreach (var file in message.Files)
            {
                await _fileManager.DeleteFileAsync(file.FileUrl);
            }

            (int conversationId, int id, int userId) data = (message.ConversationId, message.Id,message.UserId);

            _messageRepo.DBSet.Remove(message);
            await _messageRepo.SaveChangesAsync();

            return data;
        }

            
            
    }

    public class ActionMessageDTO
    {
        public int MessageId { get; set; }
        public int senderId { get; set; }
        public bool IsAction { get; set; }
        
    }

    public class MessageStatusDTO
    {
       public  string Username { get; set; }
       public  string? AvatarUrl { get; set; }
       public  Models.Enums.MessageStatusEnum Status { get; set; }
       public  DateTime UpdatedAt { get; set; }
    }

}
