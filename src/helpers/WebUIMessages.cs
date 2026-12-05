using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Collections.Generic;

namespace LetheChat
{
    /// <summary>
    /// A tool call rendered as a card inside a chat message. <see cref="Done"/> false marks a call
    /// still executing (spinner); history-loaded cards are always done.
    /// Serialized with camelCase names (see <see cref="WebChatProtocol"/>) matching chat.js.
    /// </summary>
    internal sealed class ToolCardDto
    {
        public string CallId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Args { get; set; }
        public string? Result { get; set; }
        public string? Error { get; set; }
        public bool Done { get; set; } = true;
        public bool Success { get; set; }
        public long DurationMs { get; set; }
        public string? ImagesHtml { get; set; }
    }

    /// <summary>
    /// A chat message row for the WebView frontend. Html / ThinkHtml are Markdig-rendered on the
    /// app side; the page only injects them. The author name lives in the header row, not in Html.
    /// </summary>
    internal sealed class ChatMessageDto
    {
        public string Guid { get; set; } = string.Empty;
        public string Role { get; set; } = "system";
        public string Icon { get; set; } = "gears.png";
        public string Author { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Html { get; set; } = string.Empty;
        public string? ThinkHtml { get; set; }
        public string? ThinkLabel { get; set; }
        public string? ImagesHtml { get; set; }
        public List<ToolCardDto>? ToolCalls { get; set; }

        /// <summary> True for synthetic rows with no history entry (e.g. a dangling tool-activity row):
        /// the page hides the edit affordance on those. </summary>
        public bool Locked { get; set; }
    }

    /// <summary>
    /// Serialization for the chat WebView command protocol (C# -> page). Commands are plain objects
    /// with a "type" discriminator, posted through CoreWebView2.PostWebMessageAsJson.
    /// </summary>
    internal static class WebChatProtocol
    {
        private static readonly JsonSerializerSettings _json = new()
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        public static string Serialize(object command) => JsonConvert.SerializeObject(command, _json);
    }
}
