CREATE PROCEDURE [dbo].[sp_List_Customer_Demo]
@Customer_Demo_Id INT=NULL,
@Product_Id INT=Null

AS
BEGIN                           
 BEGIN TRY      

      IF @Customer_Demo_Id=0 SET @Customer_Demo_Id=NULL 
      IF @Product_Id=0 Set @Product_Id=NULL
      
     select*from tbl_Customer_Demo CD 
     LEFT JOIN tbl_Product P ON CD.FK_Product_Id = P.Product_Id     
     WHERE 
     CD.Customer_Demo_Id=ISNULL(@Customer_Demo_Id,CD.Customer_Demo_Id)
     AND CD.FK_Product_Id=ISNULL(@Product_Id,CD.FK_Product_Id)
     AND CD.Is_Active=1 ORDER BY Customer_Demo_Id DESC


 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Customer Demo FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END

