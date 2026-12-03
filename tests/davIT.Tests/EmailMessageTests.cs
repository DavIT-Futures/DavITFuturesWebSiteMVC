using davIT.Models;
using Xunit;

namespace davIT.Tests
{
    public class EmailMessageTests
    {
        [Fact]
        public void Constructor_PopulatesContactPayloadProperties()
        {
            var message = new EmailMessage("client@example.com", "Project inquiry", "+48123456789", null);

            Assert.Equal("client@example.com", message.Sender);
            Assert.Equal("Project inquiry", message.Message);
            Assert.Equal("+48123456789", message.PhoneNumber);
            Assert.Null(message.Request);
        }

        [Fact]
        public void DefaultConstructor_InitializesNullPropertiesAndSupportsContractMutation()
        {
            IEmailMessage message = new EmailMessage();

            Assert.Null(message.Sender);
            Assert.Null(message.Message);
            Assert.Null(message.PhoneNumber);
            Assert.Null(message.Request);

            message.Sender = "info@davit.example";
            message.Message = "Hello";
            message.PhoneNumber = "+48000000000";

            Assert.Equal("info@davit.example", message.Sender);
            Assert.Equal("Hello", message.Message);
            Assert.Equal("+48000000000", message.PhoneNumber);
        }

        [Fact]
        public void Send_WithNullNonEmailOrEmptyMessage_IsNoOp()
        {
            var emptyPayload = new EmailMessage("client@example.com", string.Empty, "+48123456789", null);
            var nullMessagePayload = new EmailMessage("client@example.com", null, "+48123456789", null);

            EmailMessage.Send(null);
            EmailMessage.Send("not-an-email-message");
            EmailMessage.Send(emptyPayload);
            EmailMessage.Send(nullMessagePayload);
        }
    }
}
