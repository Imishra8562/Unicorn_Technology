CREATE PROCEDURE [dbo].[sp_Add_Software_Feature_Module]
@Software_Feature_Module_Code NVARCHAR(MAX)=NULL,
@FK_Products_Id INT= NULL,
@Software_Feature_Module_Heading  NVARCHAR(MAX) =NULL,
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

   DECLARE @Software_Feature_Module_Id INT
   SELECT @Software_Feature_Module_Id=Software_Feature_Module_Id FROM tbl_Software_Feature_Module WHERE Software_Feature_Module_Code=@Software_Feature_Module_Code AND Is_Active=1

   IF @Software_Feature_Module_Id IS NULL 
   BEGIN
    --SELECT @Software_Feature_Module_Code = ('SFM-') + (SELECT CAST(CONVERT(numeric(8,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
    INSERT INTO tbl_Software_Feature_Module(Software_Feature_Module_Code,
                                            FK_Products_Id,
                                            Software_Feature_Module_Heading,
                                            Software_Feature_Module_Icon,
                                            Created_By,
                                            Created_IP)
                                   VALUES(
                                            @Software_Feature_Module_Code,
                                            @FK_Products_Id,
                                            @Software_Feature_Module_Heading,
                                            @Software_Feature_Module_Icon,
                                            @Created_By,
                                            @Created_IP)
    SELECT SCOPE_IDENTITY()
   END
   END    
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Software Feature Module FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
