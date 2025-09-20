CREATE PROCEDURE [dbo].[sp_Add_Client_Seo]
@Client_Code NVARCHAR(MAX)=NULL,
@Page_Title NVARCHAR(MAX)= NULL,
@Keyword NVARCHAR(MAX)= NULL,
@Description NVARCHAR(MAX)= NULL,
@Og_Title NVARCHAR(MAX)= NULL,
@Og_Image NVARCHAR(MAX)= NULL,
@Alt_Og_Image NVARCHAR(MAX)= NULL,
@Og_Description NVARCHAR(MAX)= NULL,
@Client_Page_Link NVARCHAR(MAX)= NULL,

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
   DECLARE @Client_Seo_Id INT
   SELECT @Client_Seo_Id=Client_Seo_Id from tbl_Client_Seo where Client_Code=@Client_Code AND Is_Active=1
	 
   IF @Client_Seo_Id IS NULL
      BEGIN
         INSERT INTO tbl_Client_Seo(Client_Code,Page_Title,Keyword ,Description,Og_Title,Og_Image,Alt_Og_Image,Og_Description,Client_Page_Link,Created_By,Created_IP)
		 VALUES(@Client_Code ,@Page_Title,@Keyword ,@Description,@Og_Title,@Og_Image,@Alt_Og_Image,@Og_Description,@Client_Page_Link,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Clint Page Seo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


