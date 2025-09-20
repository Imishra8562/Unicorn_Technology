CREATE PROCEDURE [dbo].[sp_Update_Banner_Heading_List]	
@Banner_Heading_List_Id INT=NULL,
@Banner_Heading_List_Code NVARCHAR(MAX)=NULL,
@FK_Banner_Id NVARCHAR(MAX)=NULL,
@List_Name NVARCHAR(MAX)=NULL,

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
    UPDATE tbl_Banner_Heading_List SET
                          FK_Banner_Id=@FK_Banner_Id,
                          List_Name=@List_Name,
                          Modified_By=@Modified_By,
                          Modified_On=GETDATE(),
                          Modified_IP=@Modified_IP                  
                    WHERE Banner_Heading_List_Id=@Banner_Heading_List_Id
    SELECT @Banner_Heading_List_Id
   END  
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Banner Heading List FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END