CREATE PROCEDURE [dbo].[sp_Add_Products]
@Products_Code NVARCHAR(MAX)= NULL ,
@Products_Name NVARCHAR(MAX)= NULL,
@Products_Icon NVARCHAR(MAX)= NULL,
@Products_Images NVARCHAR(MAX)= NULL,
@Alt_Products_Images NVARCHAR(MAX)= NULL,
@Products_Description NVARCHAR(MAX)= NULL,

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

   DECLARE @Products_Id INT
   SELECT @Products_Id=Products_Id FROM tbl_Products WHERE Products_Id=@Products_Id AND Is_Active=1

   IF @Products_Id IS NULL 
   BEGIN
    --SELECT @Products_Code = ('PT-') + (SELECT CAST(CONVERT(numeric(8,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
                  INSERT INTO tbl_Products(
                                            Products_Code,
                                            Products_Name,
                                            Products_Icon,
                                            Products_Images,
                                            Alt_Products_Images,
                                            Products_Description,
                                           Created_By,
                                           Created_IP)
                                    VALUES(
                                            @Products_Code ,
                                            @Products_Name,
                                            @Products_Icon,
                                            @Products_Images,
                                            @Alt_Products_Images,
                                            @Products_Description,
                                            @Created_By,
                                            @Created_IP)
    SELECT SCOPE_IDENTITY()
   END
   END    
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD PRODUCTS FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
