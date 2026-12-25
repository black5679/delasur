using System.Text.Json;
using Pulumi;
using Pulumi.Aws.CloudWatch;
using Pulumi.Aws.CloudFront;
using Pulumi.Aws.CloudFront.Inputs;
using Pulumi.Aws.Ec2;
using Pulumi.Aws.Ec2.Inputs;
using Pulumi.Aws.Ecr;
using Pulumi.Aws.Ecr.Inputs;
using Pulumi.Aws.Ecs;
using Pulumi.Aws.Ecs.Inputs;
using Pulumi.Aws.LB;
using Pulumi.Aws.LB.Inputs;
using Pulumi.Aws.Iam;
using Pulumi.Aws.Rds;
using Pulumi.Aws.S3;
using Pulumi.Aws.SecretsManager;

return await Deployment.RunAsync(() =>
{
    var config = new Config();
    string awsRegion = new Config("aws").Require("region");
    string environment = config.Get("environmentName") ?? "development";
    string databaseName = config.Get("databaseName") ?? "DeLaSur";
    string imageTag = config.Get("apiImageTag") ?? "latest";
    string dbUsername = config.Require("dbUsername");
    Output<string> dbPassword = config.RequireSecret("dbPassword");
    Output<string> jwtSecret = config.RequireSecret("jwtSecret");
    Output<string> resendApiKey = config.RequireSecret("resendApiKey");
    Output<string> izipayApiKey = config.RequireSecret("izipayApiKey");
    Output<string> izipayHashKey = config.RequireSecret("izipayHashKey");
    Output<string> izipayPublicKey = config.RequireSecret("izipayPublicKey");
    string name = $"delasur-{environment}";

    var vpc = new Vpc("network", new VpcArgs { CidrBlock = "10.20.0.0/16", EnableDnsHostnames = true, EnableDnsSupport = true, Tags = Tags(name, environment) });
    var internetGateway = new InternetGateway("internet", new InternetGatewayArgs { VpcId = vpc.Id, Tags = Tags(name, environment) });
    var routeTable = new RouteTable("public", new RouteTableArgs { VpcId = vpc.Id, Routes = { new RouteTableRouteArgs { CidrBlock = "0.0.0.0/0", GatewayId = internetGateway.Id } }, Tags = Tags(name, environment) });
    var subnetA = PublicSubnet("public-a", "10.20.1.0/24", config.Get("availabilityZoneA") ?? $"{awsRegion}a", vpc, routeTable, name, environment);
    var subnetB = PublicSubnet("public-b", "10.20.2.0/24", config.Get("availabilityZoneB") ?? $"{awsRegion}b", vpc, routeTable, name, environment);

    var loadBalancerSecurityGroup = new SecurityGroup("alb", new SecurityGroupArgs
    {
        VpcId = vpc.Id,
        Ingress = { new SecurityGroupIngressArgs { Protocol = "tcp", FromPort = 80, ToPort = 80, CidrBlocks = { "0.0.0.0/0" } } },
        Egress = { new SecurityGroupEgressArgs { Protocol = "-1", FromPort = 0, ToPort = 0, CidrBlocks = { "0.0.0.0/0" } } }, Tags = Tags(name, environment)
    });
    var apiSecurityGroup = new SecurityGroup("api", new SecurityGroupArgs
    {
        VpcId = vpc.Id,
        Ingress = { new SecurityGroupIngressArgs { Protocol = "tcp", FromPort = 8080, ToPort = 8080, SecurityGroups = { loadBalancerSecurityGroup.Id } } },
        Egress = { new SecurityGroupEgressArgs { Protocol = "-1", FromPort = 0, ToPort = 0, CidrBlocks = { "0.0.0.0/0" } } }, Tags = Tags(name, environment)
    });
    var databaseSecurityGroup = new SecurityGroup("database", new SecurityGroupArgs
    {
        VpcId = vpc.Id,
        Ingress = { new SecurityGroupIngressArgs { Protocol = "tcp", FromPort = 1433, ToPort = 1433, SecurityGroups = { apiSecurityGroup.Id } } }, Tags = Tags(name, environment)
    });

    var repository = new Repository("api", new RepositoryArgs { ImageTagMutability = "MUTABLE", ForceDelete = environment != "production", ImageScanningConfiguration = new RepositoryImageScanningConfigurationArgs { ScanOnPush = true }, Tags = Tags(name, environment) });
    var databaseSubnetGroup = new SubnetGroup("database", new SubnetGroupArgs { SubnetIds = { subnetA.Id, subnetB.Id }, Tags = Tags(name, environment) });
    var database = new Pulumi.Aws.Rds.Instance("database", new Pulumi.Aws.Rds.InstanceArgs
    {
        Engine = "sqlserver-ex", InstanceClass = "db.t3.micro", AllocatedStorage = 20, MaxAllocatedStorage = 100,
        Username = dbUsername, Password = dbPassword, DbName = databaseName, Port = 1433, PubliclyAccessible = false,
        SkipFinalSnapshot = environment != "production", DeletionProtection = environment == "production", MultiAz = false,
        VpcSecurityGroupIds = { databaseSecurityGroup.Id }, DbSubnetGroupName = databaseSubnetGroup.Name,
        BackupRetentionPeriod = environment == "production" ? 7 : 1, Tags = Tags(name, environment)
    });

    Output<string> connectionString = Output.Format($"Server={database.Address},1433;Initial Catalog={databaseName};User ID={dbUsername};Password={dbPassword};Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;");
    var applicationSecret = new Secret("application", new SecretArgs { Name = $"{name}/api", Tags = Tags(name, environment) });
    _ = new SecretVersion("application", new SecretVersionArgs { SecretId = applicationSecret.Id, SecretString = Output.Format($"{{\"ConnectionStrings__Database\":\"{connectionString}\",\"Jwt__Secret\":\"{jwtSecret}\",\"Email__ResendApiKey\":\"{resendApiKey}\",\"Izipay__ApiKey\":\"{izipayApiKey}\",\"Izipay__HashKey\":\"{izipayHashKey}\",\"Izipay__PublicKey\":\"{izipayPublicKey}\"}}") });

    var cluster = new Pulumi.Aws.Ecs.Cluster("api", new Pulumi.Aws.Ecs.ClusterArgs { Settings = { new ClusterSettingArgs { Name = "containerInsights", Value = "enabled" } }, Tags = Tags(name, environment) });
    var logGroup = new LogGroup("api", new LogGroupArgs { Name = $"/ecs/{name}-api", RetentionInDays = 14, Tags = Tags(name, environment) });
    var executionRole = EcsRole("execution", "service-role/AmazonECSTaskExecutionRolePolicy", name, environment);
    var taskRole = new Role("task", new RoleArgs { AssumeRolePolicy = EcsAssumeRolePolicy(), Tags = Tags(name, environment) });
    _ = new RolePolicy("secret-access", new RolePolicyArgs { Role = taskRole.Id, Policy = applicationSecret.Arn.Apply(arn => JsonSerializer.Serialize(new { Version = "2012-10-17", Statement = new[] { new { Effect = "Allow", Action = new[] { "secretsmanager:GetSecretValue" }, Resource = arn } } })) });

    var targetGroup = new TargetGroup("api", new TargetGroupArgs { Port = 8080, Protocol = "HTTP", TargetType = "ip", VpcId = vpc.Id, HealthCheck = new TargetGroupHealthCheckArgs { Path = "/health", Matcher = "200", Interval = 30 }, Tags = Tags(name, environment) });
    var loadBalancer = new LoadBalancer("api", new LoadBalancerArgs { LoadBalancerType = "application", SecurityGroups = { loadBalancerSecurityGroup.Id }, Subnets = { subnetA.Id, subnetB.Id }, Tags = Tags(name, environment) });
    _ = new Listener("api", new ListenerArgs { LoadBalancerArn = loadBalancer.Arn, Port = 80, Protocol = "HTTP", DefaultActions = { new ListenerDefaultActionArgs { Type = "forward", TargetGroupArn = targetGroup.Arn } } });
    var storeSite = StaticSite("store", name, environment);
    var backofficeSite = StaticSite("backoffice", name, environment);
    Output<string> image = Output.Format($"{repository.RepositoryUrl}:{imageTag}");
    var taskDefinition = new TaskDefinition("api", new TaskDefinitionArgs
    {
        Family = $"{name}-api", RequiresCompatibilities = { "FARGATE" }, NetworkMode = "awsvpc", Cpu = "512", Memory = "1024", ExecutionRoleArn = executionRole.Arn, TaskRoleArn = taskRole.Arn,
        ContainerDefinitions = Output.Tuple(image, logGroup.Name, applicationSecret.Arn, storeSite.Distribution.DomainName).Apply(values => JsonSerializer.Serialize(new[] { new { name = "api", image = values.Item1, essential = true, portMappings = new[] { new { containerPort = 8080, protocol = "tcp" } }, secrets = new[] { new { name = "ConnectionStrings__Database", valueFrom = values.Item3 + ":ConnectionStrings__Database::" }, new { name = "Jwt__Secret", valueFrom = values.Item3 + ":Jwt__Secret::" }, new { name = "Email__ResendApiKey", valueFrom = values.Item3 + ":Email__ResendApiKey::" }, new { name = "Izipay__ApiKey", valueFrom = values.Item3 + ":Izipay__ApiKey::" }, new { name = "Izipay__HashKey", valueFrom = values.Item3 + ":Izipay__HashKey::" }, new { name = "Izipay__PublicKey", valueFrom = values.Item3 + ":Izipay__PublicKey::" } }, environment = new[] { new { name = "ASPNETCORE_ENVIRONMENT", value = "Production" }, new { name = "ASPNETCORE_URLS", value = "http://+:8080" }, new { name = "Cors__AllowedOrigins__0", value = "https://" + values.Item4 }, new { name = "Email__StoreUrl", value = "https://" + values.Item4 } }, logConfiguration = new { logDriver = "awslogs", options = new Dictionary<string, string> { ["awslogs-group"] = values.Item2, ["awslogs-region"] = awsRegion, ["awslogs-stream-prefix"] = "api" } } } }))
    });
    _ = new Service("api", new ServiceArgs { Cluster = cluster.Arn, DesiredCount = 1, LaunchType = "FARGATE", TaskDefinition = taskDefinition.Arn, NetworkConfiguration = new ServiceNetworkConfigurationArgs { AssignPublicIp = true, Subnets = { subnetA.Id, subnetB.Id }, SecurityGroups = { apiSecurityGroup.Id } }, LoadBalancers = { new ServiceLoadBalancerArgs { TargetGroupArn = targetGroup.Arn, ContainerName = "api", ContainerPort = 8080 } } });

    return new Dictionary<string, object?> { ["apiUrl"] = Output.Format($"http://{loadBalancer.DnsName}"), ["ecrRepositoryUrl"] = repository.RepositoryUrl, ["databaseEndpoint"] = database.Address, ["storeBucket"] = storeSite.Bucket.BucketName, ["storeUrl"] = Output.Format($"https://{storeSite.Distribution.DomainName}"), ["backofficeBucket"] = backofficeSite.Bucket.BucketName, ["backofficeUrl"] = Output.Format($"https://{backofficeSite.Distribution.DomainName}"), ["applicationSecretArn"] = applicationSecret.Arn };
});

static Subnet PublicSubnet(string resourceName, string cidr, string zone, Vpc vpc, RouteTable routeTable, string name, string environment)
{
    var subnet = new Subnet(resourceName, new SubnetArgs { VpcId = vpc.Id, CidrBlock = cidr, AvailabilityZone = zone, MapPublicIpOnLaunch = true, Tags = Tags(name, environment) });
    _ = new RouteTableAssociation(resourceName, new RouteTableAssociationArgs { SubnetId = subnet.Id, RouteTableId = routeTable.Id });
    return subnet;
}

static Role EcsRole(string resourceName, string policy, string name, string environment)
{
    var role = new Role(resourceName, new RoleArgs { AssumeRolePolicy = EcsAssumeRolePolicy(), Tags = Tags(name, environment) });
    _ = new RolePolicyAttachment(resourceName, new RolePolicyAttachmentArgs { Role = role.Name, PolicyArn = $"arn:aws:iam::aws:policy/{policy}" });
    return role;
}

static (Bucket Bucket, Distribution Distribution) StaticSite(string resourceName, string name, string environment)
{
    var bucket = new Bucket(resourceName, new BucketArgs { BucketPrefix = $"{name}-{resourceName}-", ForceDestroy = environment != "production", Tags = Tags(name, environment) });
    _ = new BucketPublicAccessBlock(resourceName, new BucketPublicAccessBlockArgs { Bucket = bucket.Id, BlockPublicAcls = true, BlockPublicPolicy = true, IgnorePublicAcls = true, RestrictPublicBuckets = true });
    var accessIdentity = new OriginAccessIdentity(resourceName, new OriginAccessIdentityArgs { Comment = $"{name} {resourceName} static site" });
    _ = new BucketPolicy(resourceName, new BucketPolicyArgs { Bucket = bucket.Id, Policy = Output.Tuple(bucket.Arn, accessIdentity.IamArn).Apply(values => JsonSerializer.Serialize(new { Version = "2012-10-17", Statement = new[] { new { Effect = "Allow", Principal = new { AWS = values.Item2 }, Action = new[] { "s3:GetObject" }, Resource = values.Item1 + "/*" } } })) });
    var distribution = new Distribution(resourceName, new DistributionArgs
    {
        Enabled = true,
        DefaultRootObject = "index.html",
        Origins = { new DistributionOriginArgs { DomainName = bucket.BucketRegionalDomainName, OriginId = $"{name}-{resourceName}", S3OriginConfig = new DistributionOriginS3OriginConfigArgs { OriginAccessIdentity = accessIdentity.CloudfrontAccessIdentityPath } } },
        DefaultCacheBehavior = new DistributionDefaultCacheBehaviorArgs { TargetOriginId = $"{name}-{resourceName}", ViewerProtocolPolicy = "redirect-to-https", AllowedMethods = { "GET", "HEAD", "OPTIONS" }, CachedMethods = { "GET", "HEAD" }, ForwardedValues = new DistributionDefaultCacheBehaviorForwardedValuesArgs { QueryString = false, Cookies = new DistributionDefaultCacheBehaviorForwardedValuesCookiesArgs { Forward = "none" } } },
        Restrictions = new DistributionRestrictionsArgs { GeoRestriction = new DistributionRestrictionsGeoRestrictionArgs { RestrictionType = "none" } },
        ViewerCertificate = new DistributionViewerCertificateArgs { CloudfrontDefaultCertificate = true },
        Tags = Tags(name, environment)
    });
    return (bucket, distribution);
}
static string EcsAssumeRolePolicy() => JsonSerializer.Serialize(new { Version = "2012-10-17", Statement = new[] { new { Effect = "Allow", Principal = new { Service = "ecs-tasks.amazonaws.com" }, Action = "sts:AssumeRole" } } });
static InputMap<string> Tags(string name, string environment) => new() { ["application"] = "delasur", ["environment"] = environment, ["managed-by"] = "pulumi", ["name"] = name };
