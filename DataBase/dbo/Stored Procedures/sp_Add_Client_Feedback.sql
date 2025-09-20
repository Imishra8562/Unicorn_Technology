CREATE PROCEDURE [dbo].[sp_Add_Client_Feedback]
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
	   
   DECLARE @Client_Feedback_Id INT
   SELECT @Client_Feedback_Id=Client_Feedback_Id from tbl_Client_Feedback where Client_Feedback_Code=@Client_Feedback_Code AND Is_Active=1
		 
   IF @Client_Feedback_Id IS NULL
      BEGIN
         SELECT @Client_Feedback_Code = ('CF-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Client_Feedback(Client_Feedback_Code,Client_Name,Client_Organization,Client_Description,Client_Logo,Rating,Created_By,Created_IP)
		 VALUES(@Client_Feedback_Code,@Client_Name,@Client_Organization,@Client_Description,@Client_Logo,@Rating,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Client Feedback FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
