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
