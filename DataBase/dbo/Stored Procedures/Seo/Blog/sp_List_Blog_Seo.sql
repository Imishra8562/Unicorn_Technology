CREATE PROCEDURE [dbo].[sp_List_Blog_Seo]
@Blog_Seo_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Blog_Seo_Id=0 SET @Blog_Seo_Id=NULL     
      SELECT * FROM tbl_Blog_Seo WHERE Blog_Seo_Id=ISNULL(@Blog_Seo_Id,Blog_Seo_Id) AND Is_Active=1 ORDER BY Blog_Seo_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Blog Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END