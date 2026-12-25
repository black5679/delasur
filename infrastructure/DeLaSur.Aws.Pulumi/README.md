# Pulumi AWS

Despliega toda la plataforma de De La Sur en AWS:

- API .NET: ECS Fargate detrás de un Application Load Balancer.
- Base de datos: Amazon RDS for SQL Server Express.
- Imágenes: Amazon ECR.
- Store y backoffice: S3 privado con distribuciones CloudFront.
- Secretos: AWS Secrets Manager.
- Logs: CloudWatch Logs.

## Requisitos

- AWS CLI autenticado (`aws configure` o IAM Identity Center).
- Pulumi CLI y .NET 10 SDK.
- Una cuenta AWS con permisos para VPC, ECS, RDS, ECR, IAM, S3, CloudFront, Secrets Manager y CloudWatch.

## Configuración

```powershell
cd infrastructure/DeLaSur.Aws.Pulumi
Copy-Item Pulumi.dev.yaml.example Pulumi.dev.yaml
pulumi stack init dev
pulumi config set dbUsername delasuradmin
pulumi config set --secret dbPassword "CAMBIAR"
pulumi config set --secret jwtSecret "CAMBIAR"
pulumi config set --secret resendApiKey "CAMBIAR"
pulumi config set --secret izipayApiKey "CAMBIAR"
pulumi config set --secret izipayHashKey "CAMBIAR"
pulumi config set --secret izipayPublicKey "CAMBIAR"
pulumi up
```

El primer `pulumi up` crea ECR. Luego publique la API:

```powershell
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin <ecr-url>
docker build -t delasur-api -f de-la-sur-backend/Dockerfile de-la-sur-backend
docker tag delasur-api:latest <ecr-url>:latest
docker push <ecr-url>:latest
pulumi up
```

Los archivos compilados de `de-la-sur-store/dist` y `de-la-sur-backoffice/dist` se publican en los buckets que entrega el stack. El stack entrega las URL CloudFront y configura la URL del store para CORS y los enlaces de correo. Para usar dominios propios se debe añadir certificados ACM y aliases de CloudFront.

No agregues `Pulumi.*.yaml` con secretos al repositorio.
