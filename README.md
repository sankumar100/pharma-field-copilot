# Pharma Field Rep Copilot

A medical rep visits 10–15 doctors a day with under five minutes of prep each, then spends 20+ minutes every evening typing visit reports. The copilot gives a grounded two-minute brief before each visit and turns a dictated voice note into a compliant, structured DCR after it.

> **Synthetic data only.** Every doctor, product, brand and company in this repo is invented. No real company, doctor or patient data is used anywhere.

## What it does (MVP)

1. **Pre-visit brief:** "Who am I seeing next and what should I pitch?" returns the doctor's profile, last 3 visits, prescribing pattern (ours vs competitor), 1–2 products to pitch with approved talking points, and open follow-ups.
2. **Post-visit DCR:** a dictated note becomes a structured visit report (doctor, products detailed, samples, feedback, follow-up), submitted only after the rep confirms.

## Architecture

An ASP.NET Core API runs a Claude agent that reaches three MCP servers, one per "enterprise system", each over deliberately messy data:

| MCP server | Stands in for |
|---|---|
| `crm` | Field-force CRM (MySQL): doctors, visits, DCRs |
| `rx-insights` | Syndicated prescription audit (CSV) |
| `product-kb` | Product monographs and approved promotional claims |

See [docs/architecture.md](docs/architecture.md).

## Repo layout

```
src/Copilot.Api/        ASP.NET Core minimal API
src/Copilot.Agent/      agent loop and guardrails
src/Mcp.Crm/            MCP server: CRM
src/Mcp.RxInsights/     MCP server: Rx insights
src/Mcp.ProductKb/      MCP server: product knowledge
tests/Copilot.Evals/    eval suite
data/synthetic/         generated synthetic data
docs/                   architecture notes
```

## Out of scope

Real auth and multi-tenancy, a real speech-to-text pipeline (device STT or typed text instead), offline sync, expenses, and any real company data.

## Build

```
dotnet build
dotnet test
```

## Status

Week 1 of 10: scope and scaffold. See the roadmap in the build log.

## Licence

MIT
