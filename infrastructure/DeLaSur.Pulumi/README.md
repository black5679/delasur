# Pulumi Azure

Este stack despliega la API de DeLaSur en Azure Container Apps junto con Azure Container Registry y Azure SQL Database.

## Requisitos

- Azure CLI autenticado: `az login`
- Pulumi CLI
- .NET 10 SDK
- Una imagen de la API publicada en el ACR creado por el stack

## Configuracion inicial

```powershell
cd infrastructure/DeLaSur.Pulumi
Copy-Item Pulumi.dev.yaml.example Pulumi.dev.yaml
pulumi stack init dev
pulumi config set azure-native:location eastus
pulumi config set sqlAdminLogin delasuradmin
pulumi config set --secret sqlAdminPassword "CAMBIAR"
pulumi config set --secret jwtSecret "CAMBIAR"
pulumi config set --secret nubefactToken "CAMBIAR"
```

Primero ejecute `pulumi up` para crear el registro y obtenga el output `containerRegistryLoginServer`. Luego construya y publique la imagen de la API con el nombre y etiqueta configurados (`apiImageName` y `apiImageTag`), y ejecute `pulumi up` nuevamente.

Los valores secretos se cifran en el estado de Pulumi. No agregue `Pulumi.*.yaml` con secretos al control de versiones.

