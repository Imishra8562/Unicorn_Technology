CREATE PROCEDURE [dbo].[sp_Add_Customer_Enquiry]
@Customer_Enquiry_No NVARCHAR(MAX)=NULL,
@Customer_Enquiry_Code NVARCHAR(MAX)=NULL,
@Customer_Name NVARCHAR(MAX)=NULL,
@Customer_Email NVARCHAR(MAX)=NULL,
@Customer_Mobile_No NVARCHAR(Max)=NULL,
@Message NVARCHAR(MAX)=NULL,
@Description NVARCHAR(Max)=NULL,
@Is_Final_Submit BIT=NULL,
@FK_Product_Id INT=NULL,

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
	   
   DECLARE @Customer_Enquiry_Id INT
   SELECT @Customer_Enquiry_Id=Customer_Enquiry_Id from tbl_Customer_Enquiry where Customer_Enquiry_Code=@Customer_Enquiry_Code AND Is_Active=1 
		 
   IF @Customer_Enquiry_Id IS NULL
      BEGIN
	      IF (SELECT COUNT(*) FROM tbl_Customer_Enquiry) > 0
         BEGIN
         SELECT @Customer_Enquiry_No = (('UNICORN')
                                 + RIGHT('00000'+ CONVERT(VARCHAR,CAST((SELECT TOP 1 RIGHT(Customer_Enquiry_No,6) FROM tbl_Customer_Enquiry ORDER BY Customer_Enquiry_Id DESC)+ 1 AS INT)),6))
         END
         ELSE
         BEGIN
         SELECT @Customer_Enquiry_No = (('UNICORN')
                                 + RIGHT('00000'+ CONVERT(VARCHAR,(SELECT COUNT(*) + 1 FROM tbl_Customer_Enquiry)),6))
         END

         SELECT @Customer_Enquiry_Code = ('CE-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))

         INSERT INTO tbl_Customer_Enquiry(Customer_Enquiry_No,Customer_Enquiry_Code,Customer_Name,Customer_Email,Customer_Mobile_No,Message,Description,Is_Final_Submit,FK_Product_Id,Created_By)
		 VALUES(@Customer_Enquiry_No,@Customer_Enquiry_Code,@Customer_Name,@Customer_Email,@Customer_Mobile_No,@Message,@Description,@Is_Final_Submit,@FK_Product_Id,@Created_By)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Customer_Enquiry FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

