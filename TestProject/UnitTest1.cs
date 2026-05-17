using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using System.Collections;


namespace TestProject
{
    public class UnitTest1: IClassFixture<CustomWebApplicationFactory>
    {

        private readonly CustomWebApplicationFactory _factory;

        public UnitTest1()
        {
            _factory = new CustomWebApplicationFactory();
        }

        [Fact]
        public async Task SendMessage_Should_Broadcast_Message()
        {
            // Arrange
            var connection = new HubConnectionBuilder()
                .WithUrl("http://localhost/chathub", options =>
                {
                    options.HttpMessageHandlerFactory = _ =>
                        _factory.Server.CreateHandler();
                })
                .Build();

            string? receivedText = null;

            await connection.InvokeAsync("JoinConversation",1);

            connection.On<dynamic>("ReceiveMessage", message =>
            {
                receivedText = message.text;
            });

            await connection.StartAsync();

            // Act
            await connection.InvokeAsync("SendMessage", 1, "Hello Test");

            // Small delay for async broadcast
            await Task.Delay(500);

            // Assert
            Assert.Equal("Hello Test", receivedText);

            await connection.DisposeAsync();
        }
    }
}
