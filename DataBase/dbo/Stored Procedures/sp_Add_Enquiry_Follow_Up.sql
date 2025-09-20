CREATE PROCEDURE [dbo].[sp_Add_Enquiry_Follow_Up]
@Enquiry_Follow_Up_Code NVARCHAR(MAX)=NULL,
@FK_Customer_Enquiry_Id INT=NULL,
@Enquiry_Follow_Up_By NVARCHAR(MAX)=NULL,
@Description NVARCHAR(Max)=NULL,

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
	   
   DECLARE @Enquiry_Follow_Up_Id INT
   SELECT @Enquiry_Follow_Up_Id=Enquiry_Follow_Up_Id from tbl_Enquiry_Follow_Up where Enquiry_Follow_Up_Code=@Enquiry_Follow_Up_Code AND Is_Active=1
		 
   IF @Enquiry_Follow_Up_Id IS NULL
      BEGIN

         SELECT @Enquiry_Follow_Up_Code = ('EFUC-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))

         INSERT INTO tbl_Enquiry_Follow_Up(Enquiry_Follow_Up_Code,FK_Customer_Enquiry_Id,Enquiry_Follow_Up_By,Description,Created_By,Created_IP)
		 VALUES(@Enquiry_Follow_Up_Code,@FK_Customer_Enquiry_Id,@Enquiry_Follow_Up_By,@Description,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Enquiry Follow Up FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
