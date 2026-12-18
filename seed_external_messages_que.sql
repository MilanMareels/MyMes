-- =====================================================================
-- Seed: vul ExternalMessagesQues met 300 test-items
--   - Name                    = 'product'
--   - Id                      = GUID (NEWID)
--   - JSON                    = volledig product, ItemType RAW_MATERIAL (0), zonder BOM ([])
--   - ExternalMessagesQueStatus = 0 (NEW), IsError = 0, IsProcessed = 0
-- =====================================================================
WITH Numbers(n) AS
(
    SELECT 1
    UNION ALL
    SELECT n + 1 FROM Numbers WHERE n < 300
)
INSERT INTO dbo.ExternalMessagesQues
    (Id, [JSON], [Name], ExternalMessagesQueStatus, IsError, IsProcessed)
SELECT
    NEWID() AS Id,
    CONCAT(
        '{"Id":"',       NEWID(), '",',
        '"Sku":"RM-',    RIGHT('0000' + CAST(n AS varchar(10)), 4), '",',
        '"Name":"Raw Material ', n, '",',
        '"Description":"Raw material zonder BOM - item ', n, '",',
        '"Version":{"Active":false,"Revision":"1.0","EffectiveFrom":"2025-01-01T00:00:00","EffectiveTo":"9999-12-31T00:00:00"},',
        '"ItemType":0,',
        '"MeasureType":"kg",',
        '"Bom":[],',
        '"Packaging":{"PackageType":"Bag","InitsPerPackage":10,"GrossWeightKg":1.50}',
        '}'
    ) AS [JSON],
    'product' AS [Name],
    0 AS ExternalMessagesQueStatus,
    0 AS IsError,
    0 AS IsProcessed
FROM Numbers
OPTION (MAXRECURSION 0);

-- =====================================================================
-- Controle
-- =====================================================================
SELECT COUNT(*) AS TotaalItems
FROM dbo.ExternalMessagesQues
WHERE [Name] = 'product';

SELECT TOP (3) Id, [Name], [JSON]
FROM dbo.ExternalMessagesQues
ORDER BY [JSON];

-- =====================================================================
-- Settings vullen (1 rij)
--   - Items = 10
--   - Timer = 30000  (= 30 seconden; Task.Delay verwacht MILLISECONDEN)
--   - Id    = GUID (NEWID)
-- =====================================================================
IF NOT EXISTS (SELECT 1 FROM dbo.ExternalMessagesQueSettings)
BEGIN
    INSERT INTO dbo.ExternalMessagesQueSettings (Id, Timer, Items)
    VALUES (NEWID(), 30000, 10);
END;

SELECT Id, Timer, Items FROM dbo.ExternalMessagesQueSettings;
