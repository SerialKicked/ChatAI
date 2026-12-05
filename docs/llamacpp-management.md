# llama.cpp Management

llama.cpp is the recommended backend, and Lethe Chat **fully manages it** from the frontend. Once the server path and your model folders are set up, you never have to touch a command line or batch file again.

## Setup

In the settings, enable *"Allow Lethe Chat to manage Llama.cpp directly"* and point the app to your `llama-server.exe`.

[ik_llama.cpp](https://github.com/ikawrakow/ik_llama.cpp) is supported too, through a dedicated option that leaves out the arguments it doesn't support.

## Model library

Add one or more folders, and Lethe Chat scans them for `.gguf` models and builds a model library. Each model keeps **its own launch profile**:

- context size, GPU layers, threads, port
- KV cache quantization, flash attention, mlock / mmap
- reasoning on/off and reasoning budget
- the matching instruct template
- any extra command-line arguments for advanced use

## Automatic companions

When a model is selected, the app looks in its folder for:

- an **`mmproj` file**, which is loaded automatically to enable **vision**
- a **`.jinja` chat template**, which is loaded automatically to override the built-in template

A green indicator shows when either one was found.

## One-click launch

Pick a model and click connect. Lethe Chat then:

1. stops any server it launched before
2. starts llama-server in the background with that model's profile
3. shows the server log live, so you can see loading progress or errors
4. waits until the server is ready
5. connects, reads the server's capabilities (tool calling, vision, context size), and applies the model's instruct template

Switching models is a matter of picking another one from the list.

## Clean process handling

The llama-server process is tied to Lethe Chat through a Windows Job Object. If the app closes, or even crashes, the server is shut down with it. No orphaned servers keep holding your VRAM in the background.

## Why llama.cpp in particular

On llama.cpp, the library can use:

- **exact token counts** for context management (OpenAI-compatible servers only allow estimates)
- **native tool calling** and **vision**, detected automatically from the server
- **advanced samplers**
- **JSON schema / GBNF grammars**, used internally for the structured passes (session summaries, fact extraction, moods, journals)

## Other backends

- **KoboldCpp:** text completion, and the only backend with text-to-speech.
- **OpenAI-compatible servers:** LM Studio, Text Generation WebUI, and similar.
- **Internal backend:** runs a GGUF model directly in the app, no separate server.

See [Getting Started](getting-started.md#choosing-a-backend) for a feature comparison.
