CREATE PROC [dbo].[sp_List_Banner]
@Banner_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Banner_Id=0 SET @Banner_Id=NULL     
      SELECT * FROM tbl_Banner WHERE Banner_Id=ISNULL(@Banner_Id,Banner_Id) AND Is_Active=1 ORDER BY Banner_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST BANNER FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END