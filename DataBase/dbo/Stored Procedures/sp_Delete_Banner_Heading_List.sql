CREATE PROCEDURE [dbo].[sp_Delete_Banner_Heading_List]
@Banner_Heading_List_Id INT
AS
BEGIN    
 BEGIN TRY  

	BEGIN
	UPDATE tbl_Banner_Heading_List SET Is_Active=0 WHERE Banner_Heading_List_Id=@Banner_Heading_List_Id
	SELECT @Banner_Heading_List_Id
	END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Banner Heading List FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
   END CATCH
END
