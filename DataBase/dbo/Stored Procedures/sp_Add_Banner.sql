CREATE PROCEDURE [dbo].[sp_Add_Banner]
@Banner_Code NVARCHAR(MAX)=NULL,
@Banner_Heading NVARCHAR(MAX)=NULL,
@Banner_Images NVARCHAR(MAX)=NULL,
@Banner_Alt_tag NVARCHAR(MAX)=NULL,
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
   DECLARE @Banner_Id INT
   SELECT @Banner_Id=Banner_Id from tbl_Banner where Banner_Code=@Banner_Code AND Is_Active=1
	 
   IF @Banner_Id IS NULL
      BEGIN
         --SELECT @Banner_Code = ('GC-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Banner(Banner_Code,Banner_Heading,Banner_Images,Banner_Alt_tag,Description,Created_By,Created_IP)
		 VALUES(@Banner_Code,@Banner_Heading,@Banner_Images,@Banner_Alt_tag,@Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD BANNER FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


