CREATE PROCEDURE [dbo].[sp_List_Software_Feature_Module]
@Software_Feature_Module_Id INT=NULL,
@Products_Id INT=NULL

AS
BEGIN    
BEGIN TRY   

    IF @Software_Feature_Module_Id=0 SET @Software_Feature_Module_Id=NULL
    IF @Products_Id=0 SET @Products_Id=NULL
	
    SELECT * FROM tbl_Software_Feature_Module SF 
	INNER JOIN tbl_Products P ON SF.FK_Products_Id=P.Products_Id
	
	WHERE SF.Software_Feature_Module_Id=ISNULL(@Software_Feature_Module_Id,SF.Software_Feature_Module_Id) AND
	SF.FK_Products_Id=ISNULL(@Products_Id,SF.FK_Products_Id) 

	AND SF.Is_Active=1 
	ORDER BY SF.Software_Feature_Module_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST SOFTWARE FEARURE MODULE FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
