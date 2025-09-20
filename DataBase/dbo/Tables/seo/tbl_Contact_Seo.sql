CREATE TABLE [dbo].[tbl_Contact_Seo]
(
    [Contact_Seo_Id] INT IDENTITY(1,1) NOT NULL,
    [Contact_Code] NVARCHAR(50) NOT NULL UNIQUE,
    [Page_Title] NVARCHAR(MAX) NULL,
    [Keyword] NVARCHAR(MAX) NULL,
    [Description] NVARCHAR(MAX) NULL,
    [Og_Title] NVARCHAR(MAX) NULL,
    [Og_Image] NVARCHAR(MAX) NULL,
    [Alt_Og_Image] NVARCHAR(MAX) NULL,
    [Og_Description] NVARCHAR(MAX) NULL,
    [Contact_Page_Link] NVARCHAR(MAX) NULL,

    [Created_On] DATETIME NOT NULL DEFAULT(GETDATE()),
    [Created_By] INT NOT NULL,
    [Created_IP] NVARCHAR(MAX) NULL,
    [Modified_On] DATETIME NULL DEFAULT(NULL),
    [Modified_By] INT NULL DEFAULT(NULL),
    [Modified_IP] NVARCHAR(MAX) NULL,
    [Is_Active] BIT NOT NULL DEFAULT(1),

    CONSTRAINT [PK_tbl_Contact_Seo] PRIMARY KEY CLUSTERED ([Contact_Seo_Id] ASC)
    WITH ( PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON )
) ON [PRIMARY];
