using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using System;

try
{
    var agent = new AzureOpenAIClient(
            new Uri("https://myaiserviceluiscoco.openai.azure.com/"),
            new AzureCliCredential())
        .GetChatClient("gpt-4o") // make sure this deployment exists
        .CreateAIAgent(
            name: "VisionAgent",
            instructions: "You are a helpful agent that can analyze images.");

    // NEW: create a thread to hold conversation state across turns
    AgentThread thread = agent.GetNewThread();

    // Turn 1
    var message = new ChatMessage(ChatRole.User, [
        new TextContent("What do you see in this image?"),
        new UriContent(
            "https://upload.wikimedia.org/wikipedia/commons/1/11/Joseph_Grimaldi.jpg",
            "image/jpeg")
    ]);

    Console.WriteLine("Calling agent (turn 1)...");
    var reply1 = await agent.RunAsync(message, thread);
    Console.WriteLine("\n=== Agent reply (turn 1) ===");
    Console.WriteLine(reply1);

    // Turn 2 (follow-up that relies on the same conversation state)
    Console.WriteLine("\nCalling agent (turn 2)...");
    var reply2 = await agent.RunAsync(
        "Now add some emojis to your answer and describe the historical context briefly.",
        thread);
    Console.WriteLine("\n=== Agent reply (turn 2) ===");
    Console.WriteLine(reply2);
}
catch (Exception ex)
{
    Console.WriteLine("\n!!! Error calling agent:");
    Console.WriteLine(ex.ToString());
}

Console.WriteLine("\nDone. Press any key to exit...");
Console.ReadKey();
