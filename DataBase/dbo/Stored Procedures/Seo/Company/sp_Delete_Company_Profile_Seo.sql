CREATE PROCEDURE [dbo].[sp_Delete_Company_Profile_Seo]
@Company_Profile_Seo_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Company_Profile_Seo SET Is_Active=0 WHERE Company_Profile_Seo_Id=@Company_Profile_Seo_Id
	SELECT @Company_Profile_Seo_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Company Profile Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
