CREATE TABLE Tbl_DeliveryChallanMaster
(
    ChId            INT IDENTITY(1,1) PRIMARY KEY,
    ChNo            VARCHAR(50) NOT NULL,
    ChType          VARCHAR(50) NULL,
    ChDate          DATETIME NOT NULL,
    DocDate         DATETIME NULL,
    CDays           INT NULL,
    DueDate         DATETIME NULL,
    LedgerId        INT NOT NULL,
    TotalAmount     FLOAT NULL,
    Remark          NVARCHAR(MAX) NULL,
    CId             INT NULL,
    CreatedBy       INT NULL,
    CreatedDtm      DATETIME DEFAULT(GETDATE()),
    CreatedSysName  VARCHAR(100) NULL,
    CreatedIP       VARCHAR(50) NULL,
    ModifiedBy      INT NULL,
    ModifiedDtm     DATETIME NULL,
    ModifiedSysName VARCHAR(50) NULL,
    ModifiedIP      VARCHAR(50) NULL
);
