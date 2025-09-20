CREATE PROCEDURE [dbo].[sp_Update_Customer_Demo]
@Customer_Demo_Id INT=NULL,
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
	   
    UPDATE tbl_Customer_Demo SET
                       Is_Final_Submit=@Is_Final_Submit,                                        
                       Modified_On=@Modified_On,
                       Modified_By=@Modified_By
                   WHERE Customer_Demo_Id=@Customer_Demo_Id
   SELECT @Customer_Demo_Id
                      
END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : UPDATE Customer_Demo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END

