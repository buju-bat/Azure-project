# Azure Beginner Course Design (Todo App)

**Date:** 2026-11-30  
**Status:** Approved in brainstorming; awaiting user review of this written spec  
**Repo:** Azure project todo app (`feature/todo-app`)

## Goal

Teach a complete beginner Azure, Azure DevOps Pipelines, and Terraform using this C# todo app as the only example. Success means the learner can **explain** each concept in plain words **and** **do** the steps themselves. Cost rule: **free / free-tier only** (warn before anything that can bill; prefer Free F1 and free trial credits).

## Audience

Someone new to Azure who wants baby-step lessons. Coding is not the focus; the app already exists so attention stays on cloud concepts.

## Decisions locked in

| Decision | Choice |
|----------|--------|
| Course shape | Short numbered lesson files under `docs/course/` (Approach A) |
| Terraform timing | After portal: build in Portal → clean up → recreate with Terraform |
| Success bar | Explain + do (check prompts in every lesson) |
| Cost | Free / free-tier only; no silent paid defaults |
| Deeper topics | Light “peek” only; full practice in a later todo-app course |

## What stays in the repo (unchanged intent)

- C# todo web app under `src/TodoApp` with tests under `tests/TodoApp.Tests`
- `azure-pipelines.yml`: CI always runs; Deploy stage only when `deployToAzure` is true
- No secrets, subscription IDs, or real resource names committed

## What we add

### Course docs (`docs/course/`)

| File | Purpose |
|------|---------|
| `00-start-here.md` | How to use the course, free-tier rules, definition of done |
| `01-what-azure-is.md` | Cloud vs laptop; Azure vs Azure DevOps |
| `02-subscription-and-account.md` | Subscription as billing boundary; free credits / free services |
| `03-resource-group-and-region.md` | Resource group as folder; why region matters |
| `04-app-service-portal.md` | Create free-tier web app for this todo app in Portal |
| `05-azure-devops-and-git.md` | Project, repo, where the pipeline lives |
| `06-pipeline-ci-only.md` | Build, test, artifact; deploy still off |
| `07-deploy-from-pipeline.md` | Service connection; deploy into the portal-created app |
| `08-cleanup-portal.md` | Delete resources so free-tier / credits stay safe |
| `09-terraform-basics.md` | IaC idea; providers; local state in plain words |
| `10-terraform-this-app.md` | Recreate resource group + App Service with `infra/` |
| `11-what-you-know-now.md` | Final explain + do checklist for the main path |
| `12-peek-whats-next.md` | Short touch on Azure SQL, Key Vault, Terraform modules/workspaces, GitHub Actions — vocabulary only, no deep labs |

### Lesson template (every main lesson)

1. **In one sentence** — purpose  
2. **Words first** — define every new term  
3. **Picture in words** — tiny story tying the idea to this todo app  
4. **Do it** — numbered Portal / DevOps / CLI / Terraform steps  
5. **Check yourself** — 3–5 explain-and-do prompts  
6. **Stop / money** — what is free, what to avoid, when to delete  

### Front door and redirects

- `README.md` — run the app locally; point learners to `docs/course/00-start-here.md` as the course start  
- `docs/learn-azure-pipelines.md` — keep as a short pointer to the relevant course lessons (so old links still work)

### Terraform (`infra/`)

Beginner-commented files only:

- `providers.tf` — Azure provider; note about auth for learning  
- `main.tf` — resource group + Linux App Service aimed at free-capable SKU  
- `variables.tf` — names/region as variables (placeholders, not real secrets)  
- `outputs.tf` — app URL / names to copy into pipeline parameters  
- `.gitignore` under `infra/` or root entries for `.terraform/`, `*.tfstate*`  

**State:** local only for this course. Explain what state is. Do **not** set up remote state in Azure Storage here.

**Free-tier honesty:** If Free F1 cannot host this .NET version in the learner’s region, lessons say so and offer: (a) carefully use free credit on the cheapest plan, or (b) stop at CI-only and still complete explain+do checks. Never default to paid without a warning.

### Peek lesson (`12-peek-whats-next.md`) — touch base only

One short section each, plain English + “when you’d use this with a todo app later”:

1. **Azure SQL** — database in Azure instead of SQLite on the web app disk  
2. **Key Vault** — place for secrets so they are not in YAML or source  
3. **Terraform modules / workspaces** — reuse and separate environments (dev/prod) without deep practice  
4. **GitHub Actions** — same CI/CD idea as Azure Pipelines, different host  

Explicit: no create labs for these four in this course. Full practice belongs in a later todo-app course.

## Out of scope (this course)

- Deep labs for Azure SQL, Key Vault, Terraform modules/workspaces, GitHub Actions  
- Kubernetes / AKS, production HA, multi-region  
- Rewriting the C# app for teaching (only tiny doc/path fixes if needed for free-tier deploy)

## Architecture (learning path)

```text
Laptop (dotnet run / test)
    → understand Azure words (01–03)
    → create App Service in Portal (04) [free-tier]
    → Azure DevOps + git (05)
    → Pipeline CI + artifact (06)
    → Deploy to App Service (07)
    → Delete portal resources (08)
    → Terraform basics (09)
    → Terraform recreates RG + App Service (10)
    → Checklist (11)
    → Peek ahead (12) → later course
```

## Success criteria

- Learner can explain: subscription, resource group, region, App Service, Azure DevOps, pipeline, stage, job, step, artifact, service connection, Terraform, provider, state  
- Learner can: create free-tier (or credit-warned) resources in Portal, run CI with deploy off, optionally deploy, clean up, and `terraform apply` the `infra/` stack  
- Repo never contains real secrets or production names  

## Implementation note (for the next planning step)

Implementation is mostly documentation + `infra/` Terraform + README / redirect updates. App and pipeline behavior stay as they are unless a free-tier deploy detail requires a small, documented tweak.
