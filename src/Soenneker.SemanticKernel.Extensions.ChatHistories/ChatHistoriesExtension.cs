using System;
using Microsoft.Extensions.Logging;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using System.Diagnostics.Contracts;

namespace Soenneker.SemanticKernel.Extensions.ChatHistories;

/// <summary>
/// A collection of helpful extension methods for working with Semantic Kernel's <see cref="ChatHistory"/>.
/// Includes logging, transformation, and utility operations.
/// </summary>
public static class ChatHistoryLoggingExtensions
{
    private static readonly LogDefineOptions _skipEnabledCheck = new() { SkipEnabledCheck = true };
    private static readonly Action<ILogger, string?, Exception?> _logSystem =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "System message: {Content}", _skipEnabledCheck);
    private static readonly Action<ILogger, string?, Exception?> _logUser =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "User message: {Content}", _skipEnabledCheck);
    private static readonly Action<ILogger, string?, Exception?> _logAssistant =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Assistant message: {Content}", _skipEnabledCheck);
    private static readonly Action<ILogger, string?, Exception?> _logDeveloper =
        LoggerMessage.Define<string?>(LogLevel.Information, default, "Developer message: {Content}", _skipEnabledCheck);
    private static readonly Action<ILogger, AuthorRole, string?, Exception?> _logMessage =
        LoggerMessage.Define<AuthorRole, string?>(LogLevel.Information, default, "{Role} message: {Content}", _skipEnabledCheck);

    /// <summary>
    /// Appends a text-only projection of each source message to the target history, preserving role and text content.
    /// </summary>
    /// <param name="source">The source chat history containing the messages to copy.</param>
    /// <param name="target">The target chat history to which the messages will be copied.</param>
    public static void CopyTo(this ChatHistory source, ChatHistory target)
    {
        if (ReferenceEquals(source, target))
        {
            foreach (ChatMessageContent message in source)
                target.AddMessage(message.Role, message.Content);

            return;
        }

        for (int i = 0; i < source.Count; i++)
        {
            ChatMessageContent message = source[i];
            target.AddMessage(message.Role, message.Content);
        }
    }

    /// <summary>
    /// Creates a new <see cref="ChatHistory"/> with the specified system message prepended to the beginning.
    /// All original messages are preserved and appended after the system message.
    /// </summary>
    /// <param name="history">The original chat history to copy.</param>
    /// <param name="systemMessage">The system message to insert at the beginning.</param>
    /// <returns>A new <see cref="ChatHistory"/> with the system message prepended.</returns>
    [Pure]
    public static ChatHistory WithPrependedSystemMessage(this ChatHistory history, string systemMessage)
    {
        var newHistory = new ChatHistory();
        newHistory.AddSystemMessage(systemMessage);
        history.CopyTo(newHistory);
        return newHistory;
    }

    /// <summary>
    /// Creates a new <see cref="ChatHistory"/> with a system message inserted
    /// after all existing system messages, but before any other message type.
    /// </summary>
    /// <param name="history">The original chat history to copy.</param>
    /// <param name="content">The system message content to insert.</param>
    /// <returns>A new <see cref="ChatHistory"/> with the inserted system message.</returns>
    [Pure]
    public static ChatHistory InsertSystemMessageAfterExistingSystemMessages(this ChatHistory history, string content)
    {
        var newHistory = new ChatHistory();
        bool inserted = false;

        for (int i = 0; i < history.Count; i++)
        {
            ChatMessageContent message = history[i];

            if (!inserted && message.Role != AuthorRole.System)
            {
                newHistory.AddSystemMessage(content);
                inserted = true;
            }

            newHistory.AddMessage(message.Role, message.Content);
        }

        if (!inserted)
        {
            newHistory.AddSystemMessage(content);
        }

        return newHistory;
    }

    /// <summary>
    /// Removes all system messages from the chat history.
    /// </summary>
    /// <param name="history">The original chat history to filter.</param>
    /// <returns>A new <see cref="ChatHistory"/> with only non-system messages.</returns>
    [Pure]
    public static ChatHistory RemoveSystemMessages(this ChatHistory history)
    {
        var filtered = new ChatHistory();

        for (int i = 0; i < history.Count; i++)
        {
            ChatMessageContent message = history[i];
            if (message.Role != AuthorRole.System)
                filtered.AddMessage(message.Role, message.Content);
        }

        return filtered;
    }

    /// <summary>
    /// Creates a text-only copy of the chat history, preserving each message's role and text content.
    /// </summary>
    /// <param name="history">The original chat history to clone.</param>
    /// <returns>A new <see cref="ChatHistory"/> containing the projected text messages.</returns>
    [Pure]
    public static ChatHistory Clone(this ChatHistory history)
    {
        var clone = new ChatHistory();

        history.CopyTo(clone);

        return clone;
    }

    /// <summary>
    /// Adds a system message to the chat history and logs the content at the specified log level.
    /// </summary>
    /// <param name="history">History for the add system message logged operation.</param>
    /// <param name="content">Content to render, store, or send.</param>
    /// <param name="logger">Optional logger to record the message.</param>
    /// <param name="level">Logging level used for the console entry.</param>
    /// <returns>The modified <see cref="ChatHistory"/> instance.</returns>
    public static ChatHistory AddSystemMessageLogged(this ChatHistory history, string content, ILogger? logger = null, LogLevel level = LogLevel.Information)
    {
        history.AddSystemMessage(content);
        if (logger?.IsEnabled(level) == true)
        {
            if (level == LogLevel.Information)
                _logSystem(logger, content, null);
            else
                logger.Log(level, "System message: {Content}", content);
        }
        return history;
    }

    /// <summary>
    /// Adds a user message to the chat history and logs the content at the specified log level.
    /// </summary>
    /// <param name="history">History for the add user message logged operation.</param>
    /// <param name="content">Content to render, store, or send.</param>
    /// <param name="logger">Optional logger to record the message.</param>
    /// <param name="level">Logging level used for the console entry.</param>
    /// <returns>The modified <see cref="ChatHistory"/> instance.</returns>
    public static ChatHistory AddUserMessageLogged(this ChatHistory history, string content, ILogger? logger = null, LogLevel level = LogLevel.Information)
    {
        history.AddUserMessage(content);
        if (logger?.IsEnabled(level) == true)
        {
            if (level == LogLevel.Information)
                _logUser(logger, content, null);
            else
                logger.Log(level, "User message: {Content}", content);
        }
        return history;
    }

    /// <summary>
    /// Adds an assistant message to the chat history and logs the content at the specified log level.
    /// </summary>
    /// <param name="history">History for the add assistant message logged operation.</param>
    /// <param name="content">Content to render, store, or send.</param>
    /// <param name="logger">Optional logger to record the message.</param>
    /// <param name="level">Logging level used for the console entry.</param>
    /// <returns>The modified <see cref="ChatHistory"/> instance.</returns>
    public static ChatHistory AddAssistantMessageLogged(this ChatHistory history, string content, ILogger? logger = null, LogLevel level = LogLevel.Information)
    {
        history.AddAssistantMessage(content);
        if (logger?.IsEnabled(level) == true)
        {
            if (level == LogLevel.Information)
                _logAssistant(logger, content, null);
            else
                logger.Log(level, "Assistant message: {Content}", content);
        }
        return history;
    }

    /// <summary>
    /// Adds a developer message to the chat history and logs the content at the specified log level.
    /// </summary>
    /// <param name="history">History for the add developer message logged operation.</param>
    /// <param name="content">Content to render, store, or send.</param>
    /// <param name="logger">Optional logger to record the message.</param>
    /// <param name="level">Logging level used for the console entry.</param>
    /// <returns>The modified <see cref="ChatHistory"/> instance.</returns>
    public static ChatHistory AddDeveloperMessageLogged(this ChatHistory history, string content, ILogger? logger = null, LogLevel level = LogLevel.Information)
    {
        history.AddDeveloperMessage(content);
        if (logger?.IsEnabled(level) == true)
        {
            if (level == LogLevel.Information)
                _logDeveloper(logger, content, null);
            else
                logger.Log(level, "Developer message: {Content}", content);
        }
        return history;
    }

    /// <summary>
    /// Logs all messages in the chat history at the specified log level.
    /// </summary>
    /// <param name="history">The chat history whose messages will be logged.</param>
    /// <param name="logger">The logger used to record the messages.</param>
    /// <param name="level">The log level to use. Defaults to Information.</param>
    /// <returns>The same <see cref="ChatHistory"/> instance, for fluent chaining.</returns>
    public static ChatHistory LogAllMessages(this ChatHistory history, ILogger? logger = null, LogLevel level = LogLevel.Information)
    {
        if (logger?.IsEnabled(level) != true)
            return history;

        foreach (ChatMessageContent message in history)
        {
            if (level == LogLevel.Information)
                _logMessage(logger, message.Role, message.Content, null);
            else
                logger.Log(level, "{Role} message: {Content}", message.Role, message.Content);
        }

        return history;
    }
}
