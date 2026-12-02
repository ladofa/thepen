namespace ThePen
{
	/// <summary>
	/// Prompt for AI chat services (Claude, Gemini, ChatGPT, ...) to write an .html overlay for ThePen,
	/// in the language in use (Prompts\overlay.{code}.md). The user pastes it and writes what the overlay
	/// should do at the end. It describes how ThePen shows the page, keep it in step with Overlay.xaml.cs.
	/// </summary>
	internal static class AiPrompt
	{
		public static string Text =>
			Lang.ReadResource($"ThePen.Prompts.overlay.{Lang.Code}.md")
			?? Lang.ReadResource("ThePen.Prompts.overlay.en.md");
	}
}
