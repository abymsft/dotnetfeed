# Manual Publishing Steps to Azure Artifacts

> **⚠️ IMPORTANT: For Developers with Azure DevOps Access**  
> You do NOT need Personal Access Tokens (PAT)!  
> Use the **Azure Artifacts Credential Provider** which automatically uses your Azure DevOps login.

---

## 🚀 Quick Reference (TL;DR)

For developers who already have the credential provider installed:

```powershell
# 1. Build the package
dotnet pack src/ExceptionHandling/ExceptionHandling.csproj -c Release -o ./nupkgs

# 2. Publish (uses your Azure DevOps login automatically)
dotnet nuget push `
  "nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg" `
  --source "orgexceptionhandling" `
  --api-key az

# 3. Verify
# Visit: https://dev.azure.com/kmanzoor/hello-world/_artifacts/feed/orgexceptionhandling
```

**First time?** Follow the detailed steps below ⬇️

---

## ✅ Primary Method: Using Developer Permissions (Recommended)

### Prerequisites
- ✅ You have an Azure DevOps account
- ✅ You have access to the organization: `kmanzoor`
- ✅ You have access to the project: `hello-world`
- ✅ You have **Contributor** or higher permissions on the feed: `orgexceptionhandling`

### Why This Method?
- ✅ **More Secure** - Uses your existing Azure DevOps authentication
- ✅ **Easier** - No token management required
- ✅ **No Expiration** - Works as long as you have Azure DevOps access
- ✅ **Automatic** - Credentials handled seamlessly in the background

---

## Step-by-Step Publishing (Using Your Permissions)

### Step 1: Install Azure Artifacts Credential Provider (One-Time Setup)

Open PowerShell and run:
```powershell
iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"
```

**What this does:**
- Installs a NuGet plugin that automatically authenticates using your Azure DevOps credentials
- Stores credentials securely in Windows Credential Manager
- Works with all .NET CLI commands (`dotnet restore`, `dotnet add package`, `dotnet nuget push`)

**Verification:**
After installation, you should see a success message. This only needs to be done once per machine.

---

### Step 2: Verify Your Azure DevOps Access

Before publishing, ensure you're signed in:

1. Open your browser and visit: https://dev.azure.com/kmanzoor
2. Sign in with your Azure DevOps account
3. Navigate to: https://dev.azure.com/kmanzoor/hello-world/_artifacts/feed/orgexceptionhandling
4. Verify you can see the feed (if you can't, request access from your administrator)

---

### Step 3: Configure the NuGet Feed Source (One-Time Setup)

```powershell
# Navigate to your project directory
cd C:\sourcecode\Workshop\simcorpADOChallenge\Kamraan\dotnetfeed

# Add the Azure Artifacts feed (no credentials needed!)
dotnet nuget add source `
  "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
  --name "orgexceptionhandling"
```

**Note:** Notice we do NOT specify `--username` or `--password`. The credential provider handles authentication automatically!

**Verify the source was added:**
```powershell
dotnet nuget list source
```

You should see `orgexceptionhandling` in the list.

---

### Step 4: Build the NuGet Package

```powershell
# Pack the project to create NuGet package in the nupkgs folder
dotnet pack src/ExceptionHandling/ExceptionHandling.csproj -c Release -o ./nupkgs
```

**Expected Output:**
- Build should complete successfully
- Package will be created at: `nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg`

**Verify the package exists:**
```powershell
dir nupkgs\*.nupkg
```

---

### Step 5: Publish to Azure Artifacts

```powershell
# Publish using your Azure DevOps permissions
dotnet nuget push `
  "nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg" `
  --source "orgexceptionhandling" `
  --api-key az
```

**What happens:**
1. The credential provider intercepts the authentication request
2. It checks Windows Credential Manager for cached Azure DevOps credentials
3. If found, it uses them automatically
4. If not found, it prompts you to sign in via browser
5. Package is published using YOUR permissions (no PAT tokens!)

**Note:** The `--api-key az` parameter is required but the value doesn't matter for Azure DevOps - just use "az".

**Expected Output:**
```
Pushing SimCorpTraining.ExceptionHandling.1.0.0.nupkg to 'https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v2/'...
  PUT https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v2/
  Created https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v2/ 1234ms
Your package was pushed.
```

---

### Step 6: Verify the Package

1. **Via Browser:**
   Visit: https://dev.azure.com/kmanzoor/hello-world/_artifacts/feed/orgexceptionhandling
   
   You should see `SimCorpTraining.ExceptionHandling` version 1.0.0 listed

2. **Via Command Line:**
   ```powershell
   # List packages in the feed
   dotnet nuget search "SimCorpTraining" --source "orgexceptionhandling"
   ```

---

## 📋 Complete Publishing Checklist

For developers using their own permissions:

- [ ] Credential Provider installed (Step 1)
- [ ] Signed in to Azure DevOps in browser (Step 2)
- [ ] Feed access verified (Step 2)
- [ ] NuGet source configured (Step 3)
- [ ] Package built successfully (Step 4)
- [ ] Package published successfully (Step 5)
- [ ] Package visible in Azure Artifacts feed (Step 6)

---

## ⚠️ Alternative: Using PAT Tokens (For CI/CD Only)

**⚠️ STOP! Do you really need a PAT token?**

PAT tokens are only needed for:
- ✅ **CI/CD Pipelines** (Azure Pipelines, GitHub Actions, Jenkins)
- ✅ **Build Servers** (non-interactive environments)
- ✅ **Service Accounts** (automation without user login)
- ❌ **NOT needed for developers with Azure DevOps access**

If you're a developer publishing from your local machine, **skip this section** and use the primary method above!

### PAT Token Setup (Only if needed for automation)

### 1. Create Personal Access Token (PAT)
1. Go to: https://dev.azure.com/kmanzoor/_usersSettings/tokens
2. Click "New Token"
3. Give it a name: "ExceptionHandling Package Publishing"
4. Set expiration (e.g., 90 days)
5. Select Scopes: **Packaging (Read, write, & manage)**
6. Click "Create"
7. **Copy the token** - you won't be able to see it again!

### 2. Add Feed Source (One-time setup)
Open PowerShell and run:

```powershell
dotnet nuget add source `
  "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
  --name "orgexceptionhandling" `
  --username "any-username" `
  --password "YOUR_PAT_TOKEN_HERE" `
  --store-password-in-clear-text
```

Replace `YOUR_PAT_TOKEN_HERE` with your actual token.

### 3. Build the Package
```powershell
dotnet build ExceptionHandling.sln --configuration Release
```

### 4. Publish the Package
```powershell
dotnet nuget push `
  "nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg" `
  --source "orgexceptionhandling" `
  --api-key az
```

### 5. Verify
Visit: https://dev.azure.com/kmanzoor/hello-world/_artifacts/feed/orgexceptionhandling

---

## Using the Automated Script

### For Developers (With Credential Provider)
If you have the credential provider installed, the script will use your Azure DevOps login:

```powershell
# Install credential provider first (one-time)
iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"

# Then run without PAT token
# Note: The script currently requires PAT, but you can publish manually as shown above
```

### For CI/CD (With PAT Token)
```powershell
.\setup-and-publish.ps1 -PatToken "YOUR_PAT_TOKEN_HERE"
```

The script will:
- ✓ Add the feed source
- ✓ Build the solution in Release mode
- ✓ Find the generated package
- ✓ Prompt you to confirm publishing
- ✓ Publish to Azure Artifacts

---

## For Other Developers to Consume

### Setup (One-time)

1. **Install Credential Provider** (if not already installed):
   ```powershell
   iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"
   ```

2. **Add the feed source**:
   ```powershell
   dotnet nuget add source `
     "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
     --name "orgexceptionhandling"
   ```

Note: The credential provider will automatically use your Azure DevOps login credentials when downloading packages.

### Install the package:
```powershell
dotnet add package SimCorpTraining.ExceptionHandling
```

Or add to .csproj:
```xml
<PackageReference Include="SimCorpTraining.ExceptionHandling" Version="1.0.0" />
```

---

## Troubleshooting

### "401 Unauthorized" Error

**If using Credential Provider:**
- Ensure the credential provider is installed: `iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"`
- Clear cached credentials: Delete credentials from Windows Credential Manager
- Sign in to Azure DevOps in your browser first: https://dev.azure.com/kmanzoor
- Verify you have 'Contributor' or higher permissions on the feed

**If using PAT token:**
- Verify your PAT token has Packaging permissions
- Check if the token has expired
- Try regenerating a new token

### "409 Conflict" Error (Package already exists)
- The version already exists in the feed
- Update the version number in `ExceptionHandling.csproj`
- Rebuild and try again

### Feed Not Found
- Verify organization: `kmanzoor`
- Verify project: `hello-world`
- Verify feed name: `orgexceptionhandling`
- Ensure the feed exists in Azure DevOps

---

## Important Notes

### For Developers
✅ **Use Azure Artifacts Credential Provider** - Leverages your Azure DevOps login
- More secure - no tokens to manage
- Easier - automatic authentication
- No expiration - uses your account permissions

### For CI/CD
⚠️ **PAT tokens are appropriate for automation**
- Never commit PAT tokens to Git
- Store in environment variables or secure vaults
- Set appropriate expiration dates
- Use minimal required permissions

### Credential Storage Options
- **Credential Provider** - Windows Credential Manager (recommended for developers)
- **Environment variables** - For CI/CD and automation
- **Azure Key Vault** - For enterprise secrets management
- **Azure Pipelines secure variables** - For pipeline automation
