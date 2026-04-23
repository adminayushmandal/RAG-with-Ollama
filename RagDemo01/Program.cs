using Microsoft.Extensions.AI;
using OllamaSharp;
using RagDemo01.Data;

OllamaApiClient chatClient = new(new Uri("http://localhost:11434"), "gemma4:e2b");
OllamaApiClient embeddingClient = new(new Uri("http://localhost:11434"), "embeddinggemma:300m");

Console.WriteLine("===================RAG System Demo===================");

Console.WriteLine("Embedding datasource please wait...");
var vectorData = await DataSourceService.GetEmbeddedDataSourceAsync(embeddingClient);
Console.WriteLine("Datasource embedding completed.\n");

Console.WriteLine("What is your query regarding the platzi API products?");

var userinput = Console.ReadLine() ?? throw new InvalidOperationException("User input cannot be null.");

Console.WriteLine("Embedding user's query...");
var userVector = await embeddingClient.EmbedAsync(userinput);
var ranked = vectorData.Select(x => new
{
    Item = x,
    Score = DataSourceService.CosineSimilarity([.. x.Embeddings], userVector.Embeddings.First())
})
    .OrderByDescending(x => x.Score)
    .ToList();

var topMatches = ranked.Take(3);

var context = string.Join("\n\n------------------\n\n", topMatches.Select((val, index) => $"""
Result {index + 1}
Score: {val.Score}
Id: {val.Item.Id}
Title: {val.Item.Title}
Description: {val.Item.Description}
Price : {val.Item.Price}
"""));

string prompt = $"""
    You are a helpful product assistant.

    Answer the user's question only from the retrieved product data below.
    If the answer is not clearly present in the retrieved data, say:
    "I could not find that clearly in the retrieved products."

    User Question:
    {userinput}

    Retrieved Products:
    {context}

    Give a short, helpful answer.
    Also mention which result numbers were used.
    """;

Console.WriteLine("Thinking...");
var response = chatClient.GetStreamingResponseAsync(prompt);

string finalResponse = "Answer : - ";
await foreach (var item in response)
{
    finalResponse += item.Text;
    Console.Write(item.Text);
}

Console.WriteLine("\n\n=============== Response =============");
Console.WriteLine(finalResponse);
Console.ReadKey();