CREATE PROCEDURE [dbo].[sp_List_Portfolio]
@Portfolio_Id INT=NULL,
@Product_Id INT=Null
AS
BEGIN                           
 BEGIN TRY      

 IF @Portfolio_Id=0 SET @Portfolio_Id=NULL 
 IF @Product_Id=0 Set @Product_Id=NULL
 select * from tbl_Portfolio CD 
 LEFT JOIN tbl_Product P ON CD.FK_Product_Id = P.Product_Id 
 WHERE  CD.Portfolio_Id=ISNULL(@Portfolio_Id,CD.Portfolio_Id)
 AND CD.FK_Product_Id=ISNULL(@Product_Id,CD.FK_Product_Id)
 AND CD.Is_Active=1 
 END TRY   
 BEGIN CATCH    
	DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST Portfolio FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
	RAISERROR (@ErrorMessage, 16, 1)   
 END CATCH    
END



