# The Memory System

The memory system is the core of Lethe Chat. It is built so a character can carry a sense of shared history over months: continuity, callbacks to older conversations, and knowledge of you that builds up over time.

## Sessions

Conversations are divided into **sessions**, roughly one sitting or one day of chat. When a session ends, it is archived and processed into structured memory by the LLM itself. From that point on, it feeds several memory layers, each with its own token budget so none of them can crowd out the others.

## The tiers

### Tier 1 - The live conversation

The current session is in the prompt in full. In *FitAll* mode (the default), the app also keeps as much of the previous sessions verbatim as the context window allows. Only what no longer fits gets handed down to the summary tiers.

### Tier 2 - Session summaries (recent past)

When a session is archived, one structured LLM pass extracts:

- a **title** and a **detailed summary**
- **keywords** (key topics)
- whether it was a **roleplay** session or a "real" conversation
- **facts** learned about the user
- a **relevance score**, meaning how important the session was

The summaries of the most recent sessions that no longer fit in the chat log are placed in the system prompt in chronological order. This gives the character a running diary of the last days or weeks.

### Tier 3 - Period summaries (earlier history)

Daily sessions pile up fast, and a week of summaries is already a lot of text. So the library builds **meta-summaries** of closed calendar periods:

- **Weeks** are built from session summaries.
- **Months** are built from week summaries.
- **Quarters** are built from month summaries.

When the prompt is built, history is read *backward in time and gets coarser as it goes*: recent sessions in detail, then a couple of weeks, then a couple of months, then as many quarters as the budget allows. The timeline is filled without gaps, and periods already covered by more detailed tiers are skipped. Period summaries are only rebuilt when their source sessions change.

This is what lets a persona say something like "back in spring, when you were stressed about your exams..." without that conversation ever having been in context.

### Tier 4 - Known facts

On top of summaries, the library extracts short, single-sentence **facts** from every session. For example: "User works night shifts" or "User's cat is called Miso". Each fact is embedded on its own, and the library:

- **Deduplicates** them: when the same fact comes up again, its reference count goes up instead of creating a copy.
- **Supersedes** them: "User lives in Lyon" can replace an older "User lives in Paris". The old fact is retired rather than contradicting the new one.
- **Ranks** them by how often they come up and how recently. The top facts are always present in the system prompt (512-token budget by default).

Facts also act as a **retrieval shortcut**, described in [Topical Memory](topical-memory.md).

### Tier 5 - Topical memories

Everything else (old sessions, lorebook entries, research results, journal entries, goals, things the character chose to memorize) lives in a searchable memory vault. It is recalled only when the current conversation makes it relevant. That is the subject of [Topical Memory](topical-memory.md).

## One format for everything

Every memory, whatever its origin, is stored as the same `MemoryUnit` structure: a name, content, category, priority, insertion behavior, and an embedding. This is why session summaries, lorebook entries, web research and the character's own notes can all be searched, edited and browsed the same way, in the same Memory Browser (see [Transparency and Control](transparency-and-control.md)).

## Token budgets

Every tier has its own **token budget**, configurable in the settings. A long history can never push the live conversation out of context, and you can rebalance the tiers to taste: more room for recent sessions, or more room for long-term facts.

## What this costs

Archiving a session triggers several LLM passes (summary, fact extraction, and occasionally a period summary). This takes from seconds to minutes depending on your hardware, and the first period-summary pass on a long existing history can take a while. See [Limitations](limitations.md).
