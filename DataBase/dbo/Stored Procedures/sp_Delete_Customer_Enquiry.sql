CREATE PROCEDURE [dbo].[sp_Delete_Customer_Enquiry]
@Customer_Enquiry_Id INT

AS
BEGIN
BEGIN TRY     
	
   UPDATE tbl_Customer_Enquiry SET Is_Active=0,Modified_On=GETDATE() WHERE Customer_Enquiry_Id=@Customer_Enquiry_Id
   SELECT @Customer_Enquiry_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Customer Enquiry FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END