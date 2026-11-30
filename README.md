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
