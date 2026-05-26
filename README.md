# quicksheet-ollama

> Local AI in a cell — private, fast, no API key needed.

A [QuickSheet](https://github.com/cemheren/QuickSheet) extension that queries your local [Ollama](https://ollama.com) instance. Ask questions, summarize text, translate, brainstorm — all from your desktop wallpaper spreadsheet. Your data never leaves your machine.

## Why

- **🔒 Private** — everything runs locally, zero data leaves your machine
- **⚡ Fast** — no network round-trip to cloud APIs
- **🆓 Free** — no API keys, no subscriptions, no token limits
- **🧠 Any model** — use llama3, mistral, codellama, gemma, phi, or any Ollama-supported model

## Prerequisites

1. Install [Ollama](https://ollama.com/download)
2. Pull a model: `ollama pull llama3`
3. Ensure Ollama is running: `ollama serve`

## Install

```
ext: github:cemheren/quicksheet-ollama
```

## Usage

| Cell content | Result |
|---|---|
| `ollama: what is the capital of France` | Paris is the capital of France... |
| `ollama: model mistral explain recursion briefly` | Recursion is when a function calls itself... |
| `ollama: model codellama write a fizzbuzz in python` | def fizzbuzz(n): ... |
| `ollama: models` | Models: llama3 (4.7GB), mistral (4.1GB), codellama (3.8GB) |
| `ollama: summarize The quick brown fox jumped over...` | A fox jumped over a lazy dog. |
| `ollama: translate to spanish: hello world` | Hola mundo |

## How it works

- Default model: `llama3` (change with `model <name>` prefix)
- Connects to Ollama at `http://localhost:11434`
- Responses truncated to 500 chars for cell readability
- Generation capped at 200 tokens for fast responses
- If Ollama isn't running, shows a helpful error message

## Build

```bash
dotnet build
dotnet run
```

Reads JSON-lines from stdin, writes JSON-lines to stdout (QuickSheet extension protocol).

## Protocol

```jsonl
{"input": "what is 2+2"}
→ {"output": "2 + 2 equals 4."}
```

## License

MIT

---

Part of the [QuickSheet](https://github.com/cemheren/QuickSheet) extension ecosystem.
