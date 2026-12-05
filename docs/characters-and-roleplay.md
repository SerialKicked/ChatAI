# Characters and Roleplay

## The character editor

Each character is a self-contained persona with its own configuration:

- short bio and avatar
- system prompt and writing style
- preferred sampler settings
- TTS voice (KoboldCpp only)
- lorebooks
- background tasks (see [The Background Agent](background-agent.md))
- allowed tools (see [Tools, Skills and Agents](tools-and-skills.md))
- mood and schedule options
- password protection (see [Privacy and Encryption](privacy-and-encryption.md))

Characters own their history and their memories. Switching characters switches the whole world: sessions, facts, journals and recalled topics are all per character.

## Group chats

Several characters can share one conversation:

- The next speaker can be chosen manually, in turn order, by name mention, or by the LLM itself.
- A limit on consecutive bot replies prevents the characters from talking to each other forever.
- The primary persona owns the shared history, and each character keeps its own memory.

## Scenarios, prompts, formats and samplers

All the supporting pieces have their own editors and ship with presets:

- **Scenarios** set the scene for a conversation.
- **System prompts** are reusable and can be shared between characters.
- **Instruct formats** define how the prompt is wrapped for each model family; many ship with the app, and llama.cpp models can override them with a `.jinja` template (see [llama.cpp Management](llamacpp-management.md)).
- **Sampler presets** cover temperature, top-p/top-k, penalties and the advanced samplers llama.cpp exposes.

## Output quality filters

Optional post-processing keeps the text clean:

- an **anti-slop** phrase list, filtering overused LLM-isms
- **roleplay formatting fixes**
- optional **emoji removal**

These run as context plugins at the output stage; see [Prompt Assembly](prompt-assembly.md).

## Moods and schedules

Characters can have an evolving, modular mood system and a daily routine. Both are optional and configured per character. They feed into prompt assembly and the welcome-back context; see [The Background Agent](background-agent.md).
