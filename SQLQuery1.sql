use QuanLyNongSanAPI;

-- Users + Roles
CREATE TABLE dbo.Roles(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.Users(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Username NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    FullName NVARCHAR(200),
    RoleId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Roles(Id),
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- FARMS
CREATE TABLE dbo.Farms(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Code NVARCHAR(50) NOT NULL UNIQUE,
    Name NVARCHAR(200) NOT NULL,
    OwnerUserId UNIQUEIDENTIFIER NULL REFERENCES dbo.Users(Id),
    Location NVARCHAR(500) NULL,
    Contact NVARCHAR(200) NULL,
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- PRODUCTS
CREATE TABLE dbo.Products(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    SKU NVARCHAR(100) NULL,
    Name NVARCHAR(200) NOT NULL,
    Category NVARCHAR(100),
    Unit NVARCHAR(50) DEFAULT 'kg',
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- BATCHES (lô nông sản)
CREATE TABLE dbo.Batches(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    BatchCode NVARCHAR(100) NOT NULL UNIQUE, -- mã hiển thị / in QR
    ProductId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Products(Id),
    FarmId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Farms(Id),
    HarvestDate DATE NULL,
    Quantity DECIMAL(18,3) NOT NULL,
    Unit NVARCHAR(20) DEFAULT 'kg',
    CertificationRef NVARCHAR(200) NULL, -- chứng nhận (số, link)
    OriginData NVARCHAR(MAX) NULL, -- JSON nếu cần thêm chi tiết
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- WAREHOUSES
CREATE TABLE dbo.Warehouses(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Code NVARCHAR(50) UNIQUE,
    Name NVARCHAR(200),
    Location NVARCHAR(500),
    Capacity DECIMAL(18,3) NULL,
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- SHIPMENTS
CREATE TABLE dbo.Shipments(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ShipmentCode NVARCHAR(100) NOT NULL UNIQUE,
    FromWarehouseId UNIQUEIDENTIFIER NULL REFERENCES dbo.Warehouses(Id),
    ToWarehouseId UNIQUEIDENTIFIER NULL REFERENCES dbo.Warehouses(Id),
    ToRetailerId UNIQUEIDENTIFIER NULL, -- FK to Retailers if used
    Carrier NVARCHAR(200) NULL,
    DepartureAt DATETIMEOFFSET NULL,
    EstimatedArrivalAt DATETIMEOFFSET NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT 'Created',
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- SHIPMENT ITEMS linking batches to shipments
CREATE TABLE dbo.ShipmentItems(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    ShipmentId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Shipments(Id),
    BatchId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Batches(Id),
    Quantity DECIMAL(18,3) NOT NULL
);

-- DISTRIBUTORS & RETAILERS
CREATE TABLE dbo.Distributors(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(200), Contact NVARCHAR(200), CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.Retailers(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Name NVARCHAR(200), Contact NVARCHAR(200), CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- BATCH_EVENTS / PROVENANCE (append-only immutable ledger of events)
CREATE TABLE dbo.BatchEvents(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    BatchId UNIQUEIDENTIFIER NOT NULL REFERENCES dbo.Batches(Id),
    EventType NVARCHAR(100) NOT NULL, -- e.g. Harvested, Certified, Shipped, Received, Sold
    EventData NVARCHAR(MAX) NULL, -- JSON payload with details
    ActorId UNIQUEIDENTIFIER NULL, -- user who created event
    Location NVARCHAR(500) NULL,
    CreatedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME(),
    Signature VARBINARY(MAX) NULL -- digital signature / HMAC
);

-- GENERIC AUDIT LOG
CREATE TABLE dbo.AuditLog(
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    TableName NVARCHAR(128),
    Operation NVARCHAR(20),
    RecordId NVARCHAR(100),
    OldValue NVARCHAR(MAX),
    NewValue NVARCHAR(MAX),
    PerformedBy NVARCHAR(200),
    PerformedAt DATETIMEOFFSET NOT NULL DEFAULT SYSUTCDATETIME()
);

-- 1) Chặn UPDATE/DELETE trên BatchEvents (immutable ledger)
CREATE TRIGGER trg_NoMod_BatchEvents
ON dbo.BatchEvents
AFTER UPDATE, DELETE
AS
BEGIN
    RAISERROR('BatchEvents is immutable - updates/deletes are not allowed',16,1);
    ROLLBACK TRAN;
END
GO

-- 2) Ghi audit log cho Batches (ví dụ: lưu JSON của inserted/deleted)
CREATE TRIGGER trg_Audit_Batches
ON dbo.Batches
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS(SELECT * FROM inserted)
    BEGIN
        INSERT INTO dbo.AuditLog(TableName, Operation, RecordId, NewValue, PerformedBy)
        SELECT 'Batches', 'INSERT', CONVERT(NVARCHAR(100), i.Id),
               (SELECT i.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               SUSER_SNAME()
        FROM inserted i;
    END

    IF EXISTS(SELECT * FROM deleted)
    BEGIN
        INSERT INTO dbo.AuditLog(TableName, Operation, RecordId, OldValue, PerformedBy)
        SELECT 'Batches', 'DELETE', CONVERT(NVARCHAR(100), d.Id),
               (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               SUSER_SNAME()
        FROM deleted d;
    END

    IF EXISTS(SELECT * FROM inserted) AND EXISTS(SELECT * FROM deleted)
    BEGIN
        -- Updates
        INSERT INTO dbo.AuditLog(TableName, Operation, RecordId, OldValue, NewValue, PerformedBy)
        SELECT 'Batches', 'UPDATE', CONVERT(NVARCHAR(100), i.Id),
               (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               (SELECT i.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER),
               SUSER_SNAME()
        FROM inserted i
        JOIN deleted d ON i.Id = d.Id;
    END
END
GO

-- 3) Chặn thay đổi các trường nguồn gốc nhạy cảm (ví dụ FarmId, CertificationRef)
CREATE TRIGGER trg_BlockProvenanceChange_Batches
ON dbo.Batches
AFTER UPDATE
AS
BEGIN
    IF EXISTS(
      SELECT 1
      FROM inserted i
      JOIN deleted d ON i.Id = d.Id
      WHERE ISNULL(i.FarmId,'') <> ISNULL(d.FarmId,'')
         OR ISNULL(i.CertificationRef,'') <> ISNULL(d.CertificationRef,'')
    )
    BEGIN
       RAISERROR('Provenance fields (FarmId, CertificationRef) cannot be changed once set',16,1);
       ROLLBACK TRAN;
    END
END
GO
