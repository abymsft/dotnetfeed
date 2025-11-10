# Service Principal Setup for Azure Artifacts

This guide explains how to set up and use Azure Service Principals for publishing packages to Azure DevOps Artifacts.

## Why Use Service Principals?

Service Principals are recommended for:
- **CI/CD Pipelines** - Automated builds and deployments
- **Shared Environments** - Multiple team members using the same credentials
- **Enhanced Security** - Fine-grained access control and audit trails
- **Long-term Automation** - No expiration like PAT tokens (when managed properly)

## Creating a Service Principal

### Option 1: Using Azure CLI (Recommended)

1. **Install Azure CLI** (if not already installed)
   ```powershell
   winget install Microsoft.AzureCLI
   ```

2. **Login to Azure**
   ```bash
   az login
   ```

3. **Create Service Principal**
   ```bash
   az ad sp create-for-rbac --name "ExceptionHandling-Publisher" --role Contributor
   ```

   **Save the output!** It will look like:
   ```json
   {
     "appId": "12345678-1234-1234-1234-123456789012",
     "displayName": "ExceptionHandling-Publisher",
     "password": "your-service-principal-secret-here",
     "tenant": "87654321-4321-4321-4321-210987654321"
   }
   ```

   - `appId` = Service Principal ID
   - `password` = Service Principal Key/Secret
   - `tenant` = Tenant ID

### Option 2: Using Azure Portal

1. **Navigate to Azure Active Directory**
   - Go to https://portal.azure.com
   - Select "Azure Active Directory" → "App registrations" → "New registration"

2. **Register Application**
   - Name: `ExceptionHandling-Publisher`
   - Supported account types: "Single tenant"
   - Click "Register"

3. **Copy Application (client) ID and Directory (tenant) ID**
   - These are visible on the Overview page

4. **Create Client Secret**
   - Go to "Certificates & secrets" → "New client secret"
   - Description: "Publishing to Azure Artifacts"
   - Expiration: Choose based on your needs (recommend 90-180 days)
   - Click "Add"
   - **Copy the secret value immediately** (you won't see it again!)

## Granting Azure DevOps Access

### Step 1: Add Service Principal to Azure DevOps

1. **Navigate to Organization Settings**
   ```
   https://dev.azure.com/kmanzoor/_settings/users
   ```

2. **Add Service Principal**
   - Click "Add users"
   - Enter the Service Principal's **Application ID** (appId)
   - Assign appropriate access level (Basic is sufficient)

### Step 2: Grant Feed Permissions

1. **Navigate to Artifacts Feed**
   ```
   https://dev.azure.com/kmanzoor/hello-world/_artifacts/feed/orgexceptionhandling
   ```

2. **Grant Permissions**
   - Click the gear icon (Settings)
   - Select "Permissions"
   - Click "Add users/groups"
   - Search for your Service Principal name: `ExceptionHandling-Publisher`
   - Assign role: **Contributor** (for publishing)
   - Click "Save"

## Using the Service Principal

### With the PowerShell Script

```powershell
.\setup-and-publish.ps1 `
  -ServicePrincipalId "12345678-1234-1234-1234-123456789012" `
  -ServicePrincipalKey "your-service-principal-secret" `
  -TenantId "87654321-4321-4321-4321-210987654321"
```

### Manual Publishing

1. **Get Access Token**
   ```powershell
   $body = @{
       grant_type    = "client_credentials"
       client_id     = "YOUR_SERVICE_PRINCIPAL_ID"
       client_secret = "YOUR_SERVICE_PRINCIPAL_SECRET"
       resource      = "499b84ac-1321-427f-aa17-267ca6975798"
   }
   
   $tokenUrl = "https://login.microsoftonline.com/YOUR_TENANT_ID/oauth2/token"
   $response = Invoke-RestMethod -Uri $tokenUrl -Method Post -Body $body -ContentType "application/x-www-form-urlencoded"
   $token = $response.access_token
   ```

2. **Add NuGet Source**
   ```powershell
   dotnet nuget add source `
     "https://pkgs.dev.azure.com/kmanzoor/hello-world/_packaging/orgexceptionhandling/nuget/v3/index.json" `
     --name "orgexceptionhandling" `
     --username "YOUR_SERVICE_PRINCIPAL_ID" `
     --password "$token" `
     --store-password-in-clear-text
   ```

3. **Publish Package**
   ```powershell
   dotnet nuget push "nupkgs\SimCorpTraining.ExceptionHandling.1.0.0.nupkg" `
     --source "orgexceptionhandling" `
     --api-key az
   ```

## Using in Azure Pipelines

Add these as **secure pipeline variables**:

```yaml
variables:
  - name: ServicePrincipalId
    value: '$(ServicePrincipal.Id)'  # Set in Pipeline Variables
  - name: ServicePrincipalKey
    value: '$(ServicePrincipal.Key)' # Set as Secret Variable
  - name: TenantId
    value: '$(Azure.TenantId)'       # Set in Pipeline Variables

steps:
- task: PowerShell@2
  displayName: 'Setup and Publish to Artifacts'
  inputs:
    filePath: 'setup-and-publish.ps1'
    arguments: '-ServicePrincipalId "$(ServicePrincipalId)" -ServicePrincipalKey "$(ServicePrincipalKey)" -TenantId "$(TenantId)"'
```

## Comparison: PAT vs Service Principal

| Feature | PAT Token | Service Principal |
|---------|-----------|-------------------|
| **Setup Complexity** | Simple | Moderate |
| **Best For** | Individual developers | CI/CD & automation |
| **Expiration** | Fixed (max 1 year) | Configurable secrets |
| **Auditing** | User account | Service account |
| **Permissions** | User-level | Fine-grained |
| **Sharing** | Not recommended | Designed for sharing |
| **Revocation** | Token only | Entire app or secret |

## Security Best Practices

### 1. Secret Management
- ✅ Store secrets in Azure Key Vault
- ✅ Use Azure Pipelines secure variables
- ✅ Use environment variables (not in code)
- ❌ Never commit secrets to Git

### 2. Secret Rotation
```powershell
# Create new client secret
az ad sp credential reset --id YOUR_APP_ID --years 1

# Update in Azure Key Vault or Pipeline variables
```

### 3. Least Privilege
- Only grant **Contributor** role on the specific feed
- Don't grant Organization-wide permissions
- Use separate Service Principals for different purposes

### 4. Monitoring
- Enable Azure AD sign-in logs
- Monitor Azure DevOps audit logs
- Set up alerts for unusual activity

## Troubleshooting

### Error: "AADSTS7000215: Invalid client secret"
- **Cause**: Service Principal secret is wrong or expired
- **Fix**: Generate new secret in Azure Portal → App registrations → Certificates & secrets

### Error: "401 Unauthorized"
- **Cause**: Service Principal not added to Azure DevOps
- **Fix**: Add Service Principal to organization users and grant feed permissions

### Error: "403 Forbidden"
- **Cause**: Service Principal lacks sufficient permissions
- **Fix**: Grant **Contributor** role on the feed

### Error: "AADSTS50034: User account not found"
- **Cause**: Wrong Tenant ID or Service Principal doesn't exist
- **Fix**: Verify Tenant ID and Application ID

### Token Expiration
- Service Principal access tokens are short-lived (1 hour)
- The script automatically requests a new token each time
- For long-running processes, implement token refresh logic

## Example: Complete Setup Script

```powershell
# 1. Create Service Principal
$sp = az ad sp create-for-rbac --name "ExceptionHandling-Publisher" --role Contributor --output json | ConvertFrom-Json

Write-Host "Service Principal Created:" -ForegroundColor Green
Write-Host "  Application ID: $($sp.appId)"
Write-Host "  Tenant ID: $($sp.tenant)"
Write-Host "  Secret: $($sp.password)" -ForegroundColor Yellow
Write-Host ""
Write-Host "⚠️ SAVE THESE VALUES SECURELY!" -ForegroundColor Red

# 2. Store in environment variables (for current session)
$env:SP_ID = $sp.appId
$env:SP_KEY = $sp.password
$env:TENANT_ID = $sp.tenant

# 3. Run publishing script
.\setup-and-publish.ps1 -ServicePrincipalId $env:SP_ID -ServicePrincipalKey $env:SP_KEY -TenantId $env:TENANT_ID
```

## Additional Resources

- [Azure Service Principals Documentation](https://learn.microsoft.com/en-us/azure/active-directory/develop/app-objects-and-service-principals)
- [Azure DevOps Service Principal Guide](https://learn.microsoft.com/en-us/azure/devops/integrate/get-started/authentication/service-principal-managed-identity)
- [Azure Artifacts Permissions](https://learn.microsoft.com/en-us/azure/devops/artifacts/feeds/feed-permissions)
