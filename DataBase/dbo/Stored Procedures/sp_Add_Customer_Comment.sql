CREATE PROCEDURE [dbo].[sp_Add_Customer_Comment]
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
	   
   DECLARE @Customer_Comment_Id INT
   SELECT @Customer_Comment_Id=Customer_Comment_Id from tbl_Customer_Comment where Customer_Comment_Code=@Customer_Comment_Code AND Is_Active=1		 
   IF @Customer_Comment_Id IS NULL
      BEGIN
         SELECT @Customer_Comment_Code = ('CC-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Customer_Comment(Customer_Comment_Code,FK_Blog_Id,FK_Status_Id,Customer_Name,Customer_Email,Message,Description,Created_By,Created_IP)
		 VALUES(@Customer_Comment_Code,@FK_Blog_Id,1,@Customer_Name,@Customer_Email,@Message,@Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Customer Comment FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

