# Deployment Configuration

This document explains how to configure Transpro for deployment after cloning from the public repository.

## Security Note

This repository has been sanitized for public release. Sensitive files and institutional references have been removed or anonymized. You will need to configure your own deployment settings.

## Required Configuration

### 1. Certificate Files

The application uses code signing certificates for ClickOnce deployment. You need to:

1. Generate or obtain a code signing certificate
2. Place your `.pfx` certificate file in the `transpro/` directory
3. Update the certificate references in `transpro/Transpro.csproj`:
   - Replace `YOUR_CERTIFICATE_THUMBPRINT_HERE` with your certificate's thumbprint
   - Replace `YourCertificateFile.pfx` with your certificate filename

### 2. Deployment URLs

Update the deployment URLs in `transpro/Transpro.csproj`:
- Replace `https://example.com/transpro/` with your actual update server URL
- Replace `https://example.com/` with your installation base URL


## Building for Development

For development builds without deployment:
1. You can build without certificates using Debug configuration
2. The application will run locally without signing requirements
3. Only Release builds for distribution require certificate configuration

## Excluded Files

The following types of files have been excluded from this public repository:
- `.pfx` certificate files
- Private document collections (`/collections/` directory)
- Deployment artifacts (`/publish/` directory)
- Institutional server references

These exclusions are configured in `.gitignore` and should remain excluded to prevent accidental commits of sensitive data.