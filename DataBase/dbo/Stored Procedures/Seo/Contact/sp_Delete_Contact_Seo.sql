CREATE PROCEDURE [dbo].[sp_Delete_Contact_Seo]
@Contact_Seo_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Contact_Seo SET Is_Active=0 WHERE Contact_Seo_Id=@Contact_Seo_Id
	SELECT @Contact_Seo_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Contact Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
