CREATE PROCEDURE [dbo].[sp_Add_Gallery]
@Gallery_Code NVARCHAR(MAX)=NULL,
@FK_Portfolio_Id INT=NULL,
@Gallery_Image NVARCHAR(MAX)=NULL,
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
   DECLARE @Gallery_Id INT
   SELECT @Gallery_Id=Gallery_Id from tbl_Gallery where Gallery_Code=@Gallery_Code AND Is_Active=1
	 
   IF @Gallery_Id IS NULL
      BEGIN
         SELECT @Gallery_Code = ('GC-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Gallery(Gallery_Code,FK_Portfolio_Id,Gallery_Image,Description,Created_By,Created_IP)
		 VALUES(@Gallery_Code,@FK_Portfolio_Id,@Gallery_Image,@Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Gallery FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


