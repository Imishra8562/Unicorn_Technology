CREATE PROCEDURE [dbo].[sp_Update_Customer_Enquiry]
@Customer_Enquiry_Id INT=NULL,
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
--@Created_IP NVARCHAR(MAX)=NULL,
@Modified_On DATETIME=NULL,
@Modified_By INT=NULL,
--@Modified_IP NVARCHAR(MAX)=NULL,
@Is_Active BIT=NULL

AS
BEGIN
BEGIN TRY  
	   
    UPDATE tbl_Customer_Enquiry SET
                       Is_Final_Submit=@Is_Final_Submit,                                   
                       Modified_On=@Modified_On,
                       Modified_By=@Modified_By
                   WHERE Customer_Enquiry_Id=@Customer_Enquiry_Id
   SELECT @Customer_Enquiry_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Customer Enquiry FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

