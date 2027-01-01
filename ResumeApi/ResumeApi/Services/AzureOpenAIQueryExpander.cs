using OpenAI.Chat;

namespace ResumeApi.Services
{
    public class AzureOpenAIQueryExpander : IQueryExpander
    {
        private const string Instructions =
        "You turn a recruiter's question into search keywords for resumes. " +
        "Return 5 to 10 related technical terms, tool names, product names or synonyms in English, " +
        "separated by spaces. Return only the terms, with no sentences and no commas.";
        private readonly ChatClient _chatClient;
        public AzureOpenAIQueryExpander(ChatClient chatClient)
        {
            _chatClient = chatClient;
        }
        public async Task<string> ExpandAsync(string question, CancellationToken cancellationToken = default)
        {
            var messages = new List<ChatMessage>
            {
                new SystemChatMessage(Instructions),
                new UserChatMessage(question)
            };
            var completion = await _chatClient.CompleteChatAsync(messages, cancellationToken: cancellationToken);
            return completion.Value.Content[0].Text.Replace(",", "");
        }

    }
}

