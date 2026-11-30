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
