CREATE PROCEDURE [dbo].[sp_Add_Customer_Demo]
@Customer_Demo_No NVARCHAR(MAX)=NULL,
@Customer_Demo_Code NVARCHAR(MAX)=NULL,
@Customer_Name NVARCHAR(MAX)=NULL,
@Customer_Email NVARCHAR(MAX)=NULL,
@Customer_Mobile_No NVARCHAR(Max)=NULL,
@FK_Product_Id INT=NULL,
@Demo_Date DATETIME=NULL,
@Message NVARCHAR(MAX)=NULL,
@Description NVARCHAR(Max)=NULL,
@Is_Final_Submit BIT=NULL,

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
	   
   DECLARE @Customer_Demo_Id INT
   SELECT @Customer_Demo_Id=Customer_Demo_Id from tbl_Customer_Demo where Customer_Demo_Code=@Customer_Demo_Code AND Is_Active=1
		 
   IF @Customer_Demo_Id IS NULL
      BEGIN
	  IF (SELECT COUNT(*) FROM tbl_Customer_Demo) > 0
         BEGIN
         SELECT @Customer_Demo_No = (('UNICORN')
                                 + RIGHT('00000'+ CONVERT(VARCHAR,CAST((SELECT TOP 1 RIGHT(Customer_Demo_No,6) FROM tbl_Customer_Demo ORDER BY Customer_Demo_Id DESC)+ 1 AS INT)),6))
         END
         ELSE
         BEGIN
         SELECT @Customer_Demo_No = (('UNICORN')
                                 + RIGHT('00000'+ CONVERT(VARCHAR,(SELECT COUNT(*) + 1 FROM tbl_Customer_Demo)),6))
         END
         SELECT @Customer_Demo_Code = ('CD-') + (SELECT CAST(CONVERT(numeric(7,0),RAND() * 8999999) + 1000000 AS NVARCHAR))

         INSERT INTO tbl_Customer_Demo(Customer_Demo_No,Customer_Demo_Code,Customer_Name,Customer_Email,Customer_Mobile_No,FK_Product_Id,Demo_Date,Message,Description,Is_Final_Submit,Created_By,Created_IP)
		 VALUES(@Customer_Demo_No,@Customer_Demo_Code,@Customer_Name,@Customer_Email,@Customer_Mobile_No,@FK_Product_Id,@Demo_Date,@Message,@Description,@Is_Final_Submit,@Created_By,@Created_IP)
		 SELECT SCOPE_IDENTITY()
      END

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : ADD Customer Demo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

