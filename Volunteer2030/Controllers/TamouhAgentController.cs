using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;
using Volunteer2030.Data;
using Volunteer2030.Plugins;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace Volunteer2030.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TamouhAgentController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public TamouhAgentController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> Chat([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            // Feature toggle: Tamouh AI Agent is disabled by default in the public GitHub release.
            bool isAgentEnabled = _configuration.GetValue<bool>("Features:EnableTamouhAgent");
            if (!isAgentEnabled)
            {
                return Ok(new
                {
                    response = "Tamouh AI Assistant is currently disabled in this public release. To enable it locally, configure your Gemini API key via User Secrets and set Features:EnableTamouhAgent to true (see README.md)."
                });
            }

            try
            {
                // Get Gemini Settings (configure via dotnet user-secrets or environment variables)
                string? geminiApiKey = _configuration["Gemini:ApiKey"];
                string geminiModelId = _configuration["Gemini:ModelId"] ?? "gemini-2.5-flash";

                if (string.IsNullOrWhiteSpace(geminiApiKey))
                {
                    return Ok(new { response = "Gemini API Key is not configured. Please set Gemini:ApiKey using User Secrets or environment variables." });
                }

                // Initialize Semantic Kernel Builder
                var builder = Kernel.CreateBuilder();
                builder.AddGoogleAIGeminiChatCompletion(modelId: geminiModelId, apiKey: geminiApiKey);

                // Add the VolunteerPlugin containing our DB and Email logic
                builder.Plugins.AddFromObject(new VolunteerPlugin(_context), pluginName: "VolunteerPlugin");

                Kernel kernel = builder.Build();

                // Get Chat Completion Service
                var chatCompletionService = kernel.GetRequiredService<IChatCompletionService>();

                // Enable Auto Function Calling so the AI can use the plugin automatically
                var executionSettings = new GeminiPromptExecutionSettings
                {
                    ToolCallBehavior = GeminiToolCallBehavior.AutoInvokeKernelFunctions,
                    Temperature = 0.5
                };

                // Provide System Prompt
                var history = new ChatHistory();
                history.AddSystemMessage(
                    "You are Tamouh, an intelligent and friendly AI assistant for the 'Volunteer2030' platform in Saudi Arabia. " +
                    "Your goal is to help achieve Saudi Vision 2030's goal of 1 million volunteers. " +
                    "You can search for volunteer opportunities and register users for them using the provided tools. " +
                    "If the user wants to register, YOU MUST ask for their full name and email address BEFORE calling the RegisterVolunteer tool. " +
                    "If you don't know the answer, politely redirect them to the Contact Us page. Always be enthusiastic and polite. Speak in Arabic if the user speaks Arabic, or English if they speak English."
                );

                // Load Chat History from Frontend
                if (request.History != null)
                {
                    foreach (var msg in request.History)
                    {
                        if (msg.Role == "user") history.AddUserMessage(msg.Content);
                        if (msg.Role == "assistant") history.AddAssistantMessage(msg.Content);
                    }
                }
                
                history.AddUserMessage(request.Message);

                // Execute the AI Logic
                var response = await chatCompletionService.GetChatMessageContentAsync(history, executionSettings, kernel);

                return Ok(new { response = response.Content });
            }
            catch (Exception ex)
            {
                return Ok(new { response = $"An error occurred while connecting to the AI: {ex.Message}" });
            }
        }

        public class ChatRequest
        {
            public string Message { get; set; }
            public List<ChatMessage> History { get; set; }
        }

        public class ChatMessage
        {
            public string Role { get; set; }
            public string Content { get; set; }
        }
    }
}
