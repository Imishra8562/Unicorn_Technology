CREATE PROCEDURE [dbo].[sp_List_Customer_Enquiry]
@Customer_Enquiry_Id INT=NULL,
@Product_Id INT=NULL

AS
BEGIN    
 BEGIN TRY   

      IF @Customer_Enquiry_Id=0 SET @Customer_Enquiry_Id=NULL 
      IF @Product_Id=0 Set @Product_Id=NULL

      SELECT * FROM tbl_Customer_Enquiry CE
      LEFT JOIN tbl_Product P ON CE.FK_Product_Id = P.Product_Id
      WHERE 
      CE.Customer_Enquiry_Id=ISNULL(@Customer_Enquiry_Id,CE.Customer_Enquiry_Id)
      AND CE.FK_Product_Id=ISNULL(@Product_Id,CE.FK_Product_Id)
      AND CE.Is_Active=1 ORDER BY Customer_Enquiry_Id DESC

 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Customer Enquiry FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END