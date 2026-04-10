namespace ChatbotService.Models
{
    public enum ConversationStep
    {
        None,
        AwaitingName,
        AwaitingEmail,
        AwaitingDescription,
        AwaitingConfirmation
    }

    public class TicketData
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Description { get; set; }
    }

    public class UserContext
    {
        public string? ConversationId { get; set; }
        public ConversationStep CurrentStep { get; set; } = ConversationStep.None;
        public TicketData DraftTicket { get; set; } = new TicketData();
    }

    public class UserMessageRequest
    {
        public string? ConversationId { get; set; }
        public string? Text { get; set; }
    }
}