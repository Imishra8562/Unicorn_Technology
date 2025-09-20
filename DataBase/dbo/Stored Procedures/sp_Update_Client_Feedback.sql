CREATE PROCEDURE [dbo].[sp_Update_Client_Feedback]
@Client_Feedback_Id INT=NULL,
@Client_Feedback_Code NVARCHAR(MAX)=NULL,
@Client_Name NVARCHAR(MAX)=NULL,
@Client_Organization NVARCHAR(MAX)=NULL,
@Client_Description NVARCHAR(Max)=NULL,
@Client_Logo NVARCHAR(MAX)=NULL,
@Rating DECIMAL(2,1)=NULL,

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
UPDATE tbl_Client_Feedback SET Client_Name=@Client_Name,
                               Client_Organization=@Client_Organization,
                               Client_Description=@Client_Description,
                               Client_Logo=@Client_Logo,
                               Rating=@Rating,
                               Modified_On=@Modified_On,
                               Modified_By=@Modified_By
                   WHERE Client_Feedback_Id=@Client_Feedback_Id
   SELECT @Client_Feedback_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Client Feedback FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
