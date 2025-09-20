CREATE PROCEDURE [dbo].[sp_Update_Tutorial_Video]
@Tutorial_Video_Id INT=NULL,
@Tutorial_Video_Code NVARCHAR(MAX)=NULL,
@Tutorial_Video_Name NVARCHAR(MAX)=NULL,
@Tutorial_Video_Link NVARCHAR(MAX)=NULL,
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
          UPDATE tbl_Tutorial_Video SET 
                                   Tutorial_Video_Name=@Tutorial_Video_Name,
                                   Tutorial_Video_Link=@Tutorial_Video_Code,
                                   Description=@Description,
                                   Modified_On=@Modified_On,
                                   Modified_By=@Modified_By,
                                   Modified_IP=@Modified_IP
               WHERE Tutorial_Video_Id=@Tutorial_Video_Id
   SELECT @Tutorial_Video_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Tutorial_Video FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
