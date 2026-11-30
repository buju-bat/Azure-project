# 12 — Peek: what’s next (vocabulary only)

This lesson is a **touch base**, not a lab. You will not create Azure SQL, Key Vault, modules, or GitHub Actions here. A later todo-app course can practice them for real.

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
