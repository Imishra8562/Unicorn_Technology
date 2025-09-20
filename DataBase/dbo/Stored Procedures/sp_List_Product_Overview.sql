CREATE PROCEDURE [dbo].[sp_List_Product_Overview]
@Product_Overview_Id INT=NULL,
@Products_Id INT=NULL

AS
BEGIN    
BEGIN TRY   

    IF @Product_Overview_Id=0 SET @Product_Overview_Id=NULL
    IF @Products_Id=0 SET @Products_Id=NULL
	
    SELECT * FROM tbl_Product_Overview PO 
	INNER JOIN tbl_Products P ON PO.FK_Products_Id=P.Products_Id
	
	WHERE PO.Product_Overview_Id=ISNULL(@Product_Overview_Id,PO.Product_Overview_Id) AND
	PO.FK_Products_Id=ISNULL(@Products_Id,PO.FK_Products_Id) 

	AND PO.Is_Active=1 
	ORDER BY PO.Product_Overview_Id

END TRY   
BEGIN CATCH    
   DECLARE @ErrorMessage VARCHAR(MAX);    
   SELECT @ErrorMessage ='SP ERROR : LIST PRODUCT OVERVIEW FAILED' + Char(13) + Char(10) + 'THE ERROR WAS : ' + Char(13) + Char(10) + ERROR_MESSAGE()   
   RAISERROR (@ErrorMessage, 16, 1)   
END CATCH
END
