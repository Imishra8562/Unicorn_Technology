CREATE PROC [dbo].[sp_List_Faq_Seo]
@Faq_Seo_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Faq_Seo_Id=0 SET @Faq_Seo_Id=NULL     
      SELECT * FROM tbl_Faq_Seo WHERE Faq_Seo_Id=ISNULL(@Faq_Seo_Id,Faq_Seo_Id) AND Is_Active=1 ORDER BY Faq_Seo_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Faq Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END