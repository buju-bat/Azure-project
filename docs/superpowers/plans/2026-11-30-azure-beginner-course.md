# Azure Beginner Course Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Add a baby-step Azure + Pipelines + Terraform course (docs + `infra/`) so a total beginner can explain and do the path using this existing C# todo app, on free / free-tier rules only.

**Architecture:** Keep the C# app and `azure-pipelines.yml` as they are. Add numbered lessons under `docs/course/`, beginner Terraform under `infra/`, update `README.md` as the front door, and turn `docs/learn-azure-pipelines.md` into a short pointer. Deep labs for SQL/Key Vault/modules/GitHub Actions are out of scope; lesson 12 only peeks.

**Tech Stack:** Markdown course docs, Terraform AzureRM provider, existing ASP.NET Core todo app + Azure Pipelines YAML (unchanged behavior).

## Global Constraints

- Follow `docs/superpowers/specs/2026-11-30-azure-beginner-course-design.md` exactly for lesson list and template.
- Work on branch `feature/todo-app`. Do not rewrite the C# app unless a one-line doc path fix is required.
- Do not change pipeline deploy behavior: CI always runs; Deploy only when `deployToAzure` is true.
- No secrets, subscription IDs, tenant IDs, or real resource names in the repo.
- Free / free-tier only: every create lesson has a **Stop / money** section; never silent paid defaults.
- Every lesson `00`–`11` uses headings: `## In one sentence`, `## Words first`, `## Picture in words`, `## Do it`, `## Check yourself`, `## Stop / money`.
- Lesson `12` uses short peek sections only (no create labs).
- TargetFramework remains `net10.0`; pipeline remains `DOTNETCORE|10.0` / `10.0.x`.
- Terraform state is local only; ignore `.terraform/` and `*.tfstate*`.
- Writing tone: teach like a beginner with zero Azure knowledge; short sentences; define every new word.

---

### Task 1: Course front door and lessons 00–03

**Files:**
- Create: `docs/course/00-start-here.md`
- Create: `docs/course/01-what-azure-is.md`
- Create: `docs/course/02-subscription-and-account.md`
- Create: `docs/course/03-resource-group-and-region.md`
- Modify: `README.md`
- Modify: `.gitignore`

**Interfaces:**
- Consumes: existing app run commands (`dotnet test TodoApp.slnx`, `dotnet run --project src/TodoApp`), launch URL note from current README (`http://localhost:5078`).
- Produces: course entry at `docs/course/00-start-here.md`; README points there; `.gitignore` ignores Terraform local state and `.terraform/`.

- [ ] **Step 1: Update `.gitignore` for Terraform**

Append to `.gitignore` (keep existing entries):

```gitignore
.terraform/
*.tfstate
*.tfstate.*
*.tfvars
!*.tfvars.example
crash.log
override.tf
override.tf.json
*_override.tf
*_override.tf.json
```

- [ ] **Step 2: Rewrite `README.md` as the front door**

Replace `README.md` with:

```markdown
# Todo app — learn Azure like a beginner

This repo is a small C# todo list. The app is finished on purpose. Your job is to learn **Azure**, **Azure Pipelines**, and a little **Terraform**.

## 1. Run the app on your laptop first

```bash
dotnet test TodoApp.slnx
dotnet run --project src/TodoApp
```

Open the URL printed in the console (often `http://localhost:5078`). Add a todo, mark it complete, delete it. That is the same app you will later put on Azure.

## 2. Start the course

Open **[docs/course/00-start-here.md](docs/course/00-start-here.md)** and go in order (00 → 12).

## Free / free-tier rule

This course is written for **free or free-tier only**. Every lesson that creates something in Azure has a **Stop / money** section. Read it before you click Create.

## Files you will meet

| Path | What it is |
|------|------------|
| `src/TodoApp/` | The todo website |
| `azure-pipelines.yml` | The build and optional deploy recipe |
| `infra/` | Terraform files that recreate Azure resources with code |
| `docs/course/` | The baby-step lessons |
```

- [ ] **Step 3: Write lesson 00**

Create `docs/course/00-start-here.md` with this exact structure and content:

```markdown
# 00 — Start here

## In one sentence

This file tells you how to use the course, what “done” means, and the free-tier money rule.

## Words first

- **Course** — a path of short lessons. Do them in order.
- **Lesson** — one small idea, then a few steps, then a check.
- **Azure** — Microsoft’s cloud. Other people’s computers you rent (sometimes for free) to run your website.
- **Free tier** — a small set of Azure things you can use without paying, or with free trial credits. Limits apply.
- **Explain + do** — success means you can say the idea in your own words *and* perform the steps.

## Picture in words

Think of this repo as a toy website (the todo app) plus a classroom (these lessons). You already have the toy. The classroom teaches you how to put that toy on Azure safely.

## Do it

1. Finish the README step: run the app locally and use the todo page once.
2. Skim the lesson list below so you know the road.
3. Go to [01-what-azure-is.md](01-what-azure-is.md) next. Do not skip ahead to Terraform.

### Lesson list

| # | File | Topic |
|---|------|-------|
| 00 | this file | How to learn |
| 01 | `01-what-azure-is.md` | What Azure is |
| 02 | `02-subscription-and-account.md` | Subscription and free stuff |
| 03 | `03-resource-group-and-region.md` | Folders and places |
| 04 | `04-app-service-portal.md` | Create the website host in Portal |
| 05 | `05-azure-devops-and-git.md` | Azure DevOps and your repo |
| 06 | `06-pipeline-ci-only.md` | Build and test pipeline |
| 07 | `07-deploy-from-pipeline.md` | Deploy the zip |
| 08 | `08-cleanup-portal.md` | Delete portal resources |
| 09 | `09-terraform-basics.md` | What Terraform is |
| 10 | `10-terraform-this-app.md` | Recreate resources with code |
| 11 | `11-what-you-know-now.md` | Final checklist |
| 12 | `12-peek-whats-next.md` | Short peek at later topics |

## Check yourself

1. Say out loud: what is this course for?
2. Can you open the todo app on your laptop right now?
3. Will you do lessons in order, or jump to Terraform first? (Correct answer: in order.)

## Stop / money

You have not created anything in Azure yet. Good. Do not create paid resources “just to try.” Wait for each lesson’s **Stop / money** section.
```

- [ ] **Step 4: Write lessons 01–03**

Create `docs/course/01-what-azure-is.md`:

```markdown
# 01 — What Azure is

## In one sentence

Azure is Microsoft’s cloud; Azure DevOps is the separate place that can build and ship your code.

## Words first

- **Cloud** — computers in a data center that you use over the internet.
- **Azure** — Microsoft’s cloud products (websites, databases, storage, and more).
- **Azure Portal** — the website where you click to create and see Azure things: [https://portal.azure.com](https://portal.azure.com).
- **Azure DevOps** — a different product for git repos, boards, and **pipelines** (build robots). Not the same as the Azure Portal, even though the name starts with Azure.
- **On your laptop** — `dotnet run` runs the todo app only on your machine. Azure is for running it on a server other people can open.

## Picture in words

Your laptop is your kitchen. Azure is a restaurant kitchen for hire. Azure DevOps is the recipe card and the cook who follows it every time you push code.

## Do it

1. Open [https://portal.azure.com](https://portal.azure.com) and sign in (create a free account if you need one — next lesson talks about free).
2. Look at the top search box. Type `subscriptions` but do not create anything yet. You are only learning where the Portal is.
3. Open a second tab for [https://dev.azure.com](https://dev.azure.com). That is Azure DevOps. Notice it looks different from the Portal.
4. Keep both bookmarks. You will use Portal for “things that run,” DevOps for “build and deploy.”

## Check yourself

1. Explain cloud in one sentence without the word “cloud.”
2. Is Azure DevOps the same website as the Azure Portal?
3. Where does the todo app run today — laptop or Azure?

## Stop / money

Browsing the Portal is free. Creating resources can cost money. Create nothing in this lesson.
```

Create `docs/course/02-subscription-and-account.md`:

```markdown
# 02 — Subscription and account

## In one sentence

A subscription is the billing box that owns your Azure resources; free credits and free services live inside rules you must respect.

## Words first

- **Account** — your Microsoft login (the person).
- **Subscription** — the billing boundary. Resources belong to a subscription. If the subscription is closed, the resources go away.
- **Free trial / free credits** — temporary money Azure may give new users. It still counts as “spending,” just from a gift balance. When credits end, paid resources can start real charges if you leave them on.
- **Always Free / free tier services** — a small list of services with free limits. Not everything is free. Not every region offers the same free options.
- **Resource** — one thing you create (a web app, a plan, a group).

## Picture in words

Your account is you. Your subscription is a wallet labeled “Azure.” Free credits are gift cards in that wallet. Free tier is a coupon that only works on certain items.

## Do it

1. In Azure Portal, search for **Subscriptions**.
2. Open your subscription. Note its **name** (you will need it later). Do not paste the subscription ID into this git repo.
3. Find **Cost Management + Billing** or the free trial banner if you have one. Read how many days or credits remain.
4. Decide your rule for this course: **only free tier or free credits**, and delete practice resources when a lesson says to.

## Check yourself

1. What is a subscription in one sentence?
2. If free credits hit zero and a paid web app is still running, can you get a surprise bill?
3. Should you commit your subscription ID to git? (No.)

## Stop / money

- Prefer services marked free / F1 when the lesson allows.
- If a screen offers a paid plan by default, stop and read the lesson before you click.
- Never leave a paid resource running “for later” without a calendar reminder to delete it.
```

Create `docs/course/03-resource-group-and-region.md`:

```markdown
# 03 — Resource group and region

## In one sentence

A resource group is a folder for related Azure resources; a region is the geographic place those resources live.

## Words first

- **Resource group** — a named folder that holds resources you want to manage together. Deleting the group can delete everything inside it.
- **Region** — a Microsoft data center area (for example `East US`, `West Europe`). Pick one and stay consistent for this course.
- **Name** — every resource needs a name. Some names must be globally unique (like a web app URL name).

## Picture in words

If Azure is a warehouse, a region is which city the warehouse is in, and a resource group is one labeled shelf for “todo app practice.”

## Do it

1. In Portal, search **Resource groups**.
2. Click **Create**.
3. Pick your subscription.
4. Name the group something practice-like, for example `rg-todo-learn` (you may use your own prefix).
5. Pick a region close to you. Remember it.
6. Click **Review + create**, then **Create**.
7. Open the empty group and confirm you see it. You will put the web app in here in the next lesson.

## Check yourself

1. What happens to resources if you delete their resource group?
2. Why pick one region and stick to it for this course?
3. Say the name of the resource group you created.

## Stop / money

An empty resource group usually costs nothing. The billable parts come when you put plans and apps inside. Still delete practice groups when lesson 08 says so.
```

- [ ] **Step 5: Verify files and required headings**

Run from repo root:

```bash
test -f docs/course/00-start-here.md && test -f docs/course/01-what-azure-is.md && test -f docs/course/02-subscription-and-account.md && test -f docs/course/03-resource-group-and-region.md && echo OK_FILES
rg -n "^## (In one sentence|Words first|Picture in words|Do it|Check yourself|Stop / money)$" docs/course/00-start-here.md docs/course/01-what-azure-is.md docs/course/02-subscription-and-account.md docs/course/03-resource-group-and-region.md | wc -l
```

Expected: `OK_FILES` and line count `24` (6 headings × 4 files).

- [ ] **Step 6: Commit**

```bash
git add .gitignore README.md docs/course/00-start-here.md docs/course/01-what-azure-is.md docs/course/02-subscription-and-account.md docs/course/03-resource-group-and-region.md
git commit -m "$(cat <<'EOF'
Add course front door and Azure basics lessons 00-03.

EOF
)"
```

---

### Task 2: Portal App Service through pipeline deploy and cleanup (lessons 04–08)

**Files:**
- Create: `docs/course/04-app-service-portal.md`
- Create: `docs/course/05-azure-devops-and-git.md`
- Create: `docs/course/06-pipeline-ci-only.md`
- Create: `docs/course/07-deploy-from-pipeline.md`
- Create: `docs/course/08-cleanup-portal.md`

**Interfaces:**
- Consumes: resource group from lesson 03; `azure-pipelines.yml` parameters `deployToAzure`, `azureServiceConnection`, `webAppName`; solution file `TodoApp.slnx`; runtime `DOTNETCORE|10.0`.
- Produces: learner can create a free-tier-aware App Service, wire DevOps, run CI with deploy off, optionally deploy, then delete portal resources.

- [ ] **Step 1: Write lesson 04**

Create `docs/course/04-app-service-portal.md`:

```markdown
# 04 — App Service in the Portal

## In one sentence

App Service is the Azure host that can run your published todo website.

## Words first

- **App Service** — Azure’s managed web host. You give it your app files; Azure keeps a website URL running.
- **App Service plan** — the “size of the machine” (CPU/memory) and pricing tier for one or more web apps.
- **F1 (Free)** — a free SKU when available. Limits are small. On **Linux**, Free F1 is often **not** offered. That is normal; do not panic.
- **Publish: Code** — you deploy code (our zip), not a custom container.
- **Runtime stack** — language platform. This app needs **.NET 10** on Linux to match `azure-pipelines.yml` (`DOTNETCORE|10.0`).

## Picture in words

The todo app is a suitcase of files. App Service is the hotel room. The App Service plan is how big the room is and whether the night is free.

## Do it

1. Portal → **Create a resource** → **Web App**.
2. Subscription: yours. Resource group: the one from lesson 03.
3. Name: something unique, for example `todo-learn-<yourname>`. Write the name down. This is `webAppName` later.
4. Publish: **Code**. Runtime stack: **.NET 10**. Operating system: **Linux**. Region: same as the resource group.
5. Pricing plan:
   - If the Portal offers a **Free** Linux option that still allows .NET 10, choose it.
   - If Free is missing or blocked for Linux/.NET 10, **stop**. Read **Stop / money**. Do not quietly accept a large paid plan.
6. Review + create → Create. Wait until it finishes.
7. Open the resource → **Browse** or the default domain. You may see a placeholder page until the pipeline deploys. That is OK.

## Check yourself

1. What is the difference between App Service and App Service plan?
2. What exact web app name did you create?
3. Why must the runtime match .NET 10 for this repo?

## Stop / money

- **Best:** Free SKU if Azure offers it for your OS/runtime.
- **If Free cannot run this app:** you have two course-legal choices:
  1. **Skip live hosting for now.** Continue lessons 05–06 (CI only). You can still finish explain+do for pipelines.
  2. **Use free trial credits** on the **cheapest** plan that supports Linux + .NET 10 (often Basic B1). Set a same-day reminder to delete it in lesson 08.
- Do not choose Premium “for learning.”
- Do not type real subscription IDs into git.
```

- [ ] **Step 2: Write lesson 05**

Create `docs/course/05-azure-devops-and-git.md`:

```markdown
# 05 — Azure DevOps and git

## In one sentence

Azure DevOps holds your git repo and the pipeline that reads `azure-pipelines.yml`.

## Words first

- **Azure DevOps organization** — your top-level DevOps home at `dev.azure.com`.
- **Project** — a container for a repo, pipelines, and boards.
- **Repo** — git storage for this todo app.
- **Pipeline** — automated run of build/test/deploy steps defined in YAML.
- **Service connection** — a saved login from DevOps into your Azure subscription so Deploy can create changes without passwords in YAML.

## Picture in words

Git is the history book of your code. Azure DevOps is the library that stores the book and the robot that follows the recipe in `azure-pipelines.yml`.

## Do it

1. Open [https://dev.azure.com](https://dev.azure.com) and create a project (private is fine), for example `todo-learn`.
2. Push or import this repository into that project. Keep branch `feature/todo-app` or push `main` — either works with the YAML triggers.
3. Confirm you can see `azure-pipelines.yml` at the repo root in the DevOps file browser.
4. Project settings → **Service connections** → New → **Azure Resource Manager** → follow the wizard for your subscription. Name it something you will remember, for example `Azure-Service-Connection`. Grant access to the resource group you use for learning.
5. Do **not** paste client secrets into YAML or into lesson notes in git.

## Check yourself

1. Where does the pipeline YAML live in this repo?
2. What is a service connection for?
3. Say the exact service connection name you created.

## Stop / money

Creating a DevOps project and a service connection does not deploy a website by itself. No App Service charges happen until something deploys or a paid plan exists in Azure.
```

- [ ] **Step 3: Write lesson 06**

Create `docs/course/06-pipeline-ci-only.md`:

```markdown
# 06 — Pipeline CI only (build, test, artifact)

## In one sentence

CI means a clean machine builds and tests your commit and saves a zip — without deploying.

## Words first

- **CI (Continuous Integration)** — every push/PR gets built and tested automatically.
- **Agent / pool** — the throwaway virtual machine that runs the steps (`ubuntu-latest` in our YAML).
- **Stage** — a chapter of the pipeline. Ours has `CI` and `Deploy`.
- **Job** — a fresh machine inside a stage.
- **Step** — one command or task on that machine.
- **Artifact** — saved output (our `todo-app.zip`) other jobs can download.
- **Parameter** — a value you set when you click Run. `deployToAzure` defaults to **false**.

## Picture in words

CI is a dress rehearsal. The robot proves the costume fits (build + tests) and packs a suitcase (artifact). It does not leave for the hotel until you say so.

## Do it

1. Open `azure-pipelines.yml` in the repo and read it top to bottom once. Match these words: `trigger`, `parameters`, `pool`, `stages`, `CI`, `Deploy`.
2. In Azure DevOps: **Pipelines** → **New pipeline** → your repo → **Existing Azure Pipelines YAML file** → `/azure-pipelines.yml`.
3. Run the pipeline. Leave **Deploy to Azure App Service** unchecked / `deployToAzure` = false.
4. Wait for green CI. Open the run:
   - Confirm restore, build, test steps.
   - Open **Tests** if results published.
   - Download artifact `todo-app` and confirm `TodoApp.dll` is inside the zip.
5. Confirm the **Deploy** stage is **skipped** (not failed). Skipped is success for this lesson.

## Check yourself

1. What does CI stand for, and what does it do here?
2. Why is Deploy skipped when `deployToAzure` is false?
3. What file is inside the artifact that Azure will eventually run?

## Stop / money

CI on Microsoft-hosted agents for private projects has free minutes limits, but this lesson does not create paid App Service charges by itself. Keep `deployToAzure` false until lesson 07.
```

- [ ] **Step 4: Write lesson 07**

Create `docs/course/07-deploy-from-pipeline.md`:

```markdown
# 07 — Deploy from the pipeline

## In one sentence

Deploy downloads the CI zip and pushes it to your App Service when you opt in.

## Words first

- **Deploy stage** — runs only if CI succeeded **and** `deployToAzure` is true.
- **Environment** — DevOps gate named `todo-production` in our YAML. First use may ask you to permit it.
- **AzureWebApp task** — the step that uploads the zip to App Service.
- **Startup command** — `dotnet TodoApp.dll` tells Linux App Service how to start this app.

## Picture in words

CI packed the suitcase. Deploy is the taxi that carries the suitcase to the hotel room (App Service) and unpacks it.

## Do it

1. Only continue if lesson 04 created an App Service you still have. If you chose CI-only because Free was unavailable, skip the live deploy steps and still answer the Check yourself questions about what Deploy *would* do.
2. Run pipeline again. Set:
   - `deployToAzure` = true
   - `azureServiceConnection` = the exact service connection name from lesson 05
   - `webAppName` = the exact App Service name from lesson 04
3. Approve the `todo-production` environment if DevOps asks.
4. When Deploy is green, open `https://<webAppName>.azurewebsites.net` and try the todo UI.
5. Open `https://<webAppName>.azurewebsites.net/health` — expect `ok`.

## Check yourself

1. Name both conditions required for Deploy to run.
2. Where do secrets for Azure login live — YAML or service connection?
3. What URL path proves the app is up?

## Stop / money

Deploying to a Free plan stays in free limits (with quotas). Deploying to a credit-funded Basic plan spends credits while the plan exists. Either way, go to lesson 08 soon and delete practice resources the same day if you are using credits.
```

- [ ] **Step 5: Write lesson 08**

Create `docs/course/08-cleanup-portal.md`:

```markdown
# 08 — Clean up Portal resources

## In one sentence

Delete the practice resource group so leftover apps cannot surprise-bill you after free credits end.

## Words first

- **Delete resource group** — removes the group and the resources inside it (web app, plan, etc.).
- **Orphaned resource** — something left running after you stop learning for the day.

## Picture in words

You checked out of the hotel. Lesson 08 turns in the key. Terraform later rebuilds a new room from a blueprint.

## Do it

1. Portal → Resource groups → open your practice group.
2. Confirm it contains the learning web app / plan.
3. **Delete resource group**. Type the name to confirm.
4. Wait until deletion completes.
5. Refresh **Subscriptions** / cost views tomorrow if you use credits — confirm nothing practice-related remains.

## Check yourself

1. Why delete the whole group instead of only the web app?
2. Did you delete your practice group?
3. After cleanup, can the old website URL still serve your todo app? (It should not.)

## Stop / money

This lesson saves money. Do it before you walk away from the computer if you created any non-free plan.
```

- [ ] **Step 6: Verify headings**

```bash
for f in 04 05 06 07 08; do test -f docs/course/${f}-*.md || test -f docs/course/0${f}-*.md; done
ls docs/course/04-app-service-portal.md docs/course/05-azure-devops-and-git.md docs/course/06-pipeline-ci-only.md docs/course/07-deploy-from-pipeline.md docs/course/08-cleanup-portal.md
rg -n "^## (In one sentence|Words first|Picture in words|Do it|Check yourself|Stop / money)$" docs/course/04-app-service-portal.md docs/course/05-azure-devops-and-git.md docs/course/06-pipeline-ci-only.md docs/course/07-deploy-from-pipeline.md docs/course/08-cleanup-portal.md | wc -l
```

Expected: all five files listed; heading count `30`.

- [ ] **Step 7: Commit**

```bash
git add docs/course/04-app-service-portal.md docs/course/05-azure-devops-and-git.md docs/course/06-pipeline-ci-only.md docs/course/07-deploy-from-pipeline.md docs/course/08-cleanup-portal.md
git commit -m "$(cat <<'EOF'
Add portal, DevOps, pipeline, and cleanup lessons 04-08.

EOF
)"
```

---

### Task 3: Terraform `infra/` and lessons 09–10

**Files:**
- Create: `infra/providers.tf`
- Create: `infra/variables.tf`
- Create: `infra/main.tf`
- Create: `infra/outputs.tf`
- Create: `infra/terraform.tfvars.example`
- Create: `docs/course/09-terraform-basics.md`
- Create: `docs/course/10-terraform-this-app.md`

**Interfaces:**
- Consumes: lesson 08 cleanup done (no name clash with old portal resources); Azure CLI or Portal login for Terraform auth as documented.
- Produces: `terraform plan` / `apply` can create resource group + Linux App Service; outputs print names/URL for pipeline parameters; local state only.

- [ ] **Step 1: Write Terraform files**

`infra/providers.tf`:

```hcl
terraform {
  required_version = ">= 1.5.0"

  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
}

# Authenticates using Azure CLI (`az login`) or environment variables.
# Do not put secrets in this repo.
provider "azurerm" {
  features {}
}
```

`infra/variables.tf`:

```hcl
variable "resource_group_name" {
  type        = string
  description = "Name of the resource group to create."
  default     = "rg-todo-learn-tf"
}

variable "location" {
  type        = string
  description = "Azure region, for example eastus or westeurope."
  default     = "eastus"
}

variable "app_service_plan_name" {
  type        = string
  description = "Name of the App Service plan."
  default     = "plan-todo-learn-tf"
}

variable "web_app_name" {
  type        = string
  description = "Globally unique Web App name (becomes *.azurewebsites.net)."
}

variable "sku_name" {
  type        = string
  description = "App Service SKU. F1 is free when Azure allows it. On Linux, F1 often fails — read lesson 10 Stop/money before using B1 with free credits."
  default     = "F1"
}
```

`infra/main.tf`:

```hcl
resource "azurerm_resource_group" "todo" {
  name     = var.resource_group_name
  location = var.location
}

resource "azurerm_service_plan" "todo" {
  name                = var.app_service_plan_name
  resource_group_name = azurerm_resource_group.todo.name
  location            = azurerm_resource_group.todo.location
  os_type             = "Linux"
  sku_name            = var.sku_name
}

resource "azurerm_linux_web_app" "todo" {
  name                = var.web_app_name
  resource_group_name = azurerm_resource_group.todo.name
  location            = azurerm_service_plan.todo.location
  service_plan_id     = azurerm_service_plan.todo.id

  site_config {
    application_stack {
      dotnet_version = "10.0"
    }
    app_command_line = "dotnet TodoApp.dll"
  }
}
```

`infra/outputs.tf`:

```hcl
output "resource_group_name" {
  value = azurerm_resource_group.todo.name
}

output "web_app_name" {
  value = azurerm_linux_web_app.todo.name
}

output "web_app_url" {
  value = "https://${azurerm_linux_web_app.todo.default_hostname}"
}
```

`infra/terraform.tfvars.example`:

```hcl
# Copy to terraform.tfvars (gitignored) and edit.
# web_app_name must be globally unique.

resource_group_name    = "rg-todo-learn-tf"
location               = "eastus"
app_service_plan_name  = "plan-todo-learn-tf"
web_app_name           = "todo-learn-tf-YOURNAME"
sku_name               = "F1"
```

- [ ] **Step 2: Write lesson 09**

Create `docs/course/09-terraform-basics.md`:

```markdown
# 09 — Terraform basics

## In one sentence

Terraform is code that describes Azure resources so you can create and destroy them repeatably.

## Words first

- **Infrastructure as Code (IaC)** — the cloud setup is written in files, not only clicked.
- **Terraform** — a popular IaC tool. You write `.tf` files, then run commands.
- **Provider** — a plugin that knows one cloud API. We use the `azurerm` provider for Azure.
- **Plan** — a preview of what Terraform would change.
- **Apply** — make the planned changes for real.
- **State file** — Terraform’s memory of what it created (`terraform.tfstate`). For this course it stays on your laptop (local state).
- **Destroy** — remove the resources Terraform manages.

## Picture in words

Portal clicking is building with LEGO by hand. Terraform is a written instruction sheet. The state file is the photo of the finished model so Terraform knows what already exists.

## Do it

1. Install Terraform from HashiCorp’s install page (or `brew install terraform` if you use Homebrew and it works on your machine).
2. In a terminal: `terraform version` — confirm it prints a version ≥ 1.5.
3. Install Azure CLI and run `az login`. Pick the subscription you use for learning.
4. Open the `infra/` folder in this repo and read `providers.tf` and `main.tf` without applying yet.
5. Say out loud: plan previews, apply changes, state remembers.

## Check yourself

1. What problem does IaC solve compared to only using the Portal?
2. What is local state in this course?
3. Should `terraform.tfstate` be committed to git? (No — it is gitignored.)

## Stop / money

Installing Terraform is free. `terraform apply` creates real Azure resources and can spend free credits or leave billable plans running. Do not apply until lesson 10, and destroy when you finish practice.
```

- [ ] **Step 3: Write lesson 10**

Create `docs/course/10-terraform-this-app.md`:

```markdown
# 10 — Terraform for this todo app

## In one sentence

Use the `infra/` files to recreate a resource group and Linux App Service after you deleted the Portal ones.

## Words first

- **Variable** — an input (name, region, SKU) so you do not hard-code your unique web app name into shared files.
- **Output** — values Terraform prints after apply (URL, names) for you to copy into the pipeline.
- **SKU F1 vs B1** — F1 aims at free. On Linux, Azure often rejects F1. B1 usually works but can spend free credits — only with eyes open.

## Picture in words

Lesson 08 cleared the shelf. Lesson 10 rebuilds the shelf from the blueprint in `infra/`, then you can point the pipeline Deploy parameters at the new web app name.

## Do it

1. Confirm lesson 08 deleted the old Portal resource group (avoid name clashes).
2. `cd infra`
3. Copy `terraform.tfvars.example` to `terraform.tfvars` and set a unique `web_app_name`.
4. Leave `sku_name = "F1"` first.
5. Run:
   - `terraform init`
   - `terraform plan`
   - `terraform apply` (type `yes` only if the plan matches what you expect)
6. If apply fails because F1 is not allowed on Linux:
   - Read **Stop / money**.
   - Either stop (course still counts if you understood the plan), **or** set `sku_name = "B1"` in `terraform.tfvars` only while using free credits, apply again, then destroy the same day.
7. Copy outputs: `web_app_name` and URL.
8. Optional: run the pipeline with `deployToAzure=true` and the new names (lessons 05–07 skills).
9. When finished practicing: `terraform destroy`.

## Check yourself

1. Which file holds your personal web app name locally?
2. What command previews changes without making them?
3. What command removes the Terraform-managed resources?

## Stop / money

- Prefer F1. If Azure rejects it, do not keep retrying random expensive SKUs.
- B1 + free credits = temporary learning only → `terraform destroy` before you stop for the day.
- Never commit `terraform.tfvars` or `*.tfstate`.
```

- [ ] **Step 4: Validate Terraform formatting and init (no apply required)**

```bash
cd infra
terraform fmt -check || terraform fmt
terraform init -backend=false
terraform validate
```

Expected: `Success` / valid configuration. If `terraform` is not installed on the agent machine, install it or run validate where Terraform exists; do not skip writing the files.

- [ ] **Step 5: Commit**

```bash
git add infra/providers.tf infra/variables.tf infra/main.tf infra/outputs.tf infra/terraform.tfvars.example docs/course/09-terraform-basics.md docs/course/10-terraform-this-app.md
git commit -m "$(cat <<'EOF'
Add beginner Terraform stack and lessons 09-10.

EOF
)"
```

Do not add `terraform.tfvars`, `.terraform/`, or state files.

---

### Task 4: Final checklist, peek lesson, and old-doc redirect

**Files:**
- Create: `docs/course/11-what-you-know-now.md`
- Create: `docs/course/12-peek-whats-next.md`
- Modify: `docs/learn-azure-pipelines.md`

**Interfaces:**
- Consumes: full lesson path 00–10 and peek topics from the design spec.
- Produces: learner-facing completion checklist; vocabulary-only peek; old pipeline doc redirects into the course.

- [ ] **Step 1: Write lesson 11**

Create `docs/course/11-what-you-know-now.md`:

```markdown
# 11 — What you know now

## In one sentence

This is your explain + do checklist for the main course path.

## Words first

- **Done for this course** — you can explain the words below and you have practiced the steps (or honestly used the CI-only free path when hosting was blocked).

## Picture in words

You walked from “what is Azure?” to “a robot built my zip” to “code can rebuild the hotel room.”

## Do it

### Explain (say each out loud)

1. Subscription  
2. Resource group  
3. Region  
4. App Service and App Service plan  
5. Azure DevOps vs Azure Portal  
6. Pipeline, stage, job, step  
7. Artifact  
8. Service connection  
9. Terraform, provider, plan, apply, state  

### Do (tick what you actually did)

1. Ran the todo app locally  
2. Created a resource group  
3. Attempted free-tier-aware App Service creation  
4. Connected a repo and pipeline in Azure DevOps  
5. Ran CI with deploy off and downloaded the artifact  
6. (Optional) Deployed once  
7. Deleted Portal practice resources  
8. Ran `terraform plan` (and apply/destroy if your free path allowed)  

## Check yourself

1. Which items above can you explain without looking?
2. Which steps did you skip, and why (free-tier block is a valid reason)?
3. Are any practice resources still running right now?

## Stop / money

If anything practice-related still exists in Azure, delete it or `terraform destroy` before you close the laptop.
```

- [ ] **Step 2: Write lesson 12 peek**

Create `docs/course/12-peek-whats-next.md`:

```markdown
# 12 — Peek: what’s next (vocabulary only)

This lesson is a **tour base**, not a lab. You will not create Azure SQL, Key Vault, modules, or GitHub Actions here. A later todo-app course can practice them for real.

## Azure SQL

**What it is:** a managed SQL database in Azure.

**Why a todo app might need it later:** this app stores todos in a SQLite file on the web server disk. That file can disappear when the app restarts or scales. Azure SQL keeps data in a real database service.

**Word to remember:** connection string — the address + login the app uses to reach the database (store it as a secret, not in git).

## Key Vault

**What it is:** a locked box in Azure for secrets (passwords, connection strings, certificates).

**Why a todo app might need it later:** so Deploy and the running app can read secrets without pasting them into `azure-pipelines.yml` or source code.

**Word to remember:** secret — a value that must not appear in public docs or commits.

## Terraform modules and workspaces

**Module:** a reusable folder of Terraform files (like a function for infrastructure).

**Workspace:** a way to keep separate state for environments (for example dev vs prod) without copying all files.

**Why later:** when one `main.tf` is not enough and you want the same design twice without messy copy-paste.

## GitHub Actions

**What it is:** GitHub’s built-in automation for build/test/deploy (YAML workflows).

**How it relates to this course:** same idea as Azure Pipelines — a robot reads YAML and runs steps. Different website, similar mental model (trigger → jobs → steps → artifacts → deploy).

## What to do now

1. Re-read any weak lesson from 00–11.  
2. Keep practice resources destroyed.  
3. When you start the next todo-app course, come back to these four words and expect hands-on labs.
```

- [ ] **Step 3: Replace `docs/learn-azure-pipelines.md` with a pointer**

Replace the file contents with:

```markdown
# Learn Azure Pipelines (moved)

The beginner course now lives under `docs/course/`.

Start here: [course/00-start-here.md](course/00-start-here.md)

Pipeline-focused lessons:

- [06 — Pipeline CI only](course/06-pipeline-ci-only.md)
- [07 — Deploy from the pipeline](course/07-deploy-from-pipeline.md)

The YAML file is still at the repo root: [`azure-pipelines.yml`](../azure-pipelines.yml).
```

- [ ] **Step 4: Final verification**

```bash
ls docs/course | sort
test -f infra/main.tf && test -f infra/terraform.tfvars.example
rg -n "docs/course/00-start-here" README.md
rg -n "course/00-start-here" docs/learn-azure-pipelines.md
rg -n "Azure SQL|Key Vault|modules|GitHub Actions" docs/course/12-peek-whats-next.md
# ensure no leftover {major} or TBD in new course docs
rg -n "TBD|TODO|{major}" docs/course infra || echo "CLEAN"
```

Expected: lessons `00`–`12` present; README and redirect link correctly; peek mentions all four topics; `CLEAN`.

- [ ] **Step 5: Commit**

```bash
git add docs/course/11-what-you-know-now.md docs/course/12-peek-whats-next.md docs/learn-azure-pipelines.md
git commit -m "$(cat <<'EOF'
Add final checklist, peek lesson, and pipeline doc redirect.

EOF
)"
```

---

## Spec coverage self-check (author)

| Spec item | Task |
|-----------|------|
| Lessons 00–12 | Tasks 1–4 |
| Lesson template headings | Tasks 1–2 (00–11); 12 special peek format |
| README front door | Task 1 |
| `learn-azure-pipelines.md` pointer | Task 4 |
| `infra/` Terraform + local state ignore | Tasks 1 + 3 |
| Free-tier honesty / F1 vs credits | Lessons 04, 07, 08, 10 |
| Peek SQL, Key Vault, modules/workspaces, Actions | Task 4 lesson 12 |
| No app/pipeline behavior rewrite | Global constraints |
