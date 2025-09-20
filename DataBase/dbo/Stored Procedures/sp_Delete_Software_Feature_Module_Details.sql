CREATE PROCEDURE [dbo].[sp_Delete_Software_Feature_Module_Details]
@Software_Feature_Module_Details_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Software_Feature_Module_Details SET Is_Active=0 WHERE Software_Feature_Module_Details_Id=@Software_Feature_Module_Details_Id
	SELECT @Software_Feature_Module_Details_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE SOFTWARE FEATURES MODULE FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
