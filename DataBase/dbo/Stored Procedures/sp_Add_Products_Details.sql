CREATE PROCEDURE [dbo].[sp_Add_Products_Details]

@Products_Details_Code NVARCHAR(MAX)=NULL,
@FK_Products_Id INT=NULL,
@Product_Heading NVARCHAR(MAX)=NULL,
@Product_Description NVARCHAR(MAX)=NULL,
@Banner_Images_1 NVARCHAR(MAX)=NULL,
@Alt_Banner_Images NVARCHAR(MAX)=NULL,
@About_Product_1 NVARCHAR(MAX)=NULL, 
@About_Product_2 NVARCHAR(MAX)=NULL,
@About_Product_Images_1 NVARCHAR(MAX)=NULL,
@Alt_About_Product_Images_1 NVARCHAR(MAX)=NULL,
@About_Product_Images_2 NVARCHAR(MAX)=NULL,
@Alt_About_Product_Images_2 NVARCHAR(MAX)=NULL,
@Overview_Heading NVARCHAR(MAX)=NULL,
@Overview_Description NVARCHAR(MAX)=NULL,
@Demo_Description NVARCHAR(MAX)=NULL,
@Feature_Heading NVARCHAR(MAX)=NULL,
@Feature_Description_1 NVARCHAR(MAX)=NULL,
@Feature_Description_2 NVARCHAR(MAX)=NULL,
@Feature_Images_1 NVARCHAR(MAX)=NULL,
@Alt_Feature_Images_1 NVARCHAR(MAX)=NULL,
@Feature_Images_2 NVARCHAR(MAX)=NULL,
@Alt_Feature_Images_2 NVARCHAR(MAX)=NULL,
@Feature_Module_Heading NVARCHAR(MAX)=NULL,
@Feature_Module_Description NVARCHAR(MAX)=NULL,
@Seo_Keyword NVARCHAR(MAX)=NULL,
@Seo_Description NVARCHAR(MAX)=NULL,
@Og_Images NVARCHAR(MAX)=NULL,
@Alt_Og_Images NVARCHAR(MAX)=NULL,
@Og_Title NVARCHAR(MAX)=NULL,
@Page_Link NVARCHAR(MAX)=NULL,
@Page_Title NVARCHAR(MAX)=NULL,
@Og_Description NVARCHAR(MAX)=NULL,

@Created_On DATETIME=NULL,
@Created_By INT=NULL,
@Created_IP NVARCHAR(MAX)=NULL,
@Modified_On DATETIME=NULL,
@Modified_By INT=NULL,
@Modified_IP NVARCHAR(MAX)=NULL,
@Is_Active BIT=NULL


AS
BEGIN    
 BEGIN TRY   

   BEGIN

   DECLARE @Products_Details_Id INT
   SELECT @Products_Details_Id=Products_Details_Id FROM tbl_Products_Details WHERE Products_Details_Id=@Products_Details_Id AND Is_Active=1

   IF @Products_Details_Id IS NULL 
   BEGIN
    --SELECT @Products_Details_Code = ('PD-') + (SELECT CAST(CONVERT(numeric(8,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
          INSERT INTO tbl_Products_Details(Products_Details_Code,
                                           FK_Products_Id,
                                           Product_Heading,
                                           Product_Description,
                                           Banner_Images_1,
                                           Alt_Banner_Images,
                                           About_Product_1, 
                                           About_Product_2,
                                           About_Product_Images_1,
                                           Alt_About_Product_Images_1,
                                           About_Product_Images_2,
                                           Alt_About_Product_Images_2,
                                           Overview_Heading,
                                           Overview_Description,
                                           Demo_Description,
                                           Feature_Heading,
                                           Feature_Description_1,
                                           Feature_Description_2,
                                           Feature_Images_1,
                                           Alt_Feature_Images_1,
                                           Feature_Images_2,
                                           Alt_Feature_Images_2,
                                           Feature_Module_Heading,
                                           Feature_Module_Description,
                                           Seo_Keyword,
                                           Seo_Description,
                                           Og_Images,
                                           Alt_Og_Images,
                                           Og_Title,
                                           Page_Link,
                                           Page_Title,
                                           Og_Description,
                                           Created_By,
                                           Created_IP)
                            VALUES(
                                    @Products_Details_Code,
                                    @FK_Products_Id,
                                    @Product_Heading,
                                    @Product_Description,
                                    @Banner_Images_1,
                                    @Alt_Banner_Images,
                                    @About_Product_1, 
                                    @About_Product_2,
                                    @About_Product_Images_1,
                                    @Alt_About_Product_Images_1,
                                    @About_Product_Images_2,
                                    @Alt_About_Product_Images_2,
                                    @Overview_Heading,
                                    @Overview_Description,
                                    @Demo_Description,
                                    @Feature_Heading,
                                    @Feature_Description_1,
                                    @Feature_Description_2,
                                    @Feature_Images_1,
                                    @Alt_Feature_Images_1,
                                    @Feature_Images_2,
                                    @Alt_Feature_Images_2,
                                    @Feature_Module_Heading,
                                    @Feature_Module_Description,
                                    @Seo_Keyword,
                                    @Seo_Description,
                                    @Og_Images,
                                    @Alt_Og_Images,
                                    @Og_Title,
                                    @Page_Link,
                                    @Page_Title,
                                    @Og_Description,
                                    @Created_By,
                                    @Created_IP)
    SELECT SCOPE_IDENTITY()
   END
   END    
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD PRODUCTS DETAILS FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
