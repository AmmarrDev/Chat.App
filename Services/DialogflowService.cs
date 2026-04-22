using Google.Apis.Auth.OAuth2;
using Google.Cloud.Dialogflow.V2;
using Grpc.Auth;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using static Google.Rpc.Context.AttributeContext.Types;

namespace Chat.App.Services
{
    public class DialogflowService
    {
        private readonly SessionsClient _sessionsClient;
        private readonly string _projectId;
        private readonly string _languageCode;

        public DialogflowService(IConfiguration config)
        {
            _projectId = config["Dialogflow:ProjectId"]!;
            _languageCode = config["Dialogflow:LanguageCode"] ?? "en";

            var credPath = config["Dialogflow:CredentialsPath"]!;
            var credential = GoogleCredential.FromFile(credPath)
                .CreateScoped(SessionsClient.DefaultScopes);

            _sessionsClient = new SessionsClientBuilder
            {
                ChannelCredentials = credential.ToChannelCredentials()
            }.Build();
        }

        public async Task<string> DetectIntentAsync(string sessionId, string userMessage)
        {
            var session = SessionName.FromProjectSession(_projectId, sessionId);
            // Google Dialogflow 
            //"I need to book a flight"
            //         ↓
            //    NLP Engine
            //         ↓
            //Training Phrases se match dhundha:
            // "I need to book a flight" book.flight intent!
            //         ↓
            //Response return:
            var queryInput = new QueryInput
            {
                Text = new TextInput
                {
                    Text = userMessage,
                    LanguageCode = _languageCode
                }
            };

            var request = new DetectIntentRequest
            {
                Session = session.ToString(),
                QueryInput = queryInput
            };

            var response = await _sessionsClient.DetectIntentAsync(request);

            return response.QueryResult.FulfillmentText;
        }
    }
}
