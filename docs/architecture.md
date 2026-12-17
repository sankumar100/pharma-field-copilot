# Architecture

## Overview

```
[Android / Web UI]
      |  HTTPS (text, or STT output)
      v
[Copilot API — ASP.NET Core]
   - Agent loop (Claude, tool use)
   - Guardrail layer (pre-tool + post-output checks)
   - Session + audit log
      |  MCP (stdio locally, streamable HTTP when hosted)
      +--> [MCP: crm]          -> MySQL (doctors, visits, dcr)
      +--> [MCP: rx-insights]  -> CSV "syndicated Rx" extracts
      +--> [MCP: product-kb]   -> JSON/markdown monographs + approved claims

[Evals — xUnit runner in GitHub Actions]
```

Each MCP server wraps one "enterprise system" with its own data quality problems, as in a real deployment. The agent never touches a database directly.

## Data sources and their deliberate mess

| Source | Stands in for | Deliberate mess |
|---|---|---|
| crm (MySQL) | Field-force CRM | Visit notes in Hinglish and abbreviations ("dr busy, gave 2 strps, f/u nxt wk"); duplicate doctors ("Dr. R.K. Sharma" vs "Rajesh Kumar Sharma"); missing specialties |
| rx-insights (CSV) | Monthly syndicated prescription audit | Different doctor IDs from CRM, name-and-city matching only; brand vs molecule names; monthly gaps |
| product-kb (JSON/MD) | Medical affairs monographs | Long free text; only a subset of claims are approved for promotion, and the rest must never be pitched |

All products, doctors and companies are invented (e.g. Cardivas, Glucora, Respiclear).

## MCP tools (first draft)

**crm**
- `search_doctors(query, city?)`: candidate matches with confidence (fuzzy names)
- `get_doctor_profile(doctor_id)`
- `get_visit_history(doctor_id, last_n=3)`
- `get_todays_plan(rep_id, date)`
- `create_dcr_draft(rep_id, doctor_id, fields)` → draft_id (no side effect beyond the draft)
- `submit_dcr(draft_id, confirmation_token)`: the token is issued only after the user confirms

**rx-insights**
- `get_prescribing_pattern(doctor_name, city, months=6)`: our share vs competitor by therapy area
- `resolve_doctor(name, city)`: maps a CRM doctor to an Rx doctor with match confidence

**product-kb**
- `get_product(brand_or_molecule)`
- `get_approved_claims(product_id)`: promotional-approved claims only, with reference IDs

## Decisions (Week 1)

| Decision | Choice |
|---|---|
| MCP server language | C# with the official MCP C# SDK |
| Agent runtime | Hand-rolled tool-use loop in C# first |
| Data store | MySQL in Docker locally; Azure hosting decided later |
| Demo UI | Decided in Week 9 (Android if on schedule, else web) |
| Repo / licence | pharma-field-copilot, MIT |
