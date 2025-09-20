CREATE PROCEDURE [dbo].[sp_Delete_Enquiry_Follow_Up]
@Enquiry_Follow_Up_Id INT

AS
BEGIN
BEGIN TRY     
 	
   UPDATE tbl_Enquiry_Follow_Up SET Is_Active=0,Modified_On=GETDATE() WHERE Enquiry_Follow_Up_Id=@Enquiry_Follow_Up_Id
   SELECT @Enquiry_Follow_Up_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : DELETE Enquiry Follow Up FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END