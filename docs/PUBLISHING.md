# Publishing to Azure DevOps Artifacts Feed

This guide explains how to publish the ExceptionHandling NuGet package to the Azure DevOps Artifacts feed.

## Feed Information
- **Organization**: kmanzoor
- **Project**: hello-world
- **Feed Name**: orgexceptionhandling
- **Feed Scope**: Project-scoped
- **Visibility**: Public

## Prerequisites

1. **Azure DevOps Personal Access Token (PAT)**
   - Navigate to: https://dev.azure.com/kmanzoor/_usersSettings/tokens
   - Create a new token with **Packaging (Read, write, & manage)** permissions
   - Copy and save the token securely

2. **NuGet CLI or .NET CLI**
   - Already available with .NET SDK

## Feed URL

Your feed URL is:
```
https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json
```

## Setup Steps

### Step 1: Add the Feed Source

Add the Azure DevOps feed as a NuGet source:

```powershell
dotnet nuget add source `
  "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
  --name "orgexceptionhandling" `
  --username "any-username" `
  --password "YOUR_PAT_TOKEN_HERE" `
  --store-password-in-clear-text
```

**Note**: Replace `YOUR_PAT_TOKEN_HERE` with your actual Personal Access Token.

### Step 2: Build the Package

Build the solution in Release mode to generate the NuGet package:

```powershell
dotnet pack src/ExceptionHandling/ExceptionHandling.csproj -c Release -o ./nupkgs
```

This will create the package at:
```
nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg
```

### Step 3: Publish the Package

Publish the package to the Azure DevOps feed:

```powershell
dotnet nuget push `
  "nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg" `
  --source "orgexceptionhandling" `
  --api-key az
```

**Note**: When publishing to Azure DevOps Artifacts, the API key can be any non-empty string (e.g., "az").

## Alternative: Using nuget.config

You can create a `nuget.config` file in the repository root to persist the feed configuration.

### Step 4: Verify the Package

After publishing, verify the package is available:

1. Navigate to: https://dev.azure.com/kmanzoor/hello-world/_artifacts/feed/orgexceptionhandling
2. You should see `SimCorpTraining.ExceptionHandling` version 1.0.0 listed

## Consuming the Package

Other developers can consume the package by:

### 1. Add the feed source (one-time setup):

```powershell
dotnet nuget add source `
  "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
  --name "orgexceptionhandling" `
  --username "any-username" `
  --password "YOUR_PAT_TOKEN_HERE" `
  --store-password-in-clear-text
```

### 2. Install the package:

```powershell
dotnet add package SimCorpTraining.ExceptionHandling --version 1.0.0
```

## CI/CD Pipeline Publishing

For automated publishing via Azure Pipelines, see the `azure-pipelines.yml` file in the repository root.

## Troubleshooting

### Authentication Issues

If you encounter authentication errors:

1. Verify your PAT token has **Packaging** permissions
2. Ensure the token hasn't expired
3. Try regenerating the token

### Package Already Exists

If you get a "package already exists" error:

1. Update the version number in `ExceptionHandling.csproj`
2. Rebuild the solution
3. Push the new version

### Feed Not Found

If the feed URL doesn't work:

1. Verify the organization name: `kmanzoor`
2. Verify the project name: `hello-world`
3. Verify the feed name: `orgexceptionhandling`
4. Ensure the feed is created and you have access

## Security Best Practices

1. **Never commit PAT tokens** to source control
2. Use environment variables or Azure Key Vault for storing tokens
3. Set token expiration to a reasonable timeframe
4. Use the minimum required permissions (Packaging: Read & Write)
5. Rotate tokens regularly

## Version Management

When publishing new versions:

1. Update the version in `src\ExceptionHandling\ExceptionHandling.csproj`
2. Update `CHANGELOG.md` with release notes
3. Build and test the new version
4. Publish to the feed
5. Tag the release in Git:
   ```powershell
   git tag v1.0.1
   git push origin v1.0.1
   ```

## Quick Reference Commands

```powershell
# Build package
dotnet pack src/ExceptionHandling/ExceptionHandling.csproj -c Release -o ./nupkgs

# Push to feed
dotnet nuget push "nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg" --source "orgexceptionhandling" --api-key az

# List configured sources
dotnet nuget list source

# Remove a source (if needed)
dotnet nuget remove source "orgexceptionhandling"
```
