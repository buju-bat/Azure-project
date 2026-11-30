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
