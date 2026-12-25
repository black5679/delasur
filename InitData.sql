/*
  Datos de desarrollo para DeLaSur.
  El script es idempotente: puede ejecutarse varias veces sin duplicar catalogo,
  existencias ni precios. Requiere que las migraciones de EF Core esten aplicadas.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @Now datetime2 = SYSUTCDATETIME();
DECLARE @RingProductTypeId int;
DECLARE @EarringProductTypeId int;
DECLARE @NecklaceProductTypeId int;
DECLARE @BraceletProductTypeId int;
DECLARE @PendantProductTypeId int;
DECLARE @RingCenterSlotId int;
DECLARE @RingMetalSlotId int;
DECLARE @EarringCenterSlotId int;
DECLARE @EarringMetalSlotId int;
DECLARE @PendantCenterSlotId int;
DECLARE @PendantMetalSlotId int;
DECLARE @RawVaultTypeId int;
DECLARE @FinishedVaultTypeId int;
DECLARE @RawVaultId int;
DECLARE @FinishedVaultId int;
DECLARE @GemSubcategoryId int;
DECLARE @MetalSubcategoryId int;
DECLARE @DiamondClarityId int;
DECLARE @VsClarityId int;
DECLARE @ColorlessColorId int;
DECLARE @YellowColorId int;
DECLARE @RoundCutId int;
DECLARE @PrincessCutId int;
DECLARE @GoldPurityId int;
DECLARE @SilverPurityId int;
DECLARE @DiamondItemId int;
DECLARE @RubyItemId int;
DECLARE @EmeraldItemId int;
DECLARE @GoldItemId int;
DECLARE @SilverItemId int;
DECLARE @RingItemId int;
DECLARE @PendantItemId int;
DECLARE @EarringsItemId int;
DECLARE @RingProductId int;
DECLARE @PendantProductId int;
DECLARE @EarringsProductId int;
DECLARE @DiamondStockId int;
DECLARE @RubyStockId int;
DECLARE @EmeraldStockId int;
DECLARE @GoldStockId int;
DECLARE @SilverStockId int;
DECLARE @RingStockId int;
DECLARE @PendantStockId int;
DECLARE @EarringsStockId int;

-- Tipos de producto.
IF NOT EXISTS (SELECT 1 FROM [ProductType] WHERE [Code] = N'ANILLO')
    INSERT INTO [ProductType] ([Code], [Name], [CreatedAt], [IsActive]) VALUES (N'ANILLO', N'Anillo', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductType] WHERE [Code] = N'ARETE')
    INSERT INTO [ProductType] ([Code], [Name], [CreatedAt], [IsActive]) VALUES (N'ARETE', N'Arete', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductType] WHERE [Code] = N'COLLAR')
    INSERT INTO [ProductType] ([Code], [Name], [CreatedAt], [IsActive]) VALUES (N'COLLAR', N'Collar', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductType] WHERE [Code] = N'PULSERA')
    INSERT INTO [ProductType] ([Code], [Name], [CreatedAt], [IsActive]) VALUES (N'PULSERA', N'Pulsera', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductType] WHERE [Code] = N'DIJE')
    INSERT INTO [ProductType] ([Code], [Name], [CreatedAt], [IsActive]) VALUES (N'DIJE', N'Dije', @Now, 1);

SELECT @RingProductTypeId = [Id] FROM [ProductType] WHERE [Code] = N'ANILLO';
SELECT @EarringProductTypeId = [Id] FROM [ProductType] WHERE [Code] = N'ARETE';
SELECT @NecklaceProductTypeId = [Id] FROM [ProductType] WHERE [Code] = N'COLLAR';
SELECT @BraceletProductTypeId = [Id] FROM [ProductType] WHERE [Code] = N'PULSERA';
SELECT @PendantProductTypeId = [Id] FROM [ProductType] WHERE [Code] = N'DIJE';

-- Espacios globales reutilizables por cualquier tipo de producto.
IF NOT EXISTS (SELECT 1 FROM [SlotType] WHERE [Code] = N'CENTER_GEM')
    INSERT INTO [SlotType] ([Code], [Name], [MaterialType], [CreatedAt], [IsActive]) VALUES (N'CENTER_GEM', N'Gema central', N'Gem', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [SlotType] WHERE [Code] = N'SIDE_GEMS')
    INSERT INTO [SlotType] ([Code], [Name], [MaterialType], [CreatedAt], [IsActive]) VALUES (N'SIDE_GEMS', N'Gemas laterales', N'Gem', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [SlotType] WHERE [Code] = N'GEMS')
    INSERT INTO [SlotType] ([Code], [Name], [MaterialType], [CreatedAt], [IsActive]) VALUES (N'GEMS', N'Gemas', N'Gem', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [SlotType] WHERE [Code] = N'METAL')
    INSERT INTO [SlotType] ([Code], [Name], [MaterialType], [CreatedAt], [IsActive]) VALUES (N'METAL', N'Metal', N'Metal', @Now, 1);

SELECT @RingCenterSlotId = [Id] FROM [SlotType] WHERE [Code] = N'CENTER_GEM';
SELECT @RingMetalSlotId = [Id] FROM [SlotType] WHERE [Code] = N'METAL';
SET @EarringCenterSlotId = @RingCenterSlotId;
SET @EarringMetalSlotId = @RingMetalSlotId;
SET @PendantCenterSlotId = @RingCenterSlotId;
SET @PendantMetalSlotId = @RingMetalSlotId;

-- Bovedas.
IF NOT EXISTS (SELECT 1 FROM [VaultType] WHERE [Code] = N'RAW')
    INSERT INTO [VaultType] ([Code], [Name]) VALUES (N'RAW', N'Materias primas');

IF NOT EXISTS (SELECT 1 FROM [VaultType] WHERE [Code] = N'FINISHED')
    INSERT INTO [VaultType] ([Code], [Name]) VALUES (N'FINISHED', N'Productos terminados');

SELECT @RawVaultTypeId = [Id] FROM [VaultType] WHERE [Code] = N'RAW';
SELECT @FinishedVaultTypeId = [Id] FROM [VaultType] WHERE [Code] = N'FINISHED';

IF NOT EXISTS (SELECT 1 FROM [Vault] WHERE [Name] = N'Boveda de materias primas')
    INSERT INTO [Vault] ([VaultTypeId], [Name], [CreatedAt], [IsActive])
    VALUES (@RawVaultTypeId, N'Boveda de materias primas', @Now, 1);

IF NOT EXISTS (SELECT 1 FROM [Vault] WHERE [Name] = N'Boveda de productos terminados')
    INSERT INTO [Vault] ([VaultTypeId], [Name], [CreatedAt], [IsActive])
    VALUES (@FinishedVaultTypeId, N'Boveda de productos terminados', @Now, 1);

SELECT @RawVaultId = [Id] FROM [Vault] WHERE [Name] = N'Boveda de materias primas';
SELECT @FinishedVaultId = [Id] FROM [Vault] WHERE [Name] = N'Boveda de productos terminados';

-- Atributos de gemas y metales.
IF NOT EXISTS (SELECT 1 FROM [Clarity] WHERE [Code] = N'VVS1')
    INSERT INTO [Clarity] ([Code], [Name]) VALUES (N'VVS1', N'VVS1');
IF NOT EXISTS (SELECT 1 FROM [Clarity] WHERE [Code] = N'VS1')
    INSERT INTO [Clarity] ([Code], [Name]) VALUES (N'VS1', N'VS1');

IF NOT EXISTS (SELECT 1 FROM [Color] WHERE [Code] = N'D')
    INSERT INTO [Color] ([Code], [Name], [ColorHex]) VALUES (N'D', N'Incoloro', N'#FFFFFF');
IF NOT EXISTS (SELECT 1 FROM [Color] WHERE [Code] = N'RED')
    INSERT INTO [Color] ([Code], [Name], [ColorHex]) VALUES (N'RED', N'Rojo', N'#D32F2F');
IF NOT EXISTS (SELECT 1 FROM [Color] WHERE [Code] = N'GREEN')
    INSERT INTO [Color] ([Code], [Name], [ColorHex]) VALUES (N'GREEN', N'Verde', N'#2E7D32');
IF NOT EXISTS (SELECT 1 FROM [Color] WHERE [Code] = N'YELLOW')
    INSERT INTO [Color] ([Code], [Name], [ColorHex]) VALUES (N'YELLOW', N'Amarillo', N'#D4AF37');
IF NOT EXISTS (SELECT 1 FROM [Color] WHERE [Code] = N'SILVER')
    INSERT INTO [Color] ([Code], [Name], [ColorHex]) VALUES (N'SILVER', N'Plateado', N'#C0C0C0');

IF NOT EXISTS (SELECT 1 FROM [Cut] WHERE [Code] = N'ROUND')
    INSERT INTO [Cut] ([Code], [Name]) VALUES (N'ROUND', N'Redondo');
IF NOT EXISTS (SELECT 1 FROM [Cut] WHERE [Code] = N'PRINCESS')
    INSERT INTO [Cut] ([Code], [Name]) VALUES (N'PRINCESS', N'Princesa');

-- GemCategoryId y MetalCategoryId no tienen una tabla asociada en el modelo actual.
IF NOT EXISTS (SELECT 1 FROM [GemSubcategory] WHERE [Code] = N'PRECIOUS')
    INSERT INTO [GemSubcategory] ([GemCategoryId], [Code], [Name]) VALUES (1, N'PRECIOUS', N'Piedras preciosas');
IF NOT EXISTS (SELECT 1 FROM [MetalSubcategory] WHERE [Code] = N'NOBLE')
    INSERT INTO [MetalSubcategory] ([MetalCategoryId], [Code], [Name]) VALUES (1, N'NOBLE', N'Metales nobles');

SELECT @GemSubcategoryId = [Id] FROM [GemSubcategory] WHERE [Code] = N'PRECIOUS';
SELECT @MetalSubcategoryId = [Id] FROM [MetalSubcategory] WHERE [Code] = N'NOBLE';

IF NOT EXISTS (SELECT 1 FROM [Purity] WHERE [MetalSubcategoryId] = @MetalSubcategoryId AND [Code] = N'18K')
    INSERT INTO [Purity] ([MetalSubcategoryId], [Code], [Name]) VALUES (@MetalSubcategoryId, N'18K', N'Oro 18 quilates');
IF NOT EXISTS (SELECT 1 FROM [Purity] WHERE [MetalSubcategoryId] = @MetalSubcategoryId AND [Code] = N'925')
    INSERT INTO [Purity] ([MetalSubcategoryId], [Code], [Name]) VALUES (@MetalSubcategoryId, N'925', N'Plata esterlina 925');

SELECT @DiamondClarityId = [Id] FROM [Clarity] WHERE [Code] = N'VVS1';
SELECT @VsClarityId = [Id] FROM [Clarity] WHERE [Code] = N'VS1';
SELECT @ColorlessColorId = [Id] FROM [Color] WHERE [Code] = N'D';
SELECT @YellowColorId = [Id] FROM [Color] WHERE [Code] = N'YELLOW';
SELECT @RoundCutId = [Id] FROM [Cut] WHERE [Code] = N'ROUND';
SELECT @PrincessCutId = [Id] FROM [Cut] WHERE [Code] = N'PRINCESS';
SELECT @GoldPurityId = [Id] FROM [Purity] WHERE [MetalSubcategoryId] = @MetalSubcategoryId AND [Code] = N'18K';
SELECT @SilverPurityId = [Id] FROM [Purity] WHERE [MetalSubcategoryId] = @MetalSubcategoryId AND [Code] = N'925';

-- Items de materias primas y productos.
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Diamante redondo 0.50 ct')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Diamante redondo 0.50 ct', N'Diamante incoloro de corte redondo.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Rubi oval 1.20 ct')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Rubi oval 1.20 ct', N'Rubi rojo natural para joyeria fina.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Esmeralda princesa 0.80 ct')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Esmeralda princesa 0.80 ct', N'Esmeralda verde de corte princesa.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Oro amarillo 18K')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Oro amarillo 18K', N'Oro amarillo para manufactura.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Plata 925')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Plata 925', N'Plata esterlina para manufactura.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Anillo solitario oro 18K')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Anillo solitario oro 18K', N'Anillo terminado con engaste para diamante.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Dije esmeralda oro 18K')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Dije esmeralda oro 18K', N'Dije terminado en oro amarillo.', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Item] WHERE [Name] = N'Aretes rubi oro 18K')
    INSERT INTO [Item] ([Name], [Description], [CreatedAt], [IsActive]) VALUES (N'Aretes rubi oro 18K', N'Par de aretes terminados en oro amarillo.', @Now, 1);

SELECT @DiamondItemId = [Id] FROM [Item] WHERE [Name] = N'Diamante redondo 0.50 ct';
SELECT @RubyItemId = [Id] FROM [Item] WHERE [Name] = N'Rubi oval 1.20 ct';
SELECT @EmeraldItemId = [Id] FROM [Item] WHERE [Name] = N'Esmeralda princesa 0.80 ct';
SELECT @GoldItemId = [Id] FROM [Item] WHERE [Name] = N'Oro amarillo 18K';
SELECT @SilverItemId = [Id] FROM [Item] WHERE [Name] = N'Plata 925';
SELECT @RingItemId = [Id] FROM [Item] WHERE [Name] = N'Anillo solitario oro 18K';
SELECT @PendantItemId = [Id] FROM [Item] WHERE [Name] = N'Dije esmeralda oro 18K';
SELECT @EarringsItemId = [Id] FROM [Item] WHERE [Name] = N'Aretes rubi oro 18K';

-- Especializaciones de los items.
IF NOT EXISTS (SELECT 1 FROM [Gem] WHERE [ItemId] = @DiamondItemId)
    INSERT INTO [Gem] ([ItemId], [ClarityId], [ColorId], [CutId], [GemSubcategoryId], [CreatedAt], [IsActive]) VALUES (@DiamondItemId, @DiamondClarityId, @ColorlessColorId, @RoundCutId, @GemSubcategoryId, @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Gem] WHERE [ItemId] = @RubyItemId)
    INSERT INTO [Gem] ([ItemId], [ClarityId], [ColorId], [CutId], [GemSubcategoryId], [CreatedAt], [IsActive]) VALUES (@RubyItemId, @VsClarityId, (SELECT [Id] FROM [Color] WHERE [Code] = N'RED'), @RoundCutId, @GemSubcategoryId, @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Gem] WHERE [ItemId] = @EmeraldItemId)
    INSERT INTO [Gem] ([ItemId], [ClarityId], [ColorId], [CutId], [GemSubcategoryId], [CreatedAt], [IsActive]) VALUES (@EmeraldItemId, @VsClarityId, (SELECT [Id] FROM [Color] WHERE [Code] = N'GREEN'), @PrincessCutId, @GemSubcategoryId, @Now, 1);

IF NOT EXISTS (SELECT 1 FROM [Metal] WHERE [ItemId] = @GoldItemId)
    INSERT INTO [Metal] ([ItemId], [ColorId], [PurityId], [MetalSubcategoryId], [CreatedAt], [IsActive]) VALUES (@GoldItemId, @YellowColorId, @GoldPurityId, @MetalSubcategoryId, @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Metal] WHERE [ItemId] = @SilverItemId)
    INSERT INTO [Metal] ([ItemId], [ColorId], [PurityId], [MetalSubcategoryId], [CreatedAt], [IsActive]) VALUES (@SilverItemId, (SELECT [Id] FROM [Color] WHERE [Code] = N'SILVER'), @SilverPurityId, @MetalSubcategoryId, @Now, 1);

IF NOT EXISTS (SELECT 1 FROM [Product] WHERE [ItemId] = @RingItemId)
    INSERT INTO [Product] ([ItemId], [ProductTypeId], [Sku], [Collection], [Subtype], [GemConfiguration], [CreatedAt], [IsActive]) VALUES (@RingItemId, @RingProductTypeId, N'ANI-DEV-001', N'Clásicos', N'Solitario', N'Center', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Product] WHERE [ItemId] = @PendantItemId)
    INSERT INTO [Product] ([ItemId], [ProductTypeId], [Sku], [Collection], [Subtype], [GemConfiguration], [CreatedAt], [IsActive]) VALUES (@PendantItemId, @PendantProductTypeId, N'DIJ-DEV-001', N'Clásicos', NULL, N'Center', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [Product] WHERE [ItemId] = @EarringsItemId)
    INSERT INTO [Product] ([ItemId], [ProductTypeId], [Sku], [Collection], [Subtype], [GemConfiguration], [CreatedAt], [IsActive]) VALUES (@EarringsItemId, @EarringProductTypeId, N'ARE-DEV-001', N'Clásicos', NULL, N'Center', @Now, 1);

UPDATE [Product] SET [ProductTypeId] = @RingProductTypeId WHERE [ItemId] = @RingItemId;
UPDATE [Product] SET [ProductTypeId] = @PendantProductTypeId WHERE [ItemId] = @PendantItemId;
UPDATE [Product] SET [ProductTypeId] = @EarringProductTypeId WHERE [ItemId] = @EarringsItemId;
UPDATE [Product] SET [Sku] = N'ANI-DEV-001', [Collection] = N'Clásicos', [Subtype] = N'Solitario', [GemConfiguration] = N'Center' WHERE [ItemId] = @RingItemId;
UPDATE [Product] SET [Sku] = N'DIJ-DEV-001', [Collection] = N'Clásicos', [GemConfiguration] = N'Center' WHERE [ItemId] = @PendantItemId;
UPDATE [Product] SET [Sku] = N'ARE-DEV-001', [Collection] = N'Clásicos', [GemConfiguration] = N'Center' WHERE [ItemId] = @EarringsItemId;

SELECT @RingProductId = [Id] FROM [Product] WHERE [ItemId] = @RingItemId;
SELECT @PendantProductId = [Id] FROM [Product] WHERE [ItemId] = @PendantItemId;
SELECT @EarringsProductId = [Id] FROM [Product] WHERE [ItemId] = @EarringsItemId;

IF NOT EXISTS (SELECT 1 FROM [ProductMaterial] WHERE [ProductId] = @RingProductId AND [SlotTypeId] = @RingCenterSlotId)
    INSERT INTO [ProductMaterial] ([ProductId], [ItemId], [SlotTypeId], [Quantity]) VALUES (@RingProductId, @DiamondItemId, @RingCenterSlotId, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductMaterial] WHERE [ProductId] = @RingProductId AND [SlotTypeId] = @RingMetalSlotId)
    INSERT INTO [ProductMaterial] ([ProductId], [ItemId], [SlotTypeId], [Quantity]) VALUES (@RingProductId, @GoldItemId, @RingMetalSlotId, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductMaterial] WHERE [ProductId] = @PendantProductId AND [SlotTypeId] = @PendantCenterSlotId)
    INSERT INTO [ProductMaterial] ([ProductId], [ItemId], [SlotTypeId], [Quantity]) VALUES (@PendantProductId, @EmeraldItemId, @PendantCenterSlotId, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductMaterial] WHERE [ProductId] = @PendantProductId AND [SlotTypeId] = @PendantMetalSlotId)
    INSERT INTO [ProductMaterial] ([ProductId], [ItemId], [SlotTypeId], [Quantity]) VALUES (@PendantProductId, @GoldItemId, @PendantMetalSlotId, 1);
IF NOT EXISTS (SELECT 1 FROM [ProductMaterial] WHERE [ProductId] = @EarringsProductId AND [SlotTypeId] = @EarringCenterSlotId)
    INSERT INTO [ProductMaterial] ([ProductId], [ItemId], [SlotTypeId], [Quantity]) VALUES (@EarringsProductId, @RubyItemId, @EarringCenterSlotId, 2);
IF NOT EXISTS (SELECT 1 FROM [ProductMaterial] WHERE [ProductId] = @EarringsProductId AND [SlotTypeId] = @EarringMetalSlotId)
    INSERT INTO [ProductMaterial] ([ProductId], [ItemId], [SlotTypeId], [Quantity]) VALUES (@EarringsProductId, @GoldItemId, @EarringMetalSlotId, 2);

-- Detalle de los espacios concretos de cada receta.
UPDATE [material]
SET [SlotName] = [slot].[Name],
    [EstimatedWeight] = CASE WHEN [slot].[MaterialType] = N'Metal' THEN 4.50 ELSE 0.50 END,
    [WeightUnit] = CASE WHEN [slot].[MaterialType] = N'Metal' THEN N'Gram' ELSE N'Carat' END,
    [WastePercentage] = CASE WHEN [slot].[MaterialType] = N'Metal' THEN 5.00 ELSE 0 END,
    [IsRequired] = 1,
    [Position] = CASE WHEN [slot].[Code] = N'CENTER_GEM' THEN N'Centro' ELSE N'Estructura' END,
    [Shape] = CASE WHEN [slot].[MaterialType] = N'Gem' THEN N'Redonda' ELSE NULL END,
    [Length] = CASE WHEN [slot].[MaterialType] = N'Gem' THEN 5.20 ELSE NULL END,
    [Width] = CASE WHEN [slot].[MaterialType] = N'Gem' THEN 5.20 ELSE NULL END
FROM [ProductMaterial] AS [material]
INNER JOIN [SlotType] AS [slot] ON [slot].[Id] = [material].[SlotTypeId]
WHERE [material].[ProductId] IN (@RingProductId, @PendantProductId, @EarringsProductId);

-- Existencias iniciales. Las dimensiones estan en milimetros y el peso de gemas en quilates.
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @DiamondItemId AND [VaultId] = @RawVaultId AND [Length] = 5.00 AND [Width] = 5.00 AND [Height] = 3.00 AND [Carat] = 0.50)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@DiamondItemId, @RawVaultId, N'Diamante redondo 0.50 ct', 5.00, 5.00, 3.00, 0.50, 12);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @RubyItemId AND [VaultId] = @RawVaultId AND [Length] = 7.00 AND [Width] = 5.00 AND [Height] = 3.00 AND [Carat] = 1.20)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@RubyItemId, @RawVaultId, N'Rubi oval 1.20 ct', 7.00, 5.00, 3.00, 1.20, 8);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @EmeraldItemId AND [VaultId] = @RawVaultId AND [Length] = 6.00 AND [Width] = 4.00 AND [Height] = 3.00 AND [Carat] = 0.80)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@EmeraldItemId, @RawVaultId, N'Esmeralda princesa 0.80 ct', 6.00, 4.00, 3.00, 0.80, 10);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @GoldItemId AND [VaultId] = @RawVaultId AND [Length] = 0.00 AND [Width] = 0.00 AND [Height] = 0.00 AND [Carat] = 0.00)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@GoldItemId, @RawVaultId, N'Oro amarillo 18K', 0.00, 0.00, 0.00, 0.00, 250);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @SilverItemId AND [VaultId] = @RawVaultId AND [Length] = 0.00 AND [Width] = 0.00 AND [Height] = 0.00 AND [Carat] = 0.00)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@SilverItemId, @RawVaultId, N'Plata 925', 0.00, 0.00, 0.00, 0.00, 500);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @RingItemId AND [VaultId] = @FinishedVaultId AND [Length] = 20.00 AND [Width] = 20.00 AND [Height] = 8.00 AND [Carat] = 0.00)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@RingItemId, @FinishedVaultId, N'Anillo solitario oro 18K', 20.00, 20.00, 8.00, 0.00, 4);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @PendantItemId AND [VaultId] = @FinishedVaultId AND [Length] = 25.00 AND [Width] = 15.00 AND [Height] = 5.00 AND [Carat] = 0.00)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@PendantItemId, @FinishedVaultId, N'Dije esmeralda oro 18K', 25.00, 15.00, 5.00, 0.00, 3);
IF NOT EXISTS (SELECT 1 FROM [ItemStock] WHERE [ItemId] = @EarringsItemId AND [VaultId] = @FinishedVaultId AND [Length] = 18.00 AND [Width] = 10.00 AND [Height] = 4.00 AND [Carat] = 0.00)
    INSERT INTO [ItemStock] ([ItemId], [VaultId], [Name], [Length], [Width], [Height], [Carat], [Stock]) VALUES (@EarringsItemId, @FinishedVaultId, N'Aretes rubi oro 18K', 18.00, 10.00, 4.00, 0.00, 5);

SELECT @DiamondStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @DiamondItemId AND [VaultId] = @RawVaultId AND [Length] = 5.00 AND [Width] = 5.00 AND [Height] = 3.00 AND [Carat] = 0.50;
SELECT @RubyStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @RubyItemId AND [VaultId] = @RawVaultId AND [Length] = 7.00 AND [Width] = 5.00 AND [Height] = 3.00 AND [Carat] = 1.20;
SELECT @EmeraldStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @EmeraldItemId AND [VaultId] = @RawVaultId AND [Length] = 6.00 AND [Width] = 4.00 AND [Height] = 3.00 AND [Carat] = 0.80;
SELECT @GoldStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @GoldItemId AND [VaultId] = @RawVaultId AND [Length] = 0.00 AND [Width] = 0.00 AND [Height] = 0.00 AND [Carat] = 0.00;
SELECT @SilverStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @SilverItemId AND [VaultId] = @RawVaultId AND [Length] = 0.00 AND [Width] = 0.00 AND [Height] = 0.00 AND [Carat] = 0.00;
SELECT @RingStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @RingItemId AND [VaultId] = @FinishedVaultId AND [Length] = 20.00 AND [Width] = 20.00 AND [Height] = 8.00 AND [Carat] = 0.00;
SELECT @PendantStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @PendantItemId AND [VaultId] = @FinishedVaultId AND [Length] = 25.00 AND [Width] = 15.00 AND [Height] = 5.00 AND [Carat] = 0.00;
SELECT @EarringsStockId = [Id] FROM [ItemStock] WHERE [ItemId] = @EarringsItemId AND [VaultId] = @FinishedVaultId AND [Length] = 18.00 AND [Width] = 10.00 AND [Height] = 4.00 AND [Carat] = 0.00;

-- Precio de venta de cada existencia, en soles.
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @DiamondStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@DiamondStockId, 3200.00, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @RubyStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@RubyStockId, 1850.00, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @EmeraldStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@EmeraldStockId, 2100.00, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @GoldStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@GoldStockId, 295.00, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @SilverStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@SilverStockId, 4.50, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @RingStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@RingStockId, 5200.00, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @PendantStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@PendantStockId, 4600.00, N'PEN', @Now, 1);
IF NOT EXISTS (SELECT 1 FROM [ItemStockPrice] WHERE [ItemStockId] = @EarringsStockId) INSERT INTO [ItemStockPrice] ([ItemStockId], [Amount], [Currency], [CreatedAt], [IsActive]) VALUES (@EarringsStockId, 3900.00, N'PEN', @Now, 1);

COMMIT TRANSACTION;

SELECT N'Datos iniciales cargados correctamente.' AS [Result];
SELECT [Name], [Stock], [Amount] AS [Price], [Currency]
FROM [ItemStock]
INNER JOIN [ItemStockPrice] ON [ItemStockPrice].[ItemStockId] = [ItemStock].[Id]
ORDER BY [Name];
