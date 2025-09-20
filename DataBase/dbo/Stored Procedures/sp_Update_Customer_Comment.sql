CREATE PROCEDURE [dbo].[sp_Update_Customer_Comment]
@Customer_Comment_Id INT=NULL,
@Customer_Comment_Code NVARCHAR(MAX)=NULL,
@FK_Blog_Id INT=NULL,
@FK_Status_Id INT=NULL,
@Customer_Name NVARCHAR(MAX)=NULL,
@Customer_Email NVARCHAR(MAX)=NULL,
@Message NVARCHAR(MAX)=NULL,
@Description NVARCHAR(Max)=NULL,

@Created_On DATETIME=NULL,
@Created_By INT=NULL,
@Created_IP NVARCHAR(MAX)=NULL,
@Modified_On DATETIME=NULL,
@Modified_By INT=NULL,
@Modified_IP NVARCHAR(MAX)=NULL,
@Is_Active BIT=NULL

AS
BEGIN
BEGIN TRY  
UPDATE tbl_Customer_Comment SET FK_Status_Id=@FK_Status_Id,                    
                                Modified_On=@Modified_On,
                                Modified_By=@Modified_By
   WHERE Customer_Comment_Id=@Customer_Comment_Id
   SELECT @Customer_Comment_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Customer Comment FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
