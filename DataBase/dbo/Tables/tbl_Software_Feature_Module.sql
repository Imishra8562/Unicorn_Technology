CREATE TABLE [dbo].[tbl_Software_Feature_Module]
(
[Software_Feature_Module_Id] INT IDENTITY (1,1) NOT NULL,
[Software_Feature_Module_Code] NVARCHAR(50) NOT NULL UNIQUE,
[FK_Products_Id] INT NULL,
[Software_Feature_Module_Heading] NVARCHAR(MAX) NULL,
[Software_Feature_Module_Icon] NVARCHAR(MAX) NULL,

[Created_On] DATETIME NOT NULL DEFAULT(GETDATE()),
[Created_By] INT NOT NULL,
[Created_IP] NVARCHAR(MAX) NULL,
[Modified_On] DATETIME NULL DEFAULT(NULL),
[Modified_By] INT NULL DEFAULT(NULL),
[Modified_IP] NVARCHAR(MAX) NULL,
[Is_Active] BIT NOT NULL DEFAULT(1)

 CONSTRAINT[PK_tbl_Software_Feature_Module] PRIMARY KEY CLUSTERED ([Software_Feature_Module_Id] ASC) 
 WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]
 