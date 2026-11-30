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
