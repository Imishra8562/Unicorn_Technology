CREATE PROCEDURE [dbo].[sp_Update_Enquiry_Follow_Up]
@Enquiry_Follow_Up_Id INT=NULL,
@FK_Customer_Enquiry_Id INT=NULL,
@Enquiry_Follow_Up_Code NVARCHAR(MAX)=NULL,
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
	   
     UPDATE tbl_Enquiry_Follow_Up SET       
                            FK_Customer_Enquiry_Id=@FK_Customer_Enquiry_Id,
                            Enquiry_Follow_Up_By=@Enquiry_Follow_Up_By,
                            Description=@Description,
                            
                            Modified_On=@Modified_On,
                            Modified_By=@Modified_By,
                            Modified_IP=@Modified_IP
                   WHERE Enquiry_Follow_Up_Id=@Enquiry_Follow_Up_Id
   SELECT @Enquiry_Follow_Up_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Enquiryn Follow Up FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

