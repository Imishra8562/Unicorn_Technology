CREATE PROCEDURE [dbo].[sp_List_Contact_Seo]
@Contact_Seo_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Contact_Seo_Id=0 SET @Contact_Seo_Id=NULL     
      SELECT * FROM tbl_Contact_Seo WHERE Contact_Seo_Id=ISNULL(@Contact_Seo_Id,Contact_Seo_Id) AND Is_Active=1 ORDER BY Contact_Seo_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Contact Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END