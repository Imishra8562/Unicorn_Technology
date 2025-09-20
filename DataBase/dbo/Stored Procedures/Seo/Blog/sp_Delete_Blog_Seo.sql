CREATE PROCEDURE [dbo].[sp_Delete_Blog_Seo]
@Blog_Seo_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Blog_Seo SET Is_Active=0 WHERE Blog_Seo_Id=@Blog_Seo_Id
	SELECT @Blog_Seo_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Blog Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
