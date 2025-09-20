CREATE PROCEDURE [dbo].[sp_Add_Software_Feature_Module_Details]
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
   DECLARE @Software_Feature_Module_Details_Id INT
   SELECT @Software_Feature_Module_Details_Id=Software_Feature_Module_Details_Id FROM tbl_Software_Feature_Module_Details WHERE Software_Feature_Module_Details_Code=@Software_Feature_Module_Details_Code AND Is_Active=1

   IF @Software_Feature_Module_Details_Id IS NULL 
   BEGIN
    SELECT @Software_Feature_Module_Details_Code = ('SFMD-') + (SELECT CAST(CONVERT(numeric(8,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
    INSERT INTO tbl_Software_Feature_Module_Details(
                                            Software_Feature_Module_Details_Code,
                                            FK_Software_Feature_Module_Id,
                                            Feature_Name,
                                            Created_By,
                                            Created_IP)
                                   VALUES(
                                            @Software_Feature_Module_Details_Code,
                                            @FK_Software_Feature_Module_Id,
                                            @Feature_Name,
                                            @Created_By,
                                            @Created_IP)
    SELECT SCOPE_IDENTITY()
   END
   END    
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD SOFTWARE FEATURE MODULE DETAILS FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
