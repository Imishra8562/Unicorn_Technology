CREATE PROCEDURE [dbo].[sp_Add_Product_Overview]
@Product_Overview_Code NVARCHAR (MAX) =NULL,
@FK_Products_Id INT =NULL,
@Product_Overview_Heading NVARCHAR(MAX) =NULL,
@Product_Overview_Description NVARCHAR(MAX) =NULL,
@Product_Overview_Logo NVARCHAR(MAX) =NULL,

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

   BEGIN
   DECLARE @Product_Overview_Id INT
   SELECT @Product_Overview_Id=Product_Overview_Id FROM tbl_Product_Overview WHERE Product_Overview_Id=@Product_Overview_Id AND Is_Active=1

   IF @Product_Overview_Id IS NULL 
   BEGIN
    SELECT @Product_Overview_Code = ('PO-') + (SELECT CAST(CONVERT(numeric(8,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
        INSERT INTO tbl_Product_Overview(
                                          Product_Overview_Code,
                                          FK_Products_Id,
                                          Product_Overview_Heading,
                                          Product_Overview_Description,
                                          Product_Overview_Logo,
                                          Created_By,
                                          Created_IP)
                                 VALUES(
                                         @Product_Overview_Code,
                                         @FK_Products_Id,
                                         @Product_Overview_Heading,
                                         @Product_Overview_Description,
                                         @Product_Overview_Logo,
                                         @Created_By,
                                         @Created_IP)
    SELECT SCOPE_IDENTITY()
   END
   END    
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD PRODUCT OVERVIEW FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
