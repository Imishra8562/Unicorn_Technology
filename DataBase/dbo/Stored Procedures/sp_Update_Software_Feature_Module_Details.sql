CREATE PROCEDURE [dbo].[sp_Update_Software_Feature_Module_Details]	
@Software_Feature_Module_Details_Id INT=NULL,
@Software_Feature_Module_Details_Code NVARCHAR(MAX)=NULL,
@FK_Software_Feature_Module_Id INT= NULL,
@Feature_Name NVARCHAR(MAX)= NULL,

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
    UPDATE tbl_Software_Feature_Module_Details SET
                          Software_Feature_Module_Details_Code=@Software_Feature_Module_Details_Code,
                          FK_Software_Feature_Module_Id=@FK_Software_Feature_Module_Id,
                          Feature_Name=@Feature_Name,

                          Modified_By=@Modified_By,
                          Modified_On=GETDATE(),
                          Modified_IP=@Modified_IP                  
                    WHERE Software_Feature_Module_Details_Id=@Software_Feature_Module_Details_Id
    SELECT @Software_Feature_Module_Details_Id
   END  
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Software Feature Module Details FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END