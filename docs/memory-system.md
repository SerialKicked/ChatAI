# The Memory System

The memory system is the core of Lethe Chat, and the reason the app exists. It is built so a character can carry a sense of shared history over months: continuity, callbacks to older conversations, and knowledge of you that builds up over time.

An LLM has no memory of its own — everything it "knows" about you has to fit in its context window. Lethe Chat models memory more like a person's: recent things in full detail, last week as clear summaries, months ago as broad strokes, stable facts about you simply *known* at all times, and specific topics coming back to mind exactly when they become relevant again.

This document covers the whole system: the five tiers, topical recall (keywords + semantic search), and the life cycle that keeps memories fresh instead of endless.

## Sessions

Conversations are divided into **sessions**, roughly one sitting or one day of chat. When a session ends, it is archived and processed into structured memory by the LLM itself. From that point on, it feeds several memory layers, each with its own token budget so none of them can crowd out the others.

## The five tiers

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

Facts also act as a **retrieval shortcut**, described in the [two-hop lookup](#the-fact-two-hop-lookup) below.

### Tier 5 - Topical memories

Everything else (old sessions, lorebook entries, research results, journal entries, goals, things the character chose to memorize) lives in a searchable memory vault. It is recalled only when the current conversation makes it relevant — which is the subject of the next section.

## One format for everything

Every memory, whatever its origin, is stored as the same `MemoryUnit` structure: a name, content, category, priority, insertion behavior, and an embedding. This is why session summaries, lorebook entries, web research and the character's own notes can all be searched, edited and browsed the same way, in the same Memory Browser (see [Transparency and Control](transparency-and-control.md)).

---

## Topical Memory: RAG + Keywords

"Topical" memory is about bringing the right thing back at the right moment. Lethe Chat combines two complementary approaches, because each one covers the other's weaknesses: **keyword triggers** for precision, and **semantic search** for recall without the right words.

### Keyword triggers (lorebooks / World Info)

Users who know SillyTavern-style lorebooks will feel at home:

- Each entry has **main and secondary keywords**, combined with **And / Or / Not** logic.
- Matching is whole-word, over a configurable scan depth.
- Entries can have a **trigger chance** (for variety) and a **duration** (how many turns they stay active once triggered).
- Entries can be **sticky** (always present).
- Lorebooks can be attached per character, and SillyTavern World Info files can be imported.

Keywords are predictable, which makes them the right tool for names, places and anything with a specific word attached.

### Semantic search (RAG)

Keywords fail when the user talks *about* something without naming it. For that, the library uses embeddings:

- A local embedding model (**gte-large**, run through LLamaSharp inside the app) turns each memory into a vector. No external service is involved.
- Vectors are stored in an **HNSW** index (the same family of algorithm used by large vector databases), so search stays fast even with a lot of memories.
- Before searching, the user's message is **rewritten into the third person**, so "do you remember my sister?" becomes something closer to how the memory itself is phrased. This noticeably improves matching.
- Only results within a strict similarity threshold are kept, and only a few of them (top 3 by default). Weak or loose matches are discarded rather than forced into the prompt.
- Lorebook entries can **opt in** to semantic search, so they can be triggered without their keywords.

Note: gte-large is English-oriented, so semantic recall is weaker in other languages. Keyword triggers are not affected. See [Limitations](limitations.md).

### The fact "two-hop" lookup

Session summaries cover many topics at once, which makes them hard to match precisely. A long summary that mentions your cat once among ten other subjects will not score well against "how's my cat doing?".

Known facts fix this. The message is first compared to the small, focused fact embeddings. If a fact matches, the library follows it back to the **session(s) it came from** and brings those in. A tiny, precise embedding opens the door to the full memory, much like a single cue can bring back a whole conversation.

### Roleplay-aware recall

Sessions are tagged as roleplay or not, and the character's brain adjusts recall based on whether you are currently in roleplay. A fictional adventure doesn't bleed into a real conversation about your day, and vice versa.

### Where memories land

Recalled memories are placed carefully so they don't break the flow:

- Retrieved past sessions are inserted a few messages before the end of the conversation, close to where they matter.
- Other recalled memories go either in a "relevant information" part of the system prompt or just above your latest message, depending on how they are configured.

### Seeing it work

The `/recall` slash command and the test search in the Memory Browser let you check exactly what a given sentence would recall. See [Transparency and Control](transparency-and-control.md).

---

## Memory Life Cycle

A memory system that only ever grows becomes noisy. In Lethe Chat, memories have behaviors and lifespans.

### Insertion modes

Every memory carries an insertion mode that controls when it enters the prompt:

| Mode | Behavior |
|------|----------|
| **Trigger** | Dormant until keywords or semantic search make it relevant. The default for stored knowledge. |
| **Natural** | A fresh insight (such as a research result) that the character is waiting to bring up. It surfaces when the conversation gets close to its topic, then becomes a normal Trigger memory. |
| **NaturalForced** | Like Natural, but brought up on its own after some time and messages, spaced out so it doesn't overwhelm the chat. |
| **UserReturn** | Mentioned once in the "welcome back" message when you return after being away. |
| **None** | Disabled. |

### Natural memories ("eureka" memories)

Natural memories are what let a character say *"Oh, by the way, I looked into that thing you mentioned..."* at the moment the topic comes back, instead of dumping it at the start of the next chat.

They are typically produced by background research tasks (see [The Background Agent](background-agent.md)), but any insight the character is holding on to works this way. Casual openers such as "what's up?" also give the character a chance to bring up something it has been waiting to mention.

### Decay and pruning

- Unused Natural insights expire after a while.
- Research results, goals and reminders **fade** if they are never recalled. Their lifespan grows with their priority and with how often they have been triggered, so important or frequently relevant memories survive much longer.
- Low-priority insights are discarded once used, and higher-priority ones are kept as long-term Trigger memories.
- Adding a memory that is nearly identical to an existing one replaces it instead of creating a duplicate.

The practical effect: the memory vault stays representative of what actually matters to the persona, rather than accumulating an ever-growing pile of stale trivia.

### Future-dated memories

A memory can carry a date in the future and will not surface before that date. This is the basis for reminders and schedule-type features: the character can genuinely "remember" an appointment on the right day, because the memory literally does not exist in its recall set until then.

Combined with the Memory Tools toolset (see [Tools, Skills and Agents](tools-and-skills.md)), this lets the model create its own reminders: "remind me about the dentist on Thursday" becomes a future-dated memory the character will bring up on Thursday.

---

## Token budgets

Every tier has its own **token budget**, configurable in the settings. This is the guarantee that a long history never pushes the conversation itself out of context: each layer can only spend what it was given, and the final trim only ever touches the chat log. You can rebalance the tiers to taste: more room for recent sessions, or more room for long-term facts.

## What this costs

Archiving a session triggers several LLM passes (summary, fact extraction, and occasionally a period summary). This takes from seconds to minutes depending on your hardware, and the first period-summary pass on a long existing history can take a while. The quality of these passes also depends on the model — small or weak instruction-following models produce noticeably worse memories. See [Limitations](limitations.md).
