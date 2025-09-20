CREATE PROCEDURE [dbo].[sp_Update_Blog]
@Blog_Id INT=NULL,
@Blog_Code NVARCHAR(MAX)=NULL,
@FK_Blog_Category_Id INT=NULL,
@Blog_Link NVARCHAR(MAX)=NULL,
@Blog_details NVARCHAR(MAX)=NULL,
@Meta_alt_tag NVARCHAR(MAX)=NULL,
@Meta_Description NVARCHAR(Max)=NULL,
@Meta_Keyword NVARCHAR(Max)=NULL,
@Meta_Og_Image NVARCHAR(Max)=NULL,
@Blog_Heading NVARCHAR(Max)=NULL,
@Blog_Image NVARCHAR(Max)=NULL,
@Blog_Description NVARCHAR(Max)=NULL,
@Description NVARCHAR(MAX)=NULL,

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
               UPDATE tbl_Blog SET 
                                              FK_Blog_Category_Id=@FK_Blog_Category_Id,
                                              Blog_Link=@Blog_Link,
                                              Blog_details=@Blog_details,
                                              Meta_alt_tag=@Meta_alt_tag,
                                              Meta_Description=@Meta_Description,
                                              Meta_Keyword=@Meta_Keyword,
                                              Meta_Og_Image=@Meta_Og_Image,
                                              Blog_Heading=@Blog_Heading,
                                              Blog_Image=@Blog_Image,
                                              Blog_Description=@Blog_Description,
                                              Description=@Description, 
                       
                                              Modified_On=@Modified_On,
                                              Modified_By=@Modified_By,
                                              Modified_IP=@Modified_IP
                                         WHERE Blog_Id=@Blog_Id
   SELECT @Blog_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Blog FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


