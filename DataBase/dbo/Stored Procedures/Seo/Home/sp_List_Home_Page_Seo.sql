CREATE PROC [dbo].[sp_List_Home_Page_Seo]
@Home_Page_Seo_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Home_Page_Seo_Id=0 SET @Home_Page_Seo_Id=NULL     
      SELECT * FROM tbl_Home_Page_Seo WHERE Home_Page_Seo_Id=ISNULL(@Home_Page_Seo_Id,Home_Page_Seo_Id) AND Is_Active=1 ORDER BY Home_Page_Seo_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Home Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END