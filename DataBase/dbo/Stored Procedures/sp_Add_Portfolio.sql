CREATE PROCEDURE [dbo].[sp_Add_Portfolio]
@Portfolio_Code NVARCHAR(MAX)=NULL,
@FK_Product_Id INT=NULL,
@Portfolio_Name NVARCHAR(MAX)=NULL,
@Portfolio_Image NVARCHAR(MAX)=NULL,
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
	   
   DECLARE @Portfolio_Id INT
   SELECT @Portfolio_Id=Portfolio_Id from tbl_Portfolio where Portfolio_Code=@Portfolio_Code AND Is_Active=1
		 
   IF @Portfolio_Id IS NULL
      BEGIN

         SELECT @Portfolio_Code = ('PC-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))

         INSERT INTO tbl_Portfolio(Portfolio_Code,FK_Product_Id,Portfolio_Name,Portfolio_Image,Description,Created_By,Created_IP)
		 VALUES(@Portfolio_Code,@FK_Product_Id,@Portfolio_Name,@Portfolio_Image,@Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Portfolio FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


