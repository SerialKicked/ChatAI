# Memory Life Cycle

A memory system that only ever grows becomes noisy. In Lethe Chat, memories have behaviors and lifespans.

## Insertion modes

Every memory carries an insertion mode that controls when it enters the prompt:

| Mode | Behavior |
|------|----------|
| **Trigger** | Dormant until keywords or semantic search make it relevant. The default for stored knowledge. |
| **Natural** | A fresh insight (such as a research result) that the character is waiting to bring up. It surfaces when the conversation gets close to its topic, then becomes a normal Trigger memory. |
| **NaturalForced** | Like Natural, but brought up on its own after some time and messages, spaced out so it doesn't overwhelm the chat. |
| **UserReturn** | Mentioned once in the "welcome back" message when you return after being away. |
| **None** | Disabled. |

## Natural memories ("eureka" memories)

Natural memories are what let a character say *"Oh, by the way, I looked into that thing you mentioned..."* at the moment the topic comes back, instead of dumping it at the start of the next chat.

They are typically produced by background research tasks (see [The Background Agent](background-agent.md)), but any insight the character is holding on to works this way. Casual openers such as "what's up?" also give the character a chance to bring up something it has been waiting to mention.

## Decay and pruning

- Unused Natural insights expire after a while.
- Research results, goals and reminders **fade** if they are never recalled. Their lifespan grows with their priority and with how often they have been triggered, so important or frequently relevant memories survive much longer.
- Low-priority insights are discarded once used, and higher-priority ones are kept as long-term Trigger memories.
- Adding a memory that is nearly identical to an existing one replaces it instead of creating a duplicate.

The practical effect: the memory vault stays representative of what actually matters to the persona, rather than accumulating an ever-growing pile of stale trivia.

## Future-dated memories

A memory can carry a date in the future and will not surface before that date. This is the basis for reminders and schedule-type features: the character can genuinely "remember" an appointment on the right day, because the memory literally does not exist in its recall set until then.

Combined with the Memory Tools toolset (see [Tools, Skills and Agents](tools-and-skills.md)), this lets the model create its own reminders: "remind me about the dentist on Thursday" becomes a future-dated memory the character will bring up on Thursday.
