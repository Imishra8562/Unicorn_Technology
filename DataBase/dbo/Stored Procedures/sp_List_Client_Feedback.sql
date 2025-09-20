CREATE PROCEDURE [dbo].[sp_List_Client_Feedback]
@Client_Feedback_Id INT=NULL

AS
BEGIN    
 BEGIN TRY   

      IF @Client_Feedback_Id=0 SET @Client_Feedback_Id=NULL       
      SELECT * FROM tbl_Client_Feedback WHERE Client_Feedback_Id=ISNULL(@Client_Feedback_Id,Client_Feedback_Id) AND Is_Active=1 ORDER BY Client_Feedback_Id DESC

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Client Feedback FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END

