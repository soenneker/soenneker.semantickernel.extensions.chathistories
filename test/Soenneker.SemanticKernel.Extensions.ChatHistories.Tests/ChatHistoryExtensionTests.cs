using Microsoft.SemanticKernel.ChatCompletion;
using Soenneker.Tests.Unit;
using System.Threading.Tasks;

namespace Soenneker.SemanticKernel.Extensions.ChatHistories.Tests;

public sealed class ChatHistoryExtensionTests : UnitTest
{
    [Test]
    public async Task Cloning_and_filtering_preserve_message_order()
    {
        var history = new ChatHistory();
        history.AddSystemMessage("system");
        history.AddUserMessage("question");
        history.AddAssistantMessage("answer");

        ChatHistory clone = ChatHistoryLoggingExtensions.Clone(history);
        ChatHistory filtered = history.RemoveSystemMessages();
        await Assert.That(clone.Count).IsEqualTo(3);
        await Assert.That(clone[0].Role == AuthorRole.System).IsTrue();
        await Assert.That(filtered.Count).IsEqualTo(2);
        await Assert.That(filtered[0].Content).IsEqualTo("question");
        await Assert.That(filtered[1].Content).IsEqualTo("answer");
        await Assert.That(history.Count).IsEqualTo(3);
    }
}
