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
