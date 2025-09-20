CREATE PROCEDURE [dbo].[sp_Delete_Client_Feedback]
@Client_Feedback_Id INT

AS
BEGIN
BEGIN TRY     
   UPDATE tbl_Client_Feedback SET Is_Active=0,Modified_On=GETDATE() WHERE Client_Feedback_Id=@Client_Feedback_Id
   SELECT @Client_Feedback_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Client Feedback FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
