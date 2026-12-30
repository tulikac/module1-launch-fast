# Module 1 – Launch Fast with Azure App Service

Demo code for **Module 1** of *Modernize with Confidence: Azure App Service* (persona: Lydia, developer,
~8:50). Caldova Specialty Direct (a fictional company) launches a **Partner Ordering Portal** (.NET code on Linux) and an
agency-built **Product Catalogue** (container from Azure Container Registry), with no servers to manage.

> All company, product and medicine names are fictional. Data is held in memory; there is no database.

## What's in this folder

| Path | Purpose |
|---|---|
| [portal/](portal/) | `Caldova.PartnerPortal` – ASP.NET Core .NET 10 Razor Pages app, deployed **as code** (scenes 1.1–1.3, 1.5–1.8) |
| [catalog/](catalog/) | `Caldova.Catalog` – .NET 10 minimal API + static page with a [Dockerfile](catalog/Dockerfile), deployed **as a container** (scene 1.4) |
| [demo-changes/](demo-changes/) | Ready-made code changes made "live" during the demo: `1.3-delivery-date`, `1.5-reorder-button` |
| [infra/](infra/) | Bicep: resource group, P0V3 Linux plan, ACR, portal app + `staging` slot, container-based catalogue app (see [Deploy to Azure](#deploy-to-azure)) |
| [scripts/](scripts/) | Helper scripts: deploy to Azure, apply a demo change, `az webapp up`, ZIP deploy, push catalogue image to ACR, generate load |
| [reference/](reference/) | Reference GitHub Actions workflow (Deployment Center normally generates this) |
| `Caldova.Module1.slnx`, `global.json` | Local solution covering both apps, pinned to the .NET 10 SDK |

## How the apps help tell the story

- **Footer on every portal page**: environment label, version, **build commit** and **instance id**, which show on screen
  which deployment, slot and instance served the page.
- **Staging banner**: a striped "STAGING SLOT" bar appears when `PORTAL_ENVIRONMENT_LABEL` contains `staging`.
- **`X-Caldova-Instance` response header**: used by [generate-load.ps1](scripts/generate-load.ps1) to show requests
  spread across instances.
- **Catalogue page in the portal** calls the catalogue container (`CATALOG_URL`) and shows its version and container id.
  Catalogue images **v2.x and later add two "New" products**, so a pushed image is visible immediately.
- **Scale-out safe**: orders live in memory per instance, so the order confirmation is also passed through a TempData
  cookie and renders correctly even if the redirect lands on another instance.
- **Health endpoint** `/healthz` on both apps (use it for App Service health check).

## App settings

| App | Setting | Value | Notes |
|---|---|---|---|
| Portal | `CATALOG_URL` | `https://<catalog-app>.azurewebsites.net` | Without it, the Catalogue page shows a "not connected" message |
| Portal | `PORTAL_ENVIRONMENT_LABEL` | `Production` / `Staging` | Mark as **deployment slot setting** so it stays with the slot on swap |
| Portal | `APP_COMMIT_SHA` | optional | Overrides the commit shown in the footer (normally taken from the build) |
| Catalogue | `WEBSITES_PORT` | `8080` | The container listens on 8080 |

## Run locally

Requires the .NET 10 SDK.

```powershell
# Terminal 1 – catalogue (http://localhost:5093)
dotnet run --project catalog

# Terminal 2 – portal (http://localhost:5192), already wired to the local catalogue
dotnet run --project portal
```

Container build of the catalogue (needs Docker running):

```powershell
docker build --build-arg CATALOG_VERSION=1.0.0 -t caldova-catalog:1.0.0 catalog
docker run --rm -p 8080:8080 caldova-catalog:1.0.0
```

## Deploy to Azure

[infra/main.bicep](infra/main.bicep) (subscription scope) creates, in **West US 3** by default:

| Resource | Name pattern | Notes |
|---|---|---|
| Resource group | `rg-caldova-module1` | |
| App Service plan | `asp-caldova-<suffix>` | Linux, **P0V3**, 1 instance |
| Container registry | `acrcaldova<suffix>` | Basic, admin user disabled |
| Portal web app | `app-caldova-portal-<suffix>` | Code, `DOTNETCORE\|10.0`, `CATALOG_URL` set, `PORTAL_ENVIRONMENT_LABEL` as a slot setting |
| Portal `staging` slot | `app-caldova-portal-<suffix>-staging` | Same config, labelled `Staging` |
| Catalogue web app | `app-caldova-catalog-<suffix>` | **Container** `acr…/caldova-catalog:latest`, pulled with system-assigned managed identity (AcrPull), `WEBSITES_PORT=8080` |

All apps use HTTPS Only, TLS 1.2 minimum, FTPS disabled, Always On, and a `/healthz` health check. `<suffix>` is a
stable hash of the subscription and resource group, so redeploying updates the same resources.

```powershell
# Infrastructure + catalogue image v1.0.0 (portal left empty for the live VS Code deploy in scene 1.2)
.\scripts\deploy-azure.ps1

# Same, plus ZIP-deploy the portal to production and staging (pre-built fallback environment)
.\scripts\deploy-azure.ps1 -DeployPortalCode
```

Defaults are **Demo Three Subscription** and `westus3`; change values in [main.bicepparam](infra/main.bicepparam).
You need Owner (or Contributor + User Access Administrator) on the subscription, because the template creates the
AcrPull role assignment. To preview without changing anything:

```powershell
az deployment sub what-if --subscription "Demo Three Subscription" --location westus3 `
    --template-file infra/main.bicep --parameters infra/main.bicepparam
```

Continuous deployment from ACR is **not** enabled by the template, so it can be switched on live in scene 1.4
(catalogue app → Deployment Center → Continuous deployment **On**).

## Before recording

1. **Create a GitHub repo for the portal** whose root is the [portal/](portal/) folder (Deployment Center's generated
   workflow builds from the repo root):
   ```powershell
   Copy-Item portal C:\src\caldova-partner-portal -Recurse -Exclude bin,obj
   cd C:\src\caldova-partner-portal; git init -b main; git add .; git commit -m "Partner Ordering Portal"
   gh repo create caldova-partner-portal --private --source . --push
   ```
2. **Create an Azure Container Registry** and push catalogue **v1.0.0**:
   `.\scripts\push-catalog-image.ps1 -RegistryName <acr> -Version 1.0.0`
3. Open the **portal folder** in VS Code (not this module folder) so the preconfigured
   [deploy task](portal/.vscode/settings.json) is used, and sign in to the Azure App Service extension.
4. Have the PowerShell 7 terminal ready in this module folder for the scripts.

## Scene runbook

| Scene | Steps | Supporting asset |
|---|---|---|
| **1.1** Create the web app | Portal → Create Web App → Publish **Code**, Runtime **.NET 10 (LTS)**, OS **Linux** (point at Windows), region `westus3`, **Premium v3 (P0V3)** plan → open default HTTPS domain | – |
| **1.2** Deploy from VS Code | Right-click the portal project → **Deploy to Web App** → pick the app → open site (Products, Place an order). CLI alternative: `.\scripts\deploy-webapp-up.ps1 -AppName <app> -ResourceGroup <rg>` | [portal/](portal/), [deploy-webapp-up.ps1](scripts/deploy-webapp-up.ps1) |
| **1.3** GitHub Actions | Deployment Center → Source **GitHub** → repo/branch `main` → save (workflow committed). Then `.\scripts\apply-demo-change.ps1 -Change 1.3-delivery-date -PortalPath <repo>`, commit, push → workflow runs → **Requested delivery date** field live; footer shows the new commit. ZIP alternative: `.\scripts\zip-deploy.ps1 -AppName <app> -ResourceGroup <rg>` | [1.3-delivery-date](demo-changes/1.3-delivery-date/), [zip-deploy.ps1](scripts/zip-deploy.ps1) |
| **1.4** Container app | Create Web App → Publish **Container** → Image source **Azure Container Registry** → `caldova-catalog:latest`. Set `WEBSITES_PORT=8080`. Deployment Center → **Continuous deployment On**. Set portal `CATALOG_URL`. Push v2: `.\scripts\push-catalog-image.ps1 -RegistryName <acr> -Version 2.0.0` → portal Catalogue page shows **v2.0.0** with two **New** products | [catalog/](catalog/), [push-catalog-image.ps1](scripts/push-catalog-image.ps1) |
| **1.5** Staging slot | Add slot `staging` (clone production settings). Set `PORTAL_ENVIRONMENT_LABEL` as a slot setting (`Production` / `Staging`). Point the workflow at the slot (Deployment Center on the slot, or `slot-name: staging`). Apply `1.5-reorder-button`, push → **Reorder** button on *My orders* at the staging URL (striped banner) → **Swap** → live in production; swap again to roll back | [1.5-reorder-button](demo-changes/1.5-reorder-button/) |
| **1.6** Custom domain + TLS | Custom domains → add `orders.<your-domain>` (TXT + CNAME validation) → Certificates → **App Service managed certificate** → bind → **HTTPS Only** On, minimum TLS 1.2. *No demo domain is available yet; use a domain you control or show the screens only.* | – |
| **1.7** Scale up / out | Plan → **Scale up** to a larger Premium v3 size → **Scale out** Manual, 3 instances → `.\scripts\generate-load.ps1 -Url https://<app>.azurewebsites.net -Requests 300 -Concurrency 20` shows requests spread across 3 instance ids (refreshing the browser also changes the footer instance id when session affinity is off) | [generate-load.ps1](scripts/generate-load.ps1) |
| **1.8** Wrap-up | Resource group view (portal app, catalogue app, plan, registry) → place an order → confirmation → Deployment Center logs | – |

## Resetting between runs

- Revert the portal repo to the base commit (before the delivery date and reorder changes) and push, or redeploy
  the base [portal/](portal/) with ZIP deploy.
- Re-push catalogue `1.0.0` to `latest` to show the v1 → v2 update again.
- Restarting the portal clears in-memory orders (the three seed orders are recreated).
