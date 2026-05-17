//using Microsoft.EntityFrameworkCore;
//using MVC_Project2.Context;
//using MVC_Project2.Managers.ChatSystem;
//using MVC_Project2.Models.Enums;
//using MVC_Project2.Models.JobModels;
//using System;
//using Xunit;

//namespace MVC_Project2.ManagerTest
//{
//    public class ChatManagerTest
//    {
//        private readonly DbContextOptions<ContextApp> _options;
//        public ChatManagerTest()
//        {
//            _options = new DbContextOptionsBuilder<ContextApp>()
//                .UseInMemoryDatabase(databaseName: "JobApplication")
//                .Options;
//        }


//        [Fact]
//        public async Task DeliverMessagesOnConnect_Should_MarkMessagesAsDelivered()
//        {
//            using var context = new ContextApp(_options);

//            // Arrange
//            var message = new Message
//            {
//                Id = 1,
//                ConversationId = 1,
//                UserId = 2, // sender
//                ExpectedRecipientsCount = 1
//            };

//            context.Messages.Add(message);

//            context.MessageStatuses.Add(new MessageStatus
//            {
//                MessageId = 1,
//                UserId = 1, // receiver
//                Status = MessageStatusEnum.Delivered
//            });

//            await context.SaveChangesAsync();

//            var manager = new ChatManager(context);

//            // Act
//            var result = await manager.DeliverMessagesOnConnect(1);

//            // Assert
//            var status = context.MessageStatuses.First();
//            Assert.Equal(MessageStatusEnum.Delivered, status.Status);
//        }

//    }
//}
