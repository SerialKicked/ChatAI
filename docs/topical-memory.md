# Topical Memory: RAG + Keywords

"Topical" memory is about bringing the right thing back at the right moment. Lethe Chat combines two complementary approaches, because each one covers the other's weaknesses: **keyword triggers** for precision, and **semantic search** for recall without the right words.

## Keyword triggers (lorebooks / World Info)

Users who know SillyTavern-style lorebooks will feel at home:

- Each entry has **main and secondary keywords**, combined with **And / Or / Not** logic.
- Matching is whole-word, over a configurable scan depth.
- Entries can have a **trigger chance** (for variety) and a **duration** (how many turns they stay active once triggered).
- Entries can be **sticky** (always present).
- Lorebooks can be attached per character, and SillyTavern World Info files can be imported.

Keywords are predictable, which makes them the right tool for names, places and anything with a specific word attached.

## Semantic search (RAG)

Keywords fail when the user talks *about* something without naming it. For that, the library uses embeddings:

- A local embedding model (**gte-large**, run through LLamaSharp inside the app) turns each memory into a vector. No external service is involved.
- Vectors are stored in an **HNSW** index (the same family of algorithm used by large vector databases), so search stays fast even with a lot of memories.
- Before searching, the user's message is **rewritten into the third person**, so "do you remember my sister?" becomes something closer to how the memory itself is phrased. This noticeably improves matching.
- Only results within a strict similarity threshold are kept, and only a few of them (top 3 by default). Weak or loose matches are discarded rather than forced into the prompt.
- Lorebook entries can **opt in** to semantic search, so they can be triggered without their keywords.

Note: gte-large is English-oriented, so semantic recall is weaker in other languages. Keyword triggers are not affected. See [Limitations](limitations.md).

## The fact "two-hop" lookup

Session summaries cover many topics at once, which makes them hard to match precisely. A long summary that mentions your cat once among ten other subjects will not score well against "how's my cat doing?".

Known facts fix this. The message is first compared to the small, focused fact embeddings. If a fact matches, the library follows it back to the **session(s) it came from** and brings those in. A tiny, precise embedding opens the door to the full memory, much like a single cue can bring back a whole conversation.

## Roleplay-aware recall

Sessions are tagged as roleplay or not, and the character's brain adjusts recall based on whether you are currently in roleplay. A fictional adventure doesn't bleed into a real conversation about your day, and vice versa.

## Where memories land

Recalled memories are placed carefully so they don't break the flow:

- Retrieved past sessions are inserted a few messages before the end of the conversation, close to where they matter.
- Other recalled memories go either in a "relevant information" part of the system prompt or just above your latest message, depending on how they are configured.

## Seeing it work

The `/recall` slash command and the test search in the Memory Browser let you check exactly what a given sentence would recall. See [Transparency and Control](transparency-and-control.md).
