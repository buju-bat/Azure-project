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
