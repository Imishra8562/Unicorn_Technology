CREATE PROCEDURE [dbo].[sp_List_Client_Seo]
@Client_Seo_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Client_Seo_Id=0 SET @Client_Seo_Id=NULL     
      SELECT * FROM tbl_Client_Seo WHERE Client_Seo_Id=ISNULL(@Client_Seo_Id,Client_Seo_Id) AND Is_Active=1 ORDER BY Client_Seo_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Clint Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END