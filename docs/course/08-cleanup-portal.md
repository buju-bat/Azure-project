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
