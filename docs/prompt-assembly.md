# Prompt Assembly

On every turn, the library rebuilds the full prompt from scratch. Nothing is cached between turns except the memory stores themselves. In simplified order:

1. **Context plugins** run first. They can adjust the input, add to the system prompt, or post-process output. The skills plugin and the anti-slop / formatting filters work this way.
2. **The character's brain** decides what to bring up, such as pending insights (eureka memories) or a welcome-back message.
3. **Retrieval** runs: semantic search, the fact two-hop lookup, keyword triggers and sticky entries. See [Topical Memory](memory-system.md#topical-memory-rag--keywords).
4. **The system prompt** is built in layers:
   - base persona prompt
   - the character's personal notes
   - writing style
   - scenario
   - plugin text
   - important memories
   - earlier history (period summaries)
   - previous sessions (session summaries)
   - known facts
   - tool instructions
5. **The chat history** is added, with the recalled memories placed in it (retrieved sessions a few messages before the end, other memories in the system prompt or just above the latest message).
6. **A final trim** removes the oldest messages until everything fits. On llama.cpp, this uses **exact token counts** from the server rather than estimates. Old tool-call chains and old images are also pruned to save space.

## Budgets

Every memory tier has its own **token budget**, configurable in the settings. This is the guarantee that a long history never pushes the conversation itself out of context: each layer can only spend what it was given, and the trim at the end only ever touches the chat log.

## Inspecting the result

The exact full prompt sent to the model on the last turn is viewable from the app, along with a live, color-coded system log. The status bar shows how full the context window is. See [Transparency and Control](transparency-and-control.md).
