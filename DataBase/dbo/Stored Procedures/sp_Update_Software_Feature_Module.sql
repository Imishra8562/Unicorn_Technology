CREATE PROCEDURE [dbo].[sp_Update_Software_Feature_Module]	
@Software_Feature_Module_Id INT=NULL,
@Software_Feature_Module_Code NVARCHAR(MAX)=NULL,
@FK_Products_Id INT= NULL,
@Software_Feature_Module_Heading NVARCHAR(MAX) =NULL,
@Software_Feature_Module_Icon NVARCHAR(MAX)= NULL,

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
    UPDATE tbl_Software_Feature_Module SET
                          FK_Products_Id=@FK_Products_Id,
                        Software_Feature_Module_Heading=@Software_Feature_Module_Heading,
                          Software_Feature_Module_Icon=@Software_Feature_Module_Icon,

                          Modified_By=@Modified_By,
                          Modified_On=GETDATE(),
                          Modified_IP=@Modified_IP                  
                    WHERE Software_Feature_Module_Id=@Software_Feature_Module_Id
    SELECT @Software_Feature_Module_Id
   END  
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Software Feature Module  FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END