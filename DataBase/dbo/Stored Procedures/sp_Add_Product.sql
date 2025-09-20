CREATE PROCEDURE [dbo].[sp_Add_Product]
@Product_Code NVARCHAR(MAX)=NULL,
@Product_Name NVARCHAR(MAX)=NULL,
@Product_Description NVARCHAR(Max)=NULL,
@Product_Icon NVARCHAR(Max)=NULL,
@Alt_tag_Product_Icon NVARCHAR(Max)=NULL,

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
	   
   DECLARE @Product_Id INT
   SELECT @Product_Id=Product_Id from tbl_Product where Product_Code=@Product_Code AND Is_Active=1		 
   IF @Product_Id IS NULL
      BEGIN
         --SELECT @Product_Code = ('P-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Product(Product_Code,Product_Name,Product_Description,Product_Icon,Alt_tag_Product_Icon,Created_By,Created_IP)
		 VALUES(@Product_Code,@Product_Name,@Product_Description,@Product_Icon,@Alt_tag_Product_Icon,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Product FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
