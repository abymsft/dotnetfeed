# Azure Artifacts Authentication Guide

## TL;DR - What Should I Use?

### 👤 **I'm a Developer**
➜ Use **Azure Artifacts Credential Provider**
- Uses your Azure DevOps login credentials
- No PAT tokens needed
- Automatic authentication

### 🤖 **I'm Setting Up CI/CD**
➜ Use **PAT Tokens** or **Service Principal**
- For automated pipelines
- For build servers
- For service accounts

---

## Understanding Azure Artifacts Authentication

### The Confusion Around PAT Tokens

You're absolutely right to question why PAT tokens are needed! Here's the truth:

**PAT tokens are NOT required for developers with Azure DevOps access.**

The confusion comes from:
1. **Older documentation** that emphasized PAT tokens
2. **NuGet.exe legacy behavior** that didn't have automatic auth
3. **CI/CD tutorials** that use PAT tokens (where they ARE needed)

### The Modern Approach: Credential Provider

Microsoft provides the **Azure Artifacts Credential Provider** which:
- ✅ Uses your Azure DevOps login automatically
- ✅ Works with `dotnet` CLI, Visual Studio, and NuGet.exe
- ✅ Caches credentials securely in Windows Credential Manager
- ✅ No PAT token management needed
- ✅ No expiration (uses your account permissions)

---

## Authentication Methods Explained

### Method 1: Azure Artifacts Credential Provider (Recommended for Developers)

**What is it?**
A plugin that intercepts NuGet authentication requests and uses your Azure DevOps credentials.

**Installation (one-time):**
```powershell
iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"
```

**How it works:**
1. You run a NuGet command (restore, push, etc.)
2. Credential provider detects Azure Artifacts feed
3. Uses cached credentials from your Azure DevOps login
4. If not cached, prompts you to sign in
5. Stores credentials securely in Windows Credential Manager

**Usage:**
```powershell
# Add feed (no credentials needed)
dotnet nuget add source "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" --name "orgexceptionhandling"

# Publish package (automatic authentication)
dotnet nuget push "package.nupkg" --source "orgexceptionhandling" --api-key az
```

**Pros:**
- ✅ Uses your existing Azure DevOps permissions
- ✅ No token management
- ✅ Automatic renewal (follows your account)
- ✅ Secure credential storage
- ✅ Works across all NuGet tools

**Cons:**
- ❌ Requires interactive login (not suitable for CI/CD)
- ❌ One-time installation per machine

---

### Method 2: PAT Tokens (For CI/CD and Automation)

**What is it?**
A generated token that represents your identity with specific permissions.

**When to use:**
- ✅ Azure Pipelines, GitHub Actions, Jenkins
- ✅ Docker containers running builds
- ✅ Scheduled tasks and automation
- ✅ Build servers without interactive login
- ❌ NOT for developer machines with Azure DevOps access

**Creating a PAT:**
1. Go to: https://dev.azure.com/kmanzoor/_usersSettings/tokens
2. Click "New Token"
3. Select scope: **Packaging (Read, write, & manage)**
4. Set expiration (30-90 days recommended)
5. Copy token (you won't see it again!)

**Usage:**
```powershell
# Add feed with PAT token
dotnet nuget add source `
  "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
  --name "orgexceptionhandling" `
  --username "any-username" `
  --password "YOUR_PAT_TOKEN" `
  --store-password-in-clear-text

# Publish
dotnet nuget push "package.nupkg" --source "orgexceptionhandling" --api-key az
```

**Pros:**
- ✅ Works in non-interactive environments
- ✅ Can be stored in CI/CD secrets
- ✅ Specific permission scopes

**Cons:**
- ❌ Expires (requires renewal)
- ❌ Must be stored securely
- ❌ Another credential to manage
- ❌ Overkill for developers with access

---

### Method 3: Service Principal (For Enterprise CI/CD)

**What is it?**
An Azure AD identity for applications (not users).

**When to use:**
- ✅ Enterprise CI/CD pipelines
- ✅ Cross-organization access
- ✅ Long-lived automation
- ✅ Multi-tenant scenarios

**Setup:**
See [SERVICE-PRINCIPAL-SETUP.md](SERVICE-PRINCIPAL-SETUP.md) for details.

**Pros:**
- ✅ Enterprise-grade identity management
- ✅ Fine-grained permissions
- ✅ Audit trails
- ✅ Secret rotation support

**Cons:**
- ❌ More complex setup
- ❌ Requires Azure AD permissions
- ❌ Overkill for simple scenarios

---

### Method 4: Visual Studio (Automatic)

**What is it?**
Visual Studio has built-in Azure DevOps authentication.

**When to use:**
- ✅ Publishing packages from Visual Studio
- ✅ Consuming packages in Visual Studio

**How it works:**
Visual Studio uses your signed-in account automatically. No additional setup needed.

---

## Comparison Table

| Method | Developer Machine | CI/CD Pipeline | Ease of Use | Security | Maintenance |
|--------|------------------|----------------|-------------|----------|-------------|
| **Credential Provider** | ✅ Perfect | ❌ No | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |
| **PAT Token** | ⚠️ Works but overkill | ✅ Perfect | ⭐⭐⭐ | ⭐⭐⭐ | ⭐⭐ |
| **Service Principal** | ❌ No | ✅ Perfect | ⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐ |
| **Visual Studio** | ✅ Perfect | ❌ No | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ |

---

## Decision Tree

```
Are you a developer working locally?
├─ YES → Use Credential Provider
└─ NO → Are you setting up automation?
    ├─ YES → Is it Azure Pipelines?
    │   ├─ YES → Use built-in pipeline authentication
    │   └─ NO → Use PAT Token or Service Principal
    └─ NO → Use Visual Studio built-in auth
```

---

## Why PAT Tokens Are Often Mentioned

1. **Historical reasons**: Before the credential provider existed, PAT tokens were the primary method
2. **Documentation focus**: Many tutorials focus on CI/CD scenarios where PATs are needed
3. **Cross-platform**: PAT tokens work everywhere (though credential provider does too now)
4. **Automation examples**: Most documentation shows automation scenarios

**The Reality**: For developers with Azure DevOps access, the credential provider is simpler and more secure.

---

## Recommended Setup for Your Organization

### For Developers (100 developers in your org)

**One-time org-wide communication:**
```
Subject: Publishing to Azure Artifacts - No PAT Tokens Needed!

Team,

To publish packages to our Azure Artifacts feed, use the Azure Artifacts Credential Provider:

1. Install (one-time):
   iex "& { $(irm https://aka.ms/install-artifacts-credprovider.ps1) }"

2. Add feed (one-time):
   dotnet nuget add source "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" --name "orgexceptionhandling"

3. Publish:
   dotnet nuget push "package.nupkg" --source "orgexceptionhandling" --api-key az

Your Azure DevOps login credentials will be used automatically. No PAT tokens needed!

Questions? See: [MANUAL-PUBLISH.md]
```

### For CI/CD Pipelines

Use PAT tokens stored in pipeline secrets:
- Azure Pipelines: Use secure variables
- GitHub Actions: Use repository secrets
- Jenkins: Use credentials manager

---

## Summary

**You were right!** Developers with Azure DevOps access don't need PAT tokens. The credential provider is:
- ✅ Easier
- ✅ More secure
- ✅ Automatically maintained
- ✅ The recommended Microsoft approach

**PAT tokens are for:**
- CI/CD pipelines
- Build automation
- Service accounts
- Non-interactive scenarios

The documentation has been updated to reflect this and now correctly recommends the credential provider as the primary method for developers.
