# Transparency and Control

A complex memory system is only trustworthy if you can see what it does. Lethe Chat lets you look inside every layer of it.

## Memory Browser

Browse all memories and known facts for the current character:

- view, edit or delete any memory, whatever its origin (session summaries, lorebook entries, research results, journals, goals)
- inspect known facts and their reference counts
- run a **test semantic search** to see exactly what a given sentence would recall

Because everything is stored in the same `MemoryUnit` format (see [The Memory System](memory-system.md)), one browser covers the whole vault.

## Chat History Manager

Browse and manage sessions:

- switch back to any previous session
- insert or delete individual sessions
- **regenerate summaries** for a session
- **re-embed** everything (useful after changing settings or repairing data)
- **rebuild long-term period summaries** (weeks, months, quarters)

## Prompt and log inspection

- **Full prompt viewer:** see the exact, complete prompt sent to the model on the last turn, with every layer described in [Prompt Assembly](prompt-assembly.md) visible.
- **System log:** a live, color-coded log of what the app and library are doing, including memory operations and background tasks.
- **Status bar:** shows how full the context window is at all times.

## Slash commands

Useful commands include:

- `/recall` — check what the memory system would recall for a query
- `/sys` — inject a system note into the conversation
- `/skill` — skill management

## Tool confirmation

Every tool that can affect your system asks before acting. The confirmation dialog shows the tool name and its exact arguments, and you can require confirmation for all tool calls if you prefer. See [Tools, Skills and Agents](tools-and-skills.md).
