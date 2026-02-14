CREATE TABLE Tbl_DeliveryChallanDetail
(
    ChDetailId      INT IDENTITY(1,1) PRIMARY KEY,
    ChId            INT NOT NULL,
    SOId            INT NULL,
    ItemId          INT NOT NULL,
    Qty             FLOAT NOT NULL,
    Rate            FLOAT NULL,
    Amt             FLOAT NULL,
    Remark          NVARCHAR(MAX) NULL,

    CreatedBy       INT NULL,
    CreatedDtm      DATETIME DEFAULT(GETDATE()),
    CreatedSysName  VARCHAR(100) NULL,
    CreatedIP       VARCHAR(50) NULL,
    ModifiedBy      INT NULL,
    ModifiedDtm     DATETIME NULL,
    ModifiedSysName VARCHAR(50) NULL,
    ModifiedIP      VARCHAR(50) NULL,

    CONSTRAINT FK_ChallanDetail_Master 
        FOREIGN KEY (ChId) REFERENCES Tbl_DeliveryChallanMaster(ChId)
);
