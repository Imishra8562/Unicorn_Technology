CREATE PROCEDURE [dbo].[sp_Update_Home_Page_Seo]
@Home_Page_Seo_Id INT=NULL,
@Home_Page_Seo_Code NVARCHAR(MAX)=NULL,
@Page_Title NVARCHAR(MAX)= NULL,
@Keyword NVARCHAR(MAX)= NULL,
@Description NVARCHAR(MAX)= NULL,
@Og_Title NVARCHAR(MAX)= NULL,
@Og_Image NVARCHAR(MAX)= NULL,
@Alt_Og_Image NVARCHAR(MAX)= NULL,
@Og_Description NVARCHAR(MAX)= NULL,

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
	   
      UPDATE tbl_Home_Page_Seo SET   
                        Page_Title=@Page_Title,Keyword=@Keyword,Description=@Description,Og_Title=@Og_Title,Og_Image=@Og_Image,Alt_Og_Image=@Alt_Og_Image,Og_Description=@Og_Description, Modified_On=@Modified_On, Modified_By=@Modified_By
                   WHERE Home_Page_Seo_Id=@Home_Page_Seo_Id
   SELECT @Home_Page_Seo_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Home Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

