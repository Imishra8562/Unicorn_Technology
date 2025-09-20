CREATE PROCEDURE [dbo].[sp_Delete_Home_Page_Seo]
@Home_Page_Seo_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Home_Page_Seo SET Is_Active=0 WHERE Home_Page_Seo_Id=@Home_Page_Seo_Id
	SELECT @Home_Page_Seo_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Home Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
