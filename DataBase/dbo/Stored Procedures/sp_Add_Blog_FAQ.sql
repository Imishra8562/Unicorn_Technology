CREATE PROCEDURE [dbo].[sp_Add_Blog_FAQ]
@FK_Blog_Id INT =NULL,
@FAQ_Question NVARCHAR(MAX)=NULL,
@FAQ_Answer NVARCHAR(MAX)=NULL,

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
	   DECLARE @Blog_FAQ_Id INT
   SELECT @Blog_FAQ_Id=Blog_FAQ_Id from tbl_Blog_FAQ where FAQ_Answer=@FAQ_Answer AND Is_Active=1		 
   IF @Blog_FAQ_Id IS NULL
      BEGIN
	    INSERT INTO tbl_Blog_FAQ(FK_Blog_Id,FAQ_Question,FAQ_Answer,Created_By,Created_IP)
	    VALUES(@FK_Blog_Id,@FAQ_Question,@FAQ_Answer,@Created_By,@Created_IP)
	    SELECT SCOPE_IDENTITY()
	  END
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Blog FAQ FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
