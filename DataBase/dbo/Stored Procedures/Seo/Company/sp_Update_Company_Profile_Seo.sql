CREATE PROCEDURE [dbo].[sp_Update_Company_Profile_Seo]
@Company_Profile_Seo_Id INT=NULL,
@Company_Profile_Seo_Code NVARCHAR(MAX)=NULL,
@Page_Title NVARCHAR(MAX)= NULL,
@Keyword NVARCHAR(MAX)= NULL,
@Description NVARCHAR(MAX)= NULL,
@Og_Title NVARCHAR(MAX)= NULL,
@Og_Image NVARCHAR(MAX)= NULL,
@Alt_Og_Image NVARCHAR(MAX)= NULL,
@Og_Description NVARCHAR(MAX)= NULL,
@Company_Page_Link NVARCHAR(MAX)= NULL,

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
	   
      UPDATE tbl_Company_Profile_Seo SET   
                        Page_Title=@Page_Title,
                        Keyword=@Keyword,
                        Description=@Description,
                        Og_Title=@Og_Title,
                        Og_Image=@Og_Image,
                        Alt_Og_Image=@Alt_Og_Image,
                        Og_Description=@Og_Description,
                        Company_Page_Link=@Company_Page_Link,
                        Modified_On=@Modified_On,
                        Modified_By=@Modified_By
                   WHERE Company_Profile_Seo_Id=@Company_Profile_Seo_Id
   SELECT @Company_Profile_Seo_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Company Profile Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

