CREATE PROCEDURE [dbo].[sp_Add_Banner_Heading_List]
@Banner_Heading_List_Code NVARCHAR(MAX)=NULL,
@FK_Banner_Id NVARCHAR(MAX)=NULL,
@List_Name NVARCHAR(MAX)=NULL,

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
   DECLARE @Banner_Heading_List_Id INT
   SELECT @Banner_Heading_List_Id=Banner_Heading_List_Id from tbl_Banner_Heading_List where Banner_Heading_List_Code=@Banner_Heading_List_Code AND Is_Active=1
	 
   IF @Banner_Heading_List_Id IS NULL
      BEGIN
         SELECT @Banner_Heading_List_Code = ('BH-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))
         INSERT INTO tbl_Banner_Heading_List(Banner_Heading_List_Code,FK_Banner_Id,List_Name, Created_By,Created_IP)
		                              VALUES(@Banner_Heading_List_Code,@FK_Banner_Id,@List_Name,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END
      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Banner Heading List FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END


