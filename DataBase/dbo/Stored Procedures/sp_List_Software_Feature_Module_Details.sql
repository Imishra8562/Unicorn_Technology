CREATE PROCEDURE [dbo].[sp_List_Software_Feature_Module_Details]
@Software_Feature_Module_Details_Id INT=NULL,
@Software_Feature_Module_Id INT=NULL,
@Product_Id INT=NULL
AS
BEGIN    
BEGIN TRY   

    IF @Software_Feature_Module_Details_Id=0 SET @Software_Feature_Module_Details_Id=NULL
    IF @Software_Feature_Module_Id=0 SET @Software_Feature_Module_Id=NULL
	IF @Product_Id=0 SET @Product_Id=NULL

    SELECT * FROM tbl_Software_Feature_Module_Details SFD 
	INNER JOIN tbl_Software_Feature_Module SF ON SFD.FK_Software_Feature_Module_Id=SF.Software_Feature_Module_Id
	
	WHERE SFD.Software_Feature_Module_Details_Id=ISNULL(@Software_Feature_Module_Details_Id,SFD.Software_Feature_Module_Details_Id) 
	AND SFD.FK_Software_Feature_Module_Id=ISNULL(@Software_Feature_Module_Id,SFD.FK_Software_Feature_Module_Id) 
	AND ISNULL(SF.FK_Products_Id,'')=ISNULL(@Product_Id,ISNULL(SF.FK_Products_Id,''))
	AND SFD.Is_Active=1 
	ORDER BY SFD.Software_Feature_Module_Details_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST SOFTWARE FEARURE MODULE DETAILS FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
