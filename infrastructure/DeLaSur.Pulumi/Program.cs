using Pulumi;
using Pulumi.AzureNative.App;
using Pulumi.AzureNative.ContainerRegistry;
using Pulumi.AzureNative.OperationalInsights;
using Pulumi.AzureNative.Resources;
using Pulumi.AzureNative.App.Inputs;
using Pulumi.AzureNative.ContainerRegistry.Inputs;
using Pulumi.AzureNative.Sql.Inputs;
using Pulumi.AzureNative.Sql;

return await Pulumi.Deployment.RunAsync(() =>
{
    var config = new Config();
    string location = config.Get("location") ?? "eastus";
    string environmentName = config.Get("environmentName") ?? "development";
    string apiImageName = config.Require("apiImageName");
    string apiImageTag = config.Require("apiImageTag");
    string sqlAdminLogin = config.Require("sqlAdminLogin");
    Output<string> sqlAdminPassword = config.RequireSecret("sqlAdminPassword");
    Output<string> jwtSecret = config.RequireSecret("jwtSecret");
    Output<string> nubefactToken = config.RequireSecret("nubefactToken");

    var resourceGroup = new ResourceGroup("delasur", new ResourceGroupArgs
    {
        Location = location,
        Tags =
        {
            ["application"] = "delasur",
            ["environment"] = environmentName,
            ["managed-by"] = "pulumi"
        }
    });

    var registry = new Registry("api", new RegistryArgs
    {
        ResourceGroupName = resourceGroup.Name,
        Location = resourceGroup.Location,
        AdminUserEnabled = true,
        Sku = new Pulumi.AzureNative.ContainerRegistry.Inputs.SkuArgs { Name = SkuName.Basic }
    });


    var managedEnvironment = new ManagedEnvironment("api", new ManagedEnvironmentArgs
    {
        ResourceGroupName = resourceGroup.Name,
        Location = resourceGroup.Location
    });

    var sqlServer = new Server("database", new ServerArgs
    {
        ResourceGroupName = resourceGroup.Name,
        Location = resourceGroup.Location,
        AdministratorLogin = sqlAdminLogin,
        AdministratorLoginPassword = sqlAdminPassword,
        Version = "12.0",
        MinimalTlsVersion = "1.2"
    });

    var database = new Database("application", new DatabaseArgs
    {
        ResourceGroupName = resourceGroup.Name,
        ServerName = sqlServer.Name,
        Location = resourceGroup.Location,
        Sku = new Pulumi.AzureNative.Sql.Inputs.SkuArgs { Name = "Basic", Tier = "Basic" }
    });

    _ = new FirewallRule("allow-azure-services", new FirewallRuleArgs
    {
        ResourceGroupName = resourceGroup.Name,
        ServerName = sqlServer.Name,
        StartIpAddress = "0.0.0.0",
        EndIpAddress = "0.0.0.0"
    });

    Output<ListRegistryCredentialsResult> registryCredentials = ListRegistryCredentials.Invoke(new ListRegistryCredentialsInvokeArgs
    {
        ResourceGroupName = resourceGroup.Name,
        RegistryName = registry.Name
    });

    Output<string> databaseConnection = Output.Format(
        $"Server=tcp:{sqlServer.FullyQualifiedDomainName},1433;Initial Catalog={database.Name};Persist Security Info=False;User ID={sqlAdminLogin};Password={sqlAdminPassword};MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");

    var api = new ContainerApp("api", new ContainerAppArgs
    {
        ResourceGroupName = resourceGroup.Name,
        ManagedEnvironmentId = managedEnvironment.Id,
        Configuration = new ConfigurationArgs
        {
            ActiveRevisionsMode = ActiveRevisionsMode.Single,
            Ingress = new IngressArgs
            {
                External = true,
                TargetPort = 8080,
                Transport = IngressTransportMethod.Auto
            },
            Registries =
            {
                new RegistryCredentialsArgs
                {
                    Server = registry.LoginServer,
                    Username = registryCredentials.Apply(credentials => credentials.Username ?? throw new InvalidOperationException("Azure Container Registry did not return a username.")),
                    PasswordSecretRef = "registry-password"
                }
            },
            Secrets =
            {
                new SecretArgs { Name = "registry-password", Value = registryCredentials.Apply(credentials => credentials.Passwords[0].Value ?? throw new InvalidOperationException("Azure Container Registry did not return a password.")) },
                new SecretArgs { Name = "database-connection", Value = databaseConnection },
                new SecretArgs { Name = "jwt-secret", Value = jwtSecret },
                new SecretArgs { Name = "nubefact-token", Value = nubefactToken }
            }
        },
        Template = new TemplateArgs
        {
            Containers =
            {
                new ContainerArgs
                {
                    Name = "api",
                    Image = Output.Format($"{registry.LoginServer}/{apiImageName}:{apiImageTag}"),
                    Resources = new ContainerResourcesArgs { Cpu = 0.5, Memory = "1Gi" },
                    Env =
                    {
                        new EnvironmentVarArgs { Name = "ASPNETCORE_ENVIRONMENT", Value = "Production" },
                        new EnvironmentVarArgs { Name = "ASPNETCORE_URLS", Value = "http://+:8080" },
                        new EnvironmentVarArgs { Name = "ConnectionStrings__Database", SecretRef = "database-connection" },
                        new EnvironmentVarArgs { Name = "Jwt__Secret", SecretRef = "jwt-secret" },
                        new EnvironmentVarArgs { Name = "Nubefact__Token", SecretRef = "nubefact-token" },
                        new EnvironmentVarArgs { Name = "Nubefact__UseSandbox", Value = "false" }
                    }
                }
            },
            Scale = new ScaleArgs { MinReplicas = 1, MaxReplicas = 3 }
        }
    });

    return new Dictionary<string, object?>
    {
        ["resourceGroupName"] = resourceGroup.Name,
        ["containerRegistryLoginServer"] = registry.LoginServer,
        ["apiUrl"] = api.Configuration.Apply(configuration => configuration?.Ingress?.Fqdn is null
            ? null
            : $"https://{configuration.Ingress.Fqdn}"),
        ["sqlServerName"] = sqlServer.Name
    };
});






