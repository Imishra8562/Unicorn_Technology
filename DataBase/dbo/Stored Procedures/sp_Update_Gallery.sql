CREATE PROCEDURE [dbo].[sp_Update_Gallery]
@Gallery_Id INT=NULL,
@FK_Portfolio_Id INT=NULL,
@Gallery_Code NVARCHAR(MAX)=NULL,
@Gallery_Image NVARCHAR(MAX)=NULL,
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
	   
      UPDATE tbl_Gallery SET   
                            FK_Portfolio_Id=@FK_Portfolio_Id,
                            Gallery_Image=@Gallery_Image,
                            Description=@Description,                                        
                            Modified_On=@Modified_On,
                            Modified_By=@Modified_By
                   WHERE Gallery_Id=@Gallery_Id
   SELECT @Gallery_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Gallery FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

