CREATE PROCEDURE [dbo].[sp_Delete_Portfolio]
@Portfolio_Id INT
AS
BEGIN
BEGIN TRY     	
   UPDATE tbl_Portfolio SET Is_Active=0,Modified_On=GETDATE() WHERE Portfolio_Id=@Portfolio_Id
   SELECT @Portfolio_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Portfolio FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END