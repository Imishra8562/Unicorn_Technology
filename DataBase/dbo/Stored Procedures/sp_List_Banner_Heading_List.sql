CREATE PROCEDURE [dbo].[sp_List_Banner_Heading_List]
@Banner_Heading_List_Id INT=NULL,
@Banner_Id INT=NULL
AS
BEGIN    
BEGIN TRY   

    IF @Banner_Heading_List_Id=0 SET @Banner_Heading_List_Id=NULL
    IF @Banner_Id=0 SET @Banner_Id=NULL
	
    SELECT * FROM tbl_Banner_Heading_List MF 
	INNER JOIN tbl_Banner ML ON MF.FK_Banner_Id=ML.Banner_Id
	
	WHERE MF.Banner_Heading_List_Id=ISNULL(@Banner_Heading_List_Id,MF.Banner_Heading_List_Id) AND
	MF.FK_Banner_Id=ISNULL(@Banner_Id,MF.FK_Banner_Id) 

	AND MF.Is_Active=1 
	ORDER BY MF.Banner_Heading_List_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Banner Heading List FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
