CREATE PROCEDURE [dbo].[sp_List_Enquiry_Follow_Up]
@Enquiry_Follow_Up_Id INT=NULL,
@Customer_Enquiry_Id INT=NULL
AS
BEGIN                           
 BEGIN TRY      

     IF @Enquiry_Follow_Up_Id=0 SET @Enquiry_Follow_Up_Id=NULL 
     IF @Customer_Enquiry_Id=0 Set @Customer_Enquiry_Id=NULL
     select *from tbl_Enquiry_Follow_Up CD 
     LEFT JOIN tbl_Customer_Enquiry P ON CD.FK_Customer_Enquiry_Id = P.Customer_Enquiry_Id
       
     WHERE 
     CD.Enquiry_Follow_Up_Id=ISNULL(@Enquiry_Follow_Up_Id,CD.Enquiry_Follow_Up_Id)
     AND CD.FK_Customer_Enquiry_Id=ISNULL(@Customer_Enquiry_Id,CD.FK_Customer_Enquiry_Id)
     AND CD.Is_Active=1 ORDER BY Enquiry_Follow_Up_Id DESC
 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Enquiry Follow Up FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END


