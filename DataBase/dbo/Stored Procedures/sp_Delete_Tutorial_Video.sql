CREATE PROCEDURE [dbo].[sp_Delete_Tutorial_Video]
@Tutorial_Video_Id INT

AS
BEGIN
BEGIN TRY     
 	
   UPDATE tbl_Tutorial_Video SET Is_Active=0,Modified_On=GETDATE() WHERE Tutorial_Video_Id=@Tutorial_Video_Id
   SELECT @Tutorial_Video_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Tutorial Video FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
