CREATE PROCEDURE [dbo].[sp_Delete_Blog_Category]
@Blog_Category_Id INT

AS
BEGIN
BEGIN TRY     
 	
   UPDATE tbl_Blog_Category SET Is_Active=0,Modified_On=GETDATE() WHERE Blog_Category_Id=@Blog_Category_Id
   SELECT @Blog_Category_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Blog Category FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END