namespace davIT.Models
{
    /// <summary>
    /// Defines a contract for dispatching website contact form messages to the configured recipient.
    /// </summary>
    public interface IContactEmailSender
    {
        /// <summary>
        /// Sends the supplied contact inquiry payload if it contains a non-empty message body.
        /// </summary>
        /// <param name="message">The contact form message payload to dispatch.</param>
        void Send(IEmailMessage message);
    }
}
