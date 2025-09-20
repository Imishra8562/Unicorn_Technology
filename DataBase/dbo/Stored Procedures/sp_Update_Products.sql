CREATE PROCEDURE [dbo].[sp_Update_Products]	
@Products_Id INT=NULL,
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
    UPDATE tbl_Products SET
                          Products_Name=@Products_Name,
                          Products_Icon=@Products_Icon,
                          Products_Images=@Products_Images,
                          Alt_Products_Images=@Alt_Products_Images,
                          Products_Description=@Products_Description,
                          Modified_By=@Modified_By,
                          Modified_On=GETDATE(),
                          Modified_IP=@Modified_IP                  
                    WHERE Products_Id=@Products_Id
    SELECT @Products_Id
   END  
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE PRODUCTS FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END