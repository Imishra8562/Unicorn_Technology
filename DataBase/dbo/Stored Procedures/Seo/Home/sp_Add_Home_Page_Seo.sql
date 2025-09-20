CREATE PROCEDURE [dbo].[sp_Add_Home_Page_Seo]
@Home_Page_Seo_Code NVARCHAR(MAX)=NULL,
@Page_Title NVARCHAR(MAX)= NULL,
@Keyword NVARCHAR(MAX)= NULL,
@Description NVARCHAR(MAX)= NULL,
@Og_Title NVARCHAR(MAX)= NULL,
@Og_Image NVARCHAR(MAX)= NULL,
@Alt_Og_Image NVARCHAR(MAX)= NULL,
@Og_Description NVARCHAR(MAX)= NULL,

@Created_On DATETIME=NULL,
@Created_By INT=NULL,
@Created_IP NVARCHAR(MAX)=NULL,
@Modified_On DATETIME=NULL,
@Modified_By INT=NULL,
@Modified_IP NVARCHAR(MAX)=NULL,
@Is_Active BIT=NULL

AS
BEGIN
BEGIN TRY  	   
   DECLARE @Home_Page_Seo_Id INT
   SELECT @Home_Page_Seo_Id=Home_Page_Seo_Id from tbl_Home_Page_Seo where Home_Page_Seo_Code=@Home_Page_Seo_Code AND Is_Active=1
	 
   IF @Home_Page_Seo_Id IS NULL
      BEGIN
         --SELECT @Home_Page_Seo_Code = ('HP-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Home_Page_Seo(Home_Page_Seo_Code,Page_Title,Keyword ,Description,Og_Title,Og_Image,Alt_Og_Image,Og_Description,Created_By,Created_IP)
		 VALUES(@Home_Page_Seo_Code ,@Page_Title,@Keyword ,@Description,@Og_Title,@Og_Image,@Alt_Og_Image,@Og_Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Home Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


