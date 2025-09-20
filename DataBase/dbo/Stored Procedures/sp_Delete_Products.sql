CREATE PROCEDURE [dbo].[sp_Delete_Products]
@Products_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Products SET Is_Active=0 WHERE Products_Id=@Products_Id
	SELECT @Products_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Products FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
