CREATE PROCEDURE [dbo].[sp_Update_Product_Overview]	
@Product_Overview_Id INT=NULL,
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
    UPDATE tbl_Product_Overview SET
                          FK_Products_Id=@FK_Products_Id,
                          Product_Overview_Heading=@Product_Overview_Heading,
                          Product_Overview_Description=@Product_Overview_Description,
                          Product_Overview_Logo=@Product_Overview_Logo,

                          Modified_By=@Modified_By,
                          Modified_On=GETDATE(),
                          Modified_IP=@Modified_IP                  
                    WHERE Product_Overview_Id=@Product_Overview_Id
    SELECT @Product_Overview_Id
   END  
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE PRODUCT OVERVIEW FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END