CREATE PROC [dbo].[sp_List_Company_Profile_Seo]
@Company_Profile_Seo_Id INT=NULL
AS
BEGIN    
 BEGIN TRY   

      IF @Company_Profile_Seo_Id=0 SET @Company_Profile_Seo_Id=NULL     
      SELECT * FROM tbl_Company_Profile_Seo WHERE Company_Profile_Seo_Id=ISNULL(@Company_Profile_Seo_Id,Company_Profile_Seo_Id) AND Is_Active=1 ORDER BY Company_Profile_Seo_Id

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Company Profile Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END