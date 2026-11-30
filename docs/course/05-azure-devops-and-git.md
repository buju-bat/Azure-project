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
