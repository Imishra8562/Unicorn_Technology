CREATE PROCEDURE [dbo].[sp_Add_Tutorial_Video]
@Tutorial_Video_Code NVARCHAR(MAX)=NULL,
@Tutorial_Video_Name NVARCHAR(MAX)=NULL,
@Tutorial_Video_Link NVARCHAR(MAX)=NULL,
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
	   
   DECLARE @Tutorial_Video_Id INT
   SELECT @Tutorial_Video_Id=Tutorial_Video_Id from tbl_Tutorial_Video where Tutorial_Video_Code=@Tutorial_Video_Code AND Is_Active=1
		 
   IF @Tutorial_Video_Id IS NULL
      BEGIN

         SELECT @Tutorial_Video_Code = ('CF-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))

         INSERT INTO tbl_Tutorial_Video(Tutorial_Video_Code,Tutorial_Video_Name,Tutorial_Video_Link,Description,Created_By,Created_IP)
		 VALUES(@Tutorial_Video_Code,@Tutorial_Video_Name,@Tutorial_Video_Link,@Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Tutorial Video FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

